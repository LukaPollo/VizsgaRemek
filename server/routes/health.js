import express from 'express';

const router = express.Router();

router.get('/api/v1/health', async (req, res) => {
    try {
        const [rows] = await pool.query("SELECT VERSION() AS version, DATABASE() AS db, (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE()) AS tables");
        res.json({ status: 'ok', mysql: rows[0].version, database: rows[0].db, tables: rows[0].tables });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: err });
    }
});

export default router;