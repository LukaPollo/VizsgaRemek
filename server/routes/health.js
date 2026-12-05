import express from 'express';
import pool from '../src/db.js';

const router = express.Router();

router.get('/', async (req, res) => {
    try {
        const [rows] = await pool.query("SELECT VERSION() AS version, DATABASE() AS db, (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE()) AS tables");
        res.json({ status: 'ok', mysql: rows[0].version, database: rows[0].db, tables: rows[0].tables });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;