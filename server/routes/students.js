import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [diakok] = await pool.query(`SELECT s.id, s.name AS nev, IFNULL(s.class_id, 0) AS osztalyId, IFNULL(c.name, '–') AS osztaly, s.public_code AS kod, s.om_id AS omAzonosito, u.email, s.active AS aktiv, 0 AS hatralek FROM students s LEFT JOIN classes c ON c.id = s.class_id LEFT JOIN users u ON u.id = s.user_id WHERE s.institution_id = ? ORDER BY s.name`, [req.user.institutionId]);

        for (const d of diakok) {
            d.aktiv = d.aktiv === 1;
        }

        res.json(diakok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;