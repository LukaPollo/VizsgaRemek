import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [tanarok] = await pool.query(`SELECT id, name AS nev FROM users WHERE institution_id = ? AND role = 'teacher' AND active = TRUE ORDER BY name`, [req.user.institutionId]);
        res.json(tanarok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;