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

async function hianyzoAdatok(kapcsolat, intezmenyId) {
    const [sorok] = await kapcsolat.query('SELECT name, foundation_name, address, tax_number FROM institutions WHERE id = ?', [intezmenyId]);
    const i = sorok[0];
    const ures = ertek => !ertek || ertek.trim() === '';
    const hiany = [];
    if (ures(i.name)) hiany.push('iskola neve');
    if (ures(i.foundation_name)) hiany.push('alapítvány neve');
    if (ures(i.address)) hiany.push('cím');
    if (ures(i.tax_number)) hiany.push('adószám');
    return hiany;
}

async function maLezarva(kapcsolat, intezmenyId) {
    const [sorok] = await kapcsolat.query('SELECT id FROM cash_closings WHERE institution_id = ? AND day = CURDATE()', [intezmenyId]);
    return sorok.length > 0;
}

function hianyUzenet(hiany) {
    return 'Nem állítható ki bizonylat, mert hiányoznak az iskola adatai: ' + hiany.join(', ') + '.';
}

router.get('/status', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const hiany = await hianyzoAdatok(pool, req.user.institutionId);
        const lezarva = await maLezarva(pool, req.user.institutionId);
        res.json({ hianyzik: hiany, maLezarva: lezarva });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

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

        const hiany = await hianyzoAdatok(kapcsolat, req.user.institutionId);
        if (hiany.length > 0) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: hianyUzenet(hiany) });
        }
        if (await maLezarva(kapcsolat, req.user.institutionId)) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'A mai pénztári nap már le van zárva, ma már nem rögzíthető bizonylat.' });
        }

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
            [req.user.institutionId, szam, diakId, keszpenz, utalas, megjegyzesErtek || null, req.user.userId]);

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

router.get('/receipts', bejelentkezve, csakAdmin, async (req, res) => {
    const datumMinta = /^\d{4}-\d{2}-\d{2}$/;
    if (!datumMinta.test(req.query.tol || '') || !datumMinta.test(req.query.ig || '')) {
        return res.status(400).json({ error: 'Hibás dátum.' });
    }

    try {
        const [sorok] = await pool.query(`SELECT r.id, r.number AS szam, DATE_FORMAT(r.created_at, '%Y. %m. %d. %H:%i') AS datum,
                s.name AS diak, s.public_code AS kod, IFNULL(c.name, '–') AS osztaly,
                r.cash_amount AS keszpenz, r.transfer_amount AS utalas, r.source AS forras, r.note AS megjegyzes,
                r.cancelled_at IS NOT NULL AS sztornozott, r.cancel_reason AS sztornoOka, u.name AS rogzitette
            FROM receipts r
            JOIN students s ON s.id = r.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            JOIN users u ON u.id = r.recorded_by
            WHERE r.institution_id = ? AND DATE(r.created_at) BETWEEN ? AND ?
            ORDER BY r.created_at DESC, r.id DESC
            LIMIT 2000`, [req.user.institutionId, req.query.tol, req.query.ig]);
        res.json(sorok.map(s => ({ ...s, sztornozott: s.sztornozott === 1 })));
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/receipts/:id/cancel', bejelentkezve, csakAdmin, async (req, res) => {
    const indoklas = req.body.indoklas ? req.body.indoklas.trim() : '';
    if (indoklas.length < 3) {
        return res.status(400).json({ error: 'Add meg a sztornó okát.' });
    }

    const kapcsolat = await pool.getConnection();
    try {
        await kapcsolat.beginTransaction();

        const [bizonylatok] = await kapcsolat.query(`SELECT id, number, cancelled_at FROM receipts WHERE id = ? AND institution_id = ? FOR UPDATE`, [req.params.id, req.user.institutionId]);
        if (bizonylatok.length === 0) {
            await kapcsolat.rollback();
            return res.status(404).json({ error: 'A bizonylat nem található.' });
        }
        const b = bizonylatok[0];
        if (b.cancelled_at !== null) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'Ez a bizonylat már sztornózva van.' });
        }

        const [tetelek] = await kapcsolat.query(`SELECT p.cash_amount, p.transfer_amount, o.id, o.due_amount, o.discount, o.paid_amount, o.with_teacher, o.status
            FROM payments p
            JOIN obligations o ON o.id = p.obligation_id
            WHERE p.receipt_id = ?
            FOR UPDATE`, [b.id]);
        if (tetelek.some(t => t.status === 'cancelled')) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'A bizonylat egy visszavont kérelemhez tartozik. Ott a pénzt visszafizetéssel kell rendezni, nem sztornóval.' });
        }

        for (const t of tetelek) {
            const uj = { ...t, paid_amount: Math.max(t.paid_amount - t.cash_amount - t.transfer_amount, 0) };
            const allapot = t.status === 'waived' ? 'waived' : ujStatusz(uj, t.discount);
            await kapcsolat.query('UPDATE obligations SET paid_amount = ?, status = ? WHERE id = ?', [uj.paid_amount, allapot, t.id]);
        }

        await kapcsolat.query('UPDATE receipts SET cancelled_at = NOW(), cancelled_by = ?, cancel_reason = ? WHERE id = ?', [req.user.userId, indoklas, b.id]);

        await kapcsolat.commit();
        res.json({ message: 'A(z) ' + b.number + ' bizonylat sztornózva. Az összeg visszakerült a diák hátralékába.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.get('/receipts/:id', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [fej] = await pool.query(`SELECT r.id, r.number AS szam, DATE_FORMAT(r.created_at, '%Y. %m. %d. %H:%i') AS datum,
                r.cash_amount AS keszpenz, r.transfer_amount AS utalas, r.note AS megjegyzes, r.source AS forras, r.handover_id AS leadasId,
                DATE_FORMAT(r.cancelled_at, '%Y. %m. %d. %H:%i') AS sztornozva, r.cancel_reason AS sztornoOka,
                s.name AS diak, s.public_code AS kod, IFNULL(c.name, '–') AS osztaly, u.name AS rogzitette,
                i.name AS iskola, i.foundation_name AS alapitvany, i.address AS cim, i.tax_number AS adoszam
            FROM receipts r
            JOIN students s ON s.id = r.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            JOIN users u ON u.id = r.recorded_by
            JOIN institutions i ON i.id = r.institution_id
            WHERE r.id = ? AND r.institution_id = ?`, [req.params.id, req.user.institutionId]);
        if (fej.length === 0) {
            return res.status(404).json({ error: 'A bizonylat nem található.' });
        }

        const [tetelek] = await pool.query(`SELECT rq.title AS cim, p.cash_amount AS keszpenz, p.transfer_amount AS utalas
            FROM payments p
            JOIN obligations o ON o.id = p.obligation_id
            JOIN requests rq ON rq.id = o.request_id
            WHERE p.receipt_id = ?
            ORDER BY p.id`, [req.params.id]);

        res.json({ ...fej[0], tetelek: tetelek });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/day', bejelentkezve, csakAdmin, async (req, res) => {
    const nap = /^\d{4}-\d{2}-\d{2}$/.test(req.query.nap || '') ? req.query.nap : null;
    if (!nap) {
        return res.status(400).json({ error: 'Hibás dátum.' });
    }

    try {
        const [bizonylatok] = await pool.query(`SELECT r.id, r.number AS szam, DATE_FORMAT(r.created_at, '%H:%i') AS ido,
                s.name AS diak, r.cash_amount AS keszpenz, r.transfer_amount AS utalas, r.source AS forras,
                r.cancelled_at IS NOT NULL AS sztornozott
            FROM receipts r
            JOIN students s ON s.id = r.student_id
            WHERE r.institution_id = ? AND DATE(r.created_at) = ?
            ORDER BY r.created_at, r.id`, [req.user.institutionId, nap]);

        const lista = bizonylatok.map(b => ({ ...b, sztornozott: b.sztornozott === 1 }));
        const ervenyes = lista.filter(b => !b.sztornozott);
        const osszeg = (feltetel, mezo) => ervenyes.filter(feltetel).reduce((s, b) => s + b[mezo], 0);

        const [zarasok] = await pool.query(`SELECT z.expected_cash AS vart, z.counted_cash AS szamolt, z.note AS megjegyzes,
                u.name AS lezarta, DATE_FORMAT(z.created_at, '%Y. %m. %d. %H:%i') AS idopont
            FROM cash_closings z
            JOIN users u ON u.id = z.closed_by
            WHERE z.institution_id = ? AND z.day = ?`, [req.user.institutionId, nap]);

        const [ma] = await pool.query('SELECT DATE_FORMAT(CURDATE(), \'%Y-%m-%d\') AS ma');

        res.json({
            bizonylatok: lista,
            penztarKeszpenz: osszeg(b => b.forras === 'desk', 'keszpenz'),
            penztarUtalas: osszeg(b => b.forras === 'desk', 'utalas'),
            leadasKeszpenz: osszeg(b => b.forras === 'handover', 'keszpenz'),
            darab: ervenyes.length,
            sztornoDarab: lista.length - ervenyes.length,
            zaras: zarasok.length > 0 ? zarasok[0] : null,
            jovobeli: nap > ma[0].ma
        });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/day/close', bejelentkezve, csakAdmin, async (req, res) => {
    const { nap, szamolt, megjegyzes } = req.body;
    const megjegyzesErtek = megjegyzes ? megjegyzes.trim() : '';

    if (!/^\d{4}-\d{2}-\d{2}$/.test(nap || '')) {
        return res.status(400).json({ error: 'Hibás dátum.' });
    }
    if (!Number.isInteger(szamolt) || szamolt < 0) {
        return res.status(400).json({ error: 'Add meg a megszámolt készpénzt.' });
    }

    try {
        const [ma] = await pool.query('SELECT DATE_FORMAT(CURDATE(), \'%Y-%m-%d\') AS ma');
        if (nap > ma[0].ma) {
            return res.status(400).json({ error: 'Jövőbeli napot nem lehet lezárni.' });
        }

        const [zarasok] = await pool.query('SELECT id FROM cash_closings WHERE institution_id = ? AND day = ?', [req.user.institutionId, nap]);
        if (zarasok.length > 0) {
            return res.status(400).json({ error: 'Ez a nap már le van zárva.' });
        }

        const [vartSor] = await pool.query(`SELECT IFNULL(SUM(cash_amount), 0) AS vart FROM receipts
            WHERE institution_id = ? AND DATE(created_at) = ? AND cancelled_at IS NULL`, [req.user.institutionId, nap]);
        const vart = Number(vartSor[0].vart);

        if (szamolt !== vart && megjegyzesErtek.length < 3) {
            return res.status(400).json({ error: 'Eltérésnél add meg az okát a megjegyzésben.' });
        }

        await pool.query(`INSERT INTO cash_closings (institution_id, day, expected_cash, counted_cash, note, closed_by) VALUES (?, ?, ?, ?, ?, ?)`,
            [req.user.institutionId, nap, vart, szamolt, megjegyzesErtek || null, req.user.userId]);

        res.status(201).json({ message: 'A nap lezárva. Várt készpénz: ' + vart.toLocaleString('hu-HU') + ' Ft, megszámolt: ' + szamolt.toLocaleString('hu-HU') + ' Ft.' });
    } catch (err) {
        if (err.code === 'ER_DUP_ENTRY') {
            return res.status(400).json({ error: 'Ez a nap már le van zárva.' });
        }
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/handovers', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [sorok] = await pool.query(`SELECT h.id, u.name AS tanar, c.name AS osztaly, h.expected_amount AS osszeg, h.note AS megjegyzes,
                DATE_FORMAT(h.submitted_at, '%Y. %m. %d. %H:%i') AS leadva,
                (SELECT COUNT(DISTINCT o.student_id) FROM collections co JOIN obligations o ON o.id = co.obligation_id
                    WHERE co.handover_id = h.id AND co.cancelled_at IS NULL) AS diakok
            FROM cash_handovers h
            JOIN users u ON u.id = h.teacher_id
            JOIN classes c ON c.id = h.class_id
            WHERE h.institution_id = ? AND h.status = 'submitted'
            ORDER BY h.submitted_at`, [req.user.institutionId]);
        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/handovers/history', bejelentkezve, csakAdmin, async (req, res) => {
    const datumMinta = /^\d{4}-\d{2}-\d{2}$/;
    if (!datumMinta.test(req.query.tol || '') || !datumMinta.test(req.query.ig || '')) {
        return res.status(400).json({ error: 'Hibás dátum.' });
    }

    try {
        const [sorok] = await pool.query(`SELECT h.id, DATE_FORMAT(h.submitted_at, '%Y. %m. %d. %H:%i') AS leadva,
                c.name AS osztaly, t.name AS tanar, h.expected_amount AS vart, h.counted_amount AS szamolt,
                h.status AS allapot, h.note AS megjegyzes, h.difference_reason AS ok,
                a.name AS atvette, DATE_FORMAT(h.received_at, '%Y. %m. %d. %H:%i') AS atveve
            FROM cash_handovers h
            JOIN classes c ON c.id = h.class_id
            JOIN users t ON t.id = h.teacher_id
            LEFT JOIN users a ON a.id = h.received_by
            WHERE h.institution_id = ? AND DATE(h.submitted_at) BETWEEN ? AND ?
            ORDER BY h.submitted_at DESC, h.id DESC`, [req.user.institutionId, req.query.tol, req.query.ig]);
        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/closings', bejelentkezve, csakAdmin, async (req, res) => {
    const datumMinta = /^\d{4}-\d{2}-\d{2}$/;
    if (!datumMinta.test(req.query.tol || '') || !datumMinta.test(req.query.ig || '')) {
        return res.status(400).json({ error: 'Hibás dátum.' });
    }

    try {
        const [sorok] = await pool.query(`SELECT DATE_FORMAT(z.day, '%Y. %m. %d.') AS nap, z.expected_cash AS vart, z.counted_cash AS szamolt,
                z.note AS megjegyzes, u.name AS lezarta, DATE_FORMAT(z.created_at, '%H:%i') AS ido
            FROM cash_closings z
            JOIN users u ON u.id = z.closed_by
            WHERE z.institution_id = ? AND z.day BETWEEN ? AND ?
            ORDER BY z.day DESC`, [req.user.institutionId, req.query.tol, req.query.ig]);
        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/handovers/:id/items', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [leadas] = await pool.query('SELECT id FROM cash_handovers WHERE id = ? AND institution_id = ?', [req.params.id, req.user.institutionId]);
        if (leadas.length === 0) {
            return res.status(404).json({ error: 'A leadás nem található.' });
        }

        const [sorok] = await pool.query(`SELECT co.id, s.name AS diak, r.title AS kerelem, co.amount AS osszeg,
                DATE_FORMAT(co.collected_at, '%Y. %m. %d.') AS beszedve
            FROM collections co
            JOIN obligations o ON o.id = co.obligation_id
            JOIN students s ON s.id = o.student_id
            JOIN requests r ON r.id = o.request_id
            WHERE co.handover_id = ? AND co.cancelled_at IS NULL
            ORDER BY s.name, r.title`, [req.params.id]);
        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/handovers/:id/accept', bejelentkezve, csakAdmin, async (req, res) => {
    const { szamolt, indoklas } = req.body;
    const indoklasErtek = indoklas ? indoklas.trim() : '';

    if (!Number.isInteger(szamolt) || szamolt < 0) {
        return res.status(400).json({ error: 'Add meg a megszámolt összeget.' });
    }

    const kapcsolat = await pool.getConnection();
    try {
        await kapcsolat.beginTransaction();

        const hiany = await hianyzoAdatok(kapcsolat, req.user.institutionId);
        if (hiany.length > 0) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: hianyUzenet(hiany) });
        }
        if (await maLezarva(kapcsolat, req.user.institutionId)) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'A mai pénztári nap már le van zárva, ma már nem rögzíthető bizonylat.' });
        }

        const [leadasok] = await kapcsolat.query(`SELECT id, expected_amount, status FROM cash_handovers WHERE id = ? AND institution_id = ? FOR UPDATE`, [req.params.id, req.user.institutionId]);
        if (leadasok.length === 0) {
            await kapcsolat.rollback();
            return res.status(404).json({ error: 'A leadás nem található.' });
        }
        const h = leadasok[0];
        if (h.status !== 'submitted') {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'Ezt a leadást már feldolgozták.' });
        }
        if (szamolt !== h.expected_amount && indoklasErtek.length < 3) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'Eltérésnél add meg az okát.' });
        }

        const [beszedesek] = await kapcsolat.query(`SELECT co.obligation_id, co.amount, o.student_id, o.due_amount, o.discount, o.paid_amount, o.with_teacher
            FROM collections co
            JOIN obligations o ON o.id = co.obligation_id
            WHERE co.handover_id = ? AND co.cancelled_at IS NULL`, [h.id]);
        if (beszedesek.length === 0) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'Ebben a leadásban nincs beszedés.' });
        }

        const diakok = {};
        for (const b of beszedesek) {
            if (!diakok[b.student_id]) {
                diakok[b.student_id] = {};
            }
            const kotelezettsegek = diakok[b.student_id];
            if (!kotelezettsegek[b.obligation_id]) {
                kotelezettsegek[b.obligation_id] = { ...b, osszeg: 0 };
            }
            kotelezettsegek[b.obligation_id].osszeg += b.amount;
        }

        const szamok = [];
        for (const diakId of Object.keys(diakok)) {
            const lista = Object.values(diakok[diakId]);
            const osszeg = lista.reduce((s, o) => s + o.osszeg, 0);
            const szam = await kovetkezoSzam(kapcsolat, req.user.institutionId);

            const [bizonylat] = await kapcsolat.query(`INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, note, source, handover_id, recorded_by)
                VALUES (?, ?, ?, ?, 0, ?, 'handover', ?, ?)`,
                [req.user.institutionId, szam, diakId, osszeg, 'Ofői leadás #' + h.id, h.id, req.user.userId]);

            for (const o of lista) {
                await kapcsolat.query('INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (?, ?, ?, 0)',
                    [bizonylat.insertId, o.obligation_id, o.osszeg]);

                const uj = { ...o, with_teacher: Math.max(o.with_teacher - o.osszeg, 0) };
                await kapcsolat.query('UPDATE obligations SET with_teacher = ?, status = ? WHERE id = ?',
                    [uj.with_teacher, ujStatusz(uj, o.discount), o.obligation_id]);
            }
            szamok.push(szam);
        }

        const elteres = szamolt !== h.expected_amount;
        await kapcsolat.query(`UPDATE cash_handovers SET status = ?, counted_amount = ?, difference_reason = ?, received_by = ?, received_at = NOW() WHERE id = ?`,
            [elteres ? 'accepted_with_difference' : 'accepted', szamolt, elteres ? indoklasErtek : null, req.user.userId, h.id]);

        await kapcsolat.commit();
        res.json({ message: 'A leadás átvéve, ' + szamok.length + ' bizonylat készült (' + szamok[0] + (szamok.length > 1 ? ' – ' + szamok[szamok.length - 1] : '') + ').' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.post('/handovers/:id/reject', bejelentkezve, csakAdmin, async (req, res) => {
    const indoklasErtek = req.body.indoklas ? req.body.indoklas.trim() : '';
    if (indoklasErtek.length < 3) {
        return res.status(400).json({ error: 'Add meg, miért dobod vissza a leadást.' });
    }

    const kapcsolat = await pool.getConnection();
    try {
        await kapcsolat.beginTransaction();

        const [leadasok] = await kapcsolat.query(`SELECT id, status FROM cash_handovers WHERE id = ? AND institution_id = ? FOR UPDATE`, [req.params.id, req.user.institutionId]);
        if (leadasok.length === 0) {
            await kapcsolat.rollback();
            return res.status(404).json({ error: 'A leadás nem található.' });
        }
        if (leadasok[0].status !== 'submitted') {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'Ezt a leadást már feldolgozták.' });
        }

        await kapcsolat.query(`UPDATE cash_handovers SET status = 'rejected', difference_reason = ?, received_by = ?, received_at = NOW() WHERE id = ?`,
            [indoklasErtek, req.user.userId, req.params.id]);
        await kapcsolat.query('UPDATE collections SET handover_id = NULL WHERE handover_id = ?', [req.params.id]);

        await kapcsolat.commit();
        res.json({ message: 'A leadás visszadobva. A pénz az osztályfőnöknél marad, újra leadhatja.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

export default router;
