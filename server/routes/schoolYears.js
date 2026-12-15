import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();
const OSZTALYNEV = /^(\d{1,2}\/)?(\d{1,2})\.([A-Z]{1,3})$/;

router.get('/active', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [sorok] = await pool.query('SELECT id, title AS cim FROM school_years WHERE institution_id = ? AND is_active = TRUE', [req.user.institutionId]);
        if (sorok.length === 0) {
            return res.status(404).json({ error: 'Nincs aktív tanév.' });
        }
        res.json(sorok[0]);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/rollover', bejelentkezve, csakAdmin, async (req, res) => {
    const { osztalyok, uj9, ofok } = req.body;
    if (!Array.isArray(osztalyok) || !Array.isArray(uj9)) {
        return res.status(400).json({ error: 'Érvénytelen kérés.' });
    }

    const intezmenyId = req.user.institutionId;
    const kapcsolat = await pool.getConnection();

    try {
        const [tanevek] = await kapcsolat.query('SELECT id, title FROM school_years WHERE institution_id = ? AND is_active = TRUE', [intezmenyId]);
        if (tanevek.length === 0) {
            return res.status(400).json({ error: 'Nincs aktív tanév.' });
        }

        const regi = tanevek[0];
        if (!/^\d{4}\/\d{2}$/.test(regi.title)) {
            return res.status(400).json({ error: 'Az aktív tanév neve nem 2026/27 formátumú.' });
        }

        const kezdo = parseInt(regi.title.substring(0, 4));
        const ujCim = (kezdo + 1) + '/' + String(kezdo + 2).substring(2);

        const [letezik] = await kapcsolat.query('SELECT id FROM school_years WHERE institution_id = ? AND title = ?', [intezmenyId, ujCim]);
        if (letezik.length > 0) {
            return res.status(409).json({ error: 'A(z) ' + ujCim + ' tanév már létezik.' });
        }

        const [regiOsztalyok] = await kapcsolat.query('SELECT id FROM classes WHERE school_year_id = ?', [regi.id]);
        if (regiOsztalyok.length !== osztalyok.length) {
            return res.status(400).json({ error: 'Az osztályok listája közben megváltozott. Zárd be az ablakot, és kezdd újra.' });
        }

        const ujNevek = [];
        for (const o of osztalyok) {
            if (!regiOsztalyok.some(r => r.id === o.id)) {
                return res.status(400).json({ error: 'Az osztályok listája közben megváltozott. Zárd be az ablakot, és kezdd újra.' });
            }
            if (o.vegzos) {
                continue;
            }

            const nev = (o.ujNev || '').trim().toUpperCase();
            const m = nev.match(OSZTALYNEV);
            if (!m || parseInt(m[2]) < 9 || parseInt(m[2]) > 13) {
                return res.status(400).json({ error: 'Hibás osztálynév: ' + nev });
            }
            if (ujNevek.includes(nev)) {
                return res.status(400).json({ error: 'Két osztály is ezt a nevet kapná: ' + nev });
            }

            ujNevek.push(nev);
            o.ujNev = nev;
            o.evfolyam = parseInt(m[2]);
        }

        const uj9Nevek = [];
        for (const n of uj9) {
            const nev = String(n).trim().toUpperCase();
            const m = nev.match(OSZTALYNEV);
            if (!m || parseInt(m[2]) !== 9) {
                return res.status(400).json({ error: 'Hibás 9. évfolyamos osztálynév: ' + nev });
            }
            if (ujNevek.includes(nev)) {
                return res.status(400).json({ error: 'Két osztály is ezt a nevet kapná: ' + nev });
            }
            ujNevek.push(nev);
            uj9Nevek.push(nev);
        }

        await kapcsolat.beginTransaction();

        await kapcsolat.query('UPDATE school_years SET is_active = FALSE WHERE institution_id = ?', [intezmenyId]);
        const [ujTanev] = await kapcsolat.query('INSERT INTO school_years (institution_id, title, start_date, end_date, is_active) VALUES (?, ?, ?, ?, TRUE)', [intezmenyId, ujCim, (kezdo + 1) + '-09-01', (kezdo + 2) + '-08-31']);

        for (const o of osztalyok) {
            if (o.vegzos) {
                await kapcsolat.query(`UPDATE users SET active = FALSE WHERE id IN (SELECT user_id FROM students WHERE class_id = ? AND status = 'active' AND user_id IS NOT NULL)`, [o.id]);
                await kapcsolat.query(`UPDATE students SET status = 'graduated' WHERE class_id = ? AND status = 'active'`, [o.id]);
                continue;
            }

            const [uj] = await kapcsolat.query('INSERT INTO classes (school_year_id, name, grade) VALUES (?, ?, ?)', [ujTanev.insertId, o.ujNev, o.evfolyam]);
            await kapcsolat.query(`UPDATE students SET class_id = ? WHERE class_id = ? AND status = 'active'`, [uj.insertId, o.id]);

            if (ofok) {
                await kapcsolat.query('INSERT INTO class_teachers (class_id, user_id, is_deputy) SELECT ?, user_id, is_deputy FROM class_teachers WHERE class_id = ?', [uj.insertId, o.id]);
            }
        }

        for (const nev of uj9Nevek) {
            await kapcsolat.query('INSERT INTO classes (school_year_id, name, grade) VALUES (?, ?, 9)', [ujTanev.insertId, nev]);
        }

        await kapcsolat.commit();
        res.json({ message: 'A tanévváltás kész.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

export default router;