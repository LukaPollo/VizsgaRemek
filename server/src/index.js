import express from 'express';
import pool from '../src/db.js';
import 'dotenv/config';

const app = express();
app.use(express.json());

const port = process.env.PORT || 3000;

// test route
app.get('/api/v1/health', async (req, res) => {
    try {
        const [rows] = await pool.query(
            `SELECT VERSION() AS version,
                    DATABASE() AS db,
                    (SELECT COUNT(*) FROM information_schema.tables
                      WHERE table_schema = DATABASE()) AS tables`
        );
        res.json({ status: 'ok', mysql: rows[0].version, database: rows[0].db, tables: rows[0].tables });
    } catch (err) {
        console.error(err);
        res.status(500).json({ status: 'error', code: err.code });
    }
});

// Az intézmények listája a belépő ablakhoz (belépés előtt is hívható)
app.get('/api/v1/institutions', async (req, res) => {
    try {
        const [rows] = await pool.query(
            `SELECT code, short_name AS shortName, name
               FROM institutions
              WHERE active = TRUE
              ORDER BY short_name`
        );
        res.json(rows);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

app.listen(port, () => {
    console.log(`A szerver elindult a ${port} porton`);
});