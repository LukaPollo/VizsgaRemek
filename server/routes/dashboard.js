import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    const iskola = req.user.institutionId;

    try {
        const [mai] = await pool.query(`SELECT COUNT(*) AS db, IFNULL(SUM(cash_amount + transfer_amount), 0) AS osszeg
            FROM receipts
            WHERE institution_id = ? AND DATE(created_at) = CURDATE() AND cancelled_at IS NULL`, [iskola]);

        const [kerelmek] = await pool.query(`SELECT COUNT(*) AS db,
                IFNULL(SUM(r.due_date BETWEEN CURDATE() AND CURDATE() + INTERVAL 6 DAY), 0) AS lejar
            FROM requests r
            JOIN school_years sy ON sy.id = r.school_year_id
            WHERE sy.institution_id = ? AND sy.is_active = TRUE AND r.state = 'open'`, [iskola]);

        const [hatralek] = await pool.query(`SELECT IFNULL(SUM(o.due_amount - o.discount - o.paid_amount), 0) AS osszeg,
                COUNT(DISTINCT o.student_id) AS diakok
            FROM obligations o
            JOIN requests r ON r.id = o.request_id
            JOIN school_years sy ON sy.id = r.school_year_id
            WHERE sy.institution_id = ? AND r.state IN ('open', 'closed')
                AND o.status IN ('open', 'partial', 'with_teacher')
                AND o.paid_amount + o.discount < o.due_amount`, [iskola]);

        const [kassza] = await pool.query(`SELECT IFNULL(SUM(r.cash_amount), 0) AS osszeg
            FROM receipts r
            WHERE r.institution_id = ? AND r.cancelled_at IS NULL
                AND NOT EXISTS (SELECT 1 FROM cash_closings z WHERE z.institution_id = r.institution_id AND z.day = DATE(r.created_at))`, [iskola]);

        const [maLezarva] = await pool.query('SELECT id FROM cash_closings WHERE institution_id = ? AND day = CURDATE()', [iskola]);

        const [kiadas] = await pool.query(`SELECT p.name AS nev, SUM(ol.qty) AS db
            FROM order_lines ol
            JOIN products p ON p.id = ol.product_id
            JOIN obligations o ON o.id = ol.obligation_id
            JOIN requests r ON r.id = o.request_id
            JOIN school_years sy ON sy.id = r.school_year_id
            WHERE sy.institution_id = ? AND ol.item_status IN ('received', 'sent', 'with_teacher') AND o.status <> 'cancelled'
            GROUP BY p.id, p.name
            ORDER BY db DESC`, [iskola]);

        const [hataridok] = await pool.query(`SELECT r.title AS cim, DATE_FORMAT(r.due_date, '%Y-%m-%d') AS hatarido,
                IFNULL(SUM(o.status IN ('paid', 'waived')), 0) AS fizetett,
                IFNULL(SUM(o.status <> 'cancelled' AND (r.type = 'payment' OR o.due_amount > 0)), 0) AS osszes
            FROM requests r
            JOIN school_years sy ON sy.id = r.school_year_id
            LEFT JOIN obligations o ON o.request_id = r.id
            WHERE sy.institution_id = ? AND sy.is_active = TRUE AND r.state = 'open' AND r.due_date >= CURDATE()
            GROUP BY r.id, r.title, r.due_date
            ORDER BY r.due_date
            LIMIT 8`, [iskola]);

        const [napok] = await pool.query(`SELECT DATE_FORMAT(DATE(created_at), '%Y-%m-%d') AS nap, SUM(cash_amount + transfer_amount) AS osszeg
            FROM receipts
            WHERE institution_id = ? AND cancelled_at IS NULL AND created_at >= CURDATE() - INTERVAL 6 DAY
            GROUP BY DATE(created_at)`, [iskola]);

        const [esemenyek] = await pool.query(`SELECT e.tipus, DATE_FORMAT(e.ido, '%Y-%m-%d %H:%i') AS idopont, e.cim, e.extra, e.osszeg FROM (
                SELECT 'bizonylat' AS tipus, r.created_at AS ido, r.number AS cim, s.name AS extra, r.cash_amount + r.transfer_amount AS osszeg
                FROM receipts r JOIN students s ON s.id = r.student_id
                WHERE r.institution_id = ? AND r.created_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'sztorno', r.cancelled_at, r.number, s.name, r.cash_amount + r.transfer_amount
                FROM receipts r JOIN students s ON s.id = r.student_id
                WHERE r.institution_id = ? AND r.cancelled_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'beszedes', co.collected_at, s.name, u.name, co.amount
                FROM collections co
                JOIN obligations o ON o.id = co.obligation_id
                JOIN students s ON s.id = o.student_id
                JOIN users u ON u.id = co.teacher_id
                WHERE s.institution_id = ? AND co.cancelled_at IS NULL AND co.collected_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'leadas', h.submitted_at, c.name, u.name, h.expected_amount
                FROM cash_handovers h JOIN classes c ON c.id = h.class_id JOIN users u ON u.id = h.teacher_id
                WHERE h.institution_id = ? AND h.submitted_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT IF(h.status = 'rejected', 'visszadobas', 'atvetel'), h.received_at, c.name, u.name, IFNULL(h.counted_amount, h.expected_amount)
                FROM cash_handovers h JOIN classes c ON c.id = h.class_id JOIN users u ON u.id = h.teacher_id
                WHERE h.institution_id = ? AND h.received_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'zaras', z.created_at, DATE_FORMAT(z.day, '%Y. %m. %d.'), NULL, z.counted_cash
                FROM cash_closings z
                WHERE z.institution_id = ? AND z.created_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'kerelem', r.published_at, r.title, NULL, NULL
                FROM requests r JOIN school_years sy ON sy.id = r.school_year_id
                WHERE sy.institution_id = ? AND r.published_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'kerelem_letrehozva', r.created_at, r.title, NULL, NULL
                FROM requests r JOIN school_years sy ON sy.id = r.school_year_id
                WHERE sy.institution_id = ? AND r.created_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT IF(r.state = 'cancelled', 'kerelem_visszavonva', 'kerelem_lezarva'), r.closed_at, r.title, NULL, NULL
                FROM requests r JOIN school_years sy ON sy.id = r.school_year_id
                WHERE sy.institution_id = ? AND r.closed_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'rendeles', MAX(ol.created_at), r.title, NULL, COUNT(DISTINCT o.student_id)
                FROM order_lines ol
                JOIN obligations o ON o.id = ol.obligation_id
                JOIN requests r ON r.id = o.request_id
                JOIN school_years sy ON sy.id = r.school_year_id
                WHERE sy.institution_id = ? AND ol.created_at >= NOW() - INTERVAL 7 DAY
                GROUP BY r.id, r.title, DATE(ol.created_at)
                UNION ALL
                SELECT 'visszafizetes', o.refunded_at, s.name, r.title, o.paid_amount
                FROM obligations o
                JOIN students s ON s.id = o.student_id
                JOIN requests r ON r.id = o.request_id
                WHERE s.institution_id = ? AND o.refunded_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'beszedes_vissza', co.cancelled_at, s.name, u.name, co.amount
                FROM collections co
                JOIN obligations o ON o.id = co.obligation_id
                JOIN students s ON s.id = o.student_id
                JOIN users u ON u.id = co.teacher_id
                WHERE s.institution_id = ? AND co.cancelled_at >= NOW() - INTERVAL 7 DAY
                UNION ALL
                SELECT 'diak', MAX(s.created_at), MIN(s.name), NULL, COUNT(*)
                FROM students s
                WHERE s.institution_id = ? AND s.created_at >= NOW() - INTERVAL 7 DAY
                GROUP BY DATE_FORMAT(s.created_at, '%Y-%m-%d %H:%i')
                UNION ALL
                SELECT 'fiok', i.used_at, IFNULL(s.name, i.email), i.role, NULL
                FROM invitations i
                LEFT JOIN students s ON s.id = i.student_id
                WHERE i.institution_id = ? AND i.used_at >= NOW() - INTERVAL 7 DAY
            ) e
            ORDER BY e.ido DESC
            LIMIT 40`, Array(14).fill(iskola));

        res.json({
            maiOsszeg: Number(mai[0].osszeg),
            maiDb: mai[0].db,
            nyitottKerelmek: kerelmek[0].db,
            hamarosanLejar: Number(kerelmek[0].lejar),
            hatralek: Number(hatralek[0].osszeg),
            hatralekDiakok: hatralek[0].diakok,
            kassza: Number(kassza[0].osszeg),
            maLezarva: maLezarva.length > 0,
            kiadasDb: kiadas.reduce((s, k) => s + Number(k.db), 0),
            kiadasTargyak: kiadas.map(k => k.nev),
            hataridok: hataridok.map(h => ({ ...h, fizetett: Number(h.fizetett), osszes: Number(h.osszes) })),
            napok: napok.map(n => ({ nap: n.nap, osszeg: Number(n.osszeg) })),
            esemenyek: esemenyek.map(e => ({
                tipus: e.tipus,
                idopont: e.idopont,
                cim: e.cim,
                extra: e.extra,
                osszeg: e.osszeg === null ? null : Number(e.osszeg)
            }))
        });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;
