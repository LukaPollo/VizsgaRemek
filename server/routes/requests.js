import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [kerelmek] = await pool.query(`SELECT r.id, r.title AS cim, r.type AS tipus, r.state AS allapot,
                IFNULL(r.amount, 0) AS osszeg, DATE_FORMAT(r.due_date, '%Y. %m. %d.') AS hatarido,
                r.description AS leiras, r.teacher_can_collect AS ofoBeszedhet,
                (SELECT GROUP_CONCAT(c.name ORDER BY c.grade, c.name SEPARATOR ', ')
                    FROM request_classes rc JOIN classes c ON c.id = rc.class_id
                    WHERE rc.request_id = r.id) AS osztalyok,
                (SELECT IFNULL(SUM(o.paid_amount), 0) FROM obligations o
                    WHERE o.request_id = r.id AND o.status <> 'cancelled') AS befizetve,
                (SELECT IFNULL(SUM(o.due_amount - o.discount), 0) FROM obligations o
                    WHERE o.request_id = r.id AND o.status NOT IN ('cancelled', 'waived')) AS fizetendo
            FROM requests r
            JOIN school_years sy ON sy.id = r.school_year_id
            WHERE sy.institution_id = ? AND sy.is_active = TRUE
            ORDER BY r.created_at DESC`, [req.user.institutionId]);

        res.json(kerelmek);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/:id/obligations', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [sorok] = await pool.query(`SELECT o.id, s.name AS nev, IFNULL(c.name, '–') AS osztaly,
                o.due_amount AS osszeg, o.discount AS kedvezmeny, o.discount_reason AS indoklas,
                o.paid_amount AS befizetve, o.with_teacher AS ofonel, o.status AS statusz
            FROM obligations o
            JOIN requests r ON r.id = o.request_id
            JOIN school_years sy ON sy.id = r.school_year_id
            JOIN students s ON s.id = o.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            WHERE o.request_id = ? AND sy.institution_id = ?
            ORDER BY c.grade, c.name, s.name`, [req.params.id, req.user.institutionId]);

        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/', bejelentkezve, csakAdmin, async (req, res) => {
    const { cim, osszeg, hatarido, osztalyIdk, ofoBeszedhet, leiras } = req.body;

    if (!cim || cim.trim().length < 3) {
        return res.status(400).json({ error: 'Add meg a kérelem nevét (legalább 3 karakter).' });
    }
    if (!Number.isInteger(osszeg) || osszeg < 1 || osszeg > 9999999) {
        return res.status(400).json({ error: 'Az összeg 1 és 9 999 999 Ft közötti egész szám legyen.' });
    }
    if (!/^\d{4}-\d{2}-\d{2}$/.test(hatarido || '')) {
        return res.status(400).json({ error: 'Adj meg egy érvényes határidőt.' });
    }
    if (!Array.isArray(osztalyIdk) || osztalyIdk.length === 0) {
        return res.status(400).json({ error: 'Válassz ki legalább egy osztályt.' });
    }

    const kapcsolat = await pool.getConnection();
    try {
        const [tanevek] = await kapcsolat.query('SELECT id FROM school_years WHERE institution_id = ? AND is_active = TRUE', [req.user.institutionId]);
        if (tanevek.length === 0) {
            return res.status(400).json({ error: 'Nincs aktív tanév.' });
        }
        const tanevId = tanevek[0].id;

        const [osztalyok] = await kapcsolat.query('SELECT id FROM classes WHERE school_year_id = ? AND id IN (?)', [tanevId, osztalyIdk]);
        if (osztalyok.length !== osztalyIdk.length) {
            return res.status(400).json({ error: 'A kiválasztott osztályok közül valamelyik nem található.' });
        }

        await kapcsolat.beginTransaction();

        const [uj] = await kapcsolat.query(`INSERT INTO requests (school_year_id, type, title, description, amount, due_date, teacher_can_collect, created_by) VALUES (?, 'payment', ?, ?, ?, ?, ?, ?)`,
            [tanevId, cim.trim(), leiras && leiras.trim() ? leiras.trim() : null, osszeg, hatarido, ofoBeszedhet === true, req.user.userId]);

        const sorok = osztalyIdk.map(id => [uj.insertId, id]);
        await kapcsolat.query('INSERT INTO request_classes (request_id, class_id) VALUES ?', [sorok]);

        await kapcsolat.commit();
        res.status(201).json({ id: uj.insertId, message: 'A kérelem piszkozatként elmentve.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.post('/:id/open', bejelentkezve, csakAdmin, async (req, res) => {
    const kapcsolat = await pool.getConnection();
    try {
        const [kerelmek] = await kapcsolat.query(`SELECT r.id, r.state, r.amount FROM requests r
            JOIN school_years sy ON sy.id = r.school_year_id
            WHERE r.id = ? AND sy.institution_id = ?`, [req.params.id, req.user.institutionId]);
        if (kerelmek.length === 0) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        const k = kerelmek[0];
        if (k.state !== 'draft') {
            return res.status(400).json({ error: 'Csak piszkozatot lehet megnyitni.' });
        }
        if (!k.amount) {
            return res.status(400).json({ error: 'A kérelemhez nincs összeg megadva.' });
        }

        await kapcsolat.beginTransaction();

        const [uj] = await kapcsolat.query(`INSERT INTO obligations (request_id, student_id, due_amount, due_date)
            SELECT r.id, s.id, r.amount, r.due_date
            FROM requests r
            JOIN request_classes rc ON rc.request_id = r.id
            JOIN students s ON s.class_id = rc.class_id
            WHERE r.id = ? AND s.status = 'active'`, [k.id]);

        if (uj.affectedRows === 0) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'A kiválasztott osztályokban nincs aktív diák.' });
        }

        await kapcsolat.query(`UPDATE requests SET state = 'open', published_at = NOW() WHERE id = ?`, [k.id]);

        await kapcsolat.commit();
        res.json({ message: 'A kérelem megnyitva. ' + uj.affectedRows + ' diáknál létrejött a kötelezettség.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

export default router;