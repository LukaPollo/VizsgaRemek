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

export default router;