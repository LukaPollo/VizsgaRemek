import express from 'express';

const router = express.Router();

router.get('/api/v1/institutions', async (req, res) => {
    try {
        const [rows] = await pool.query("SELECT code, short_name AS shortName, name FROM institutions WHERE status = 'active' ORDER BY short_name");
        res.json(rows);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: err });
    }
});

export default router;