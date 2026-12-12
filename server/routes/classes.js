import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [osztalyok] = await pool.query(`SELECT c.id, c.name AS nev, c.grade AS evfolyam, (SELECT COUNT(*) FROM students s WHERE s.class_id = c.id AND s.status = 'active') AS letszam FROM classes c JOIN school_years sy ON sy.id = c.school_year_id WHERE sy.institution_id = ? AND sy.is_active = TRUE ORDER BY c.grade, c.name`, [req.user.institutionId]);
        
        const [tanarok] = await pool.query(`SELECT ct.class_id, ct.is_deputy, u.name FROM class_teachers ct JOIN users u ON u.id = ct.user_id JOIN classes c ON c.id = ct.class_id JOIN school_years sy ON sy.id = c.school_year_id WHERE sy.institution_id = ? AND sy.is_active = TRUE`, [req.user.institutionId]);

        for (const o of osztalyok) {
            o.ofo = null;
            o.helyettes = null;

            for (const t of tanarok) {
                if (t.class_id === o.id) {
                    if (t.is_deputy === 1) {
                        o.helyettes = t.name;
                    } else {
                        o.ofo = t.name;
                    }
                }
            }
        }

        res.json(osztalyok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;