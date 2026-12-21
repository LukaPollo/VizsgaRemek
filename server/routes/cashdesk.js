import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';
import { ujStatusz } from '../components/allapot.js';

const router = express.Router();

async function nyitottTetelek(kapcsolat, diakId, intezmenyId) {
    const [sorok] = await kapcsolat.query(`SELECT o.id, r.title AS cim, r.type AS tipus,
            o.due_amount, o.discount, o.paid_amount, o.with_teacher, o.status,
            DATE_FORMAT(IFNULL(o.due_date, r.due_date), '%Y. %m. %d.') AS hatarido
        FROM obligations o
        JOIN requests r ON r.id = o.request_id
        JOIN school_years sy ON sy.id = r.school_year_id
        WHERE o.student_id = ? AND sy.institution_id = ?
            AND r.state IN ('open', 'closed')
            AND o.status IN ('open', 'partial', 'with_teacher')
            AND o.paid_amount + o.discount < o.due_amount
        ORDER BY IFNULL(o.due_date, r.due_date) IS NULL, IFNULL(o.due_date, r.due_date), o.id`, [diakId, intezmenyId]);
    return sorok;
}

async function kovetkezoSzam(kapcsolat, intezmenyId) {
    const ev = new Date().getFullYear();
    const [sorok] = await kapcsolat.query(`SELECT number FROM receipts WHERE institution_id = ? AND number LIKE ? ORDER BY number DESC LIMIT 1 FOR UPDATE`, [intezmenyId, ev + '/%']);
    const utolso = sorok.length > 0 ? Number(sorok[0].number.split('/')[1]) : 0;
    return ev + '/' + String(utolso + 1).padStart(6, '0');
}

router.get('/students/:id/open-items', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [diak] = await pool.query('SELECT id FROM students WHERE id = ? AND institution_id = ?', [req.params.id, req.user.institutionId]);
        if (diak.length === 0) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }

        const sorok = await nyitottTetelek(pool, req.params.id, req.user.institutionId);
        res.json(sorok.map(o => ({
            id: o.id,
            cim: o.cim,
            tipus: o.tipus,
            fizetendo: o.due_amount - o.discount,
            befizetve: o.paid_amount,
            hatralek: o.due_amount - o.discount - o.paid_amount,
            ofonel: o.with_teacher,
            hatarido: o.hatarido
        })));
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/receipts', bejelentkezve, csakAdmin, async (req, res) => {
    const { diakId, tetelek, keszpenz, utalas, megjegyzes } = req.body;
    const megjegyzesErtek = megjegyzes ? megjegyzes.trim() : '';

    if (!Number.isInteger(diakId)) {
        return res.status(400).json({ error: 'Válassz diákot.' });
    }
    if (!Array.isArray(tetelek) || tetelek.length === 0) {
        return res.status(400).json({ error: 'Jelölj ki legalább egy tételt.' });
    }
    if (tetelek.some(t => !Number.isInteger(t.kotelezettsegId) || !Number.isInteger(t.osszeg) || t.osszeg <= 0)) {
        return res.status(400).json({ error: 'Hibás tétel vagy összeg.' });
    }
    if (new Set(tetelek.map(t => t.kotelezettsegId)).size !== tetelek.length) {
        return res.status(400).json({ error: 'Egy tétel csak egyszer szerepelhet.' });
    }
    if (!Number.isInteger(keszpenz) || !Number.isInteger(utalas) || keszpenz < 0 || utalas < 0) {
        return res.status(400).json({ error: 'Hibás befizetési összeg.' });
    }

    const osszesen = tetelek.reduce((s, t) => s + t.osszeg, 0);
    if (keszpenz + utalas !== osszesen) {
        return res.status(400).json({ error: 'A készpénz és az utalás együtt ' + osszesen + ' Ft kell legyen.' });
    }

    const kapcsolat = await pool.getConnection();
    try {
        await kapcsolat.beginTransaction();

        const [diak] = await kapcsolat.query(`SELECT id FROM students WHERE id = ? AND institution_id = ?`, [diakId, req.user.institutionId]);
        if (diak.length === 0) {
            await kapcsolat.rollback();
            return res.status(404).json({ error: 'A diák nem található.' });
        }

        const nyitott = await nyitottTetelek(kapcsolat, diakId, req.user.institutionId);
        for (const t of tetelek) {
            const o = nyitott.find(n => n.id === t.kotelezettsegId);
            if (!o) {
                await kapcsolat.rollback();
                return res.status(400).json({ error: 'Az egyik tétel már nem fizethető. Frissítsd a listát.' });
            }
            const hatralek = o.due_amount - o.discount - o.paid_amount;
            if (t.osszeg > hatralek) {
                await kapcsolat.rollback();
                return res.status(400).json({ error: '„' + o.cim + '”: legfeljebb ' + hatralek + ' Ft fizethető.' });
            }
        }

        const szam = await kovetkezoSzam(kapcsolat, req.user.institutionId);
        const [bizonylat] = await kapcsolat.query(`INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, note, source, recorded_by)
            VALUES (?, ?, ?, ?, ?, ?, 'desk', ?)`,
            [req.user.institutionId, szam, diakId, keszpenz, utalas, megjegyzesErtek || null, req.user.id]);

        let maradekKeszpenz = keszpenz;
        for (const t of tetelek) {
            const o = nyitott.find(n => n.id === t.kotelezettsegId);
            const tetelKeszpenz = Math.min(maradekKeszpenz, t.osszeg);
            maradekKeszpenz -= tetelKeszpenz;

            await kapcsolat.query('INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (?, ?, ?, ?)',
                [bizonylat.insertId, o.id, tetelKeszpenz, t.osszeg - tetelKeszpenz]);

            const uj = { ...o, paid_amount: o.paid_amount + t.osszeg };
            await kapcsolat.query('UPDATE obligations SET paid_amount = ?, status = ? WHERE id = ?',
                [uj.paid_amount, ujStatusz(uj, o.discount), o.id]);
        }

        await kapcsolat.commit();
        res.status(201).json({ id: bizonylat.insertId, szam: szam, osszeg: osszesen, message: 'A befizetés rögzítve: ' + szam });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

export default router;