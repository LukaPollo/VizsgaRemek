import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';
import { ujStatusz } from '../components/allapot.js';

const router = express.Router();
const TIPUSOK = ['payment', 'order', 'deposit'];

function adatokEllenorzese(adat, tipus) {
    if (!TIPUSOK.includes(tipus)) {
        return 'Érvénytelen kérelemtípus.';
    }
    if (!adat.cim || adat.cim.trim().length < 3) {
        return 'Add meg a kérelem nevét (legalább 3 karakter).';
    }
    if (tipus === 'payment') {
        if (!Number.isInteger(adat.osszeg) || adat.osszeg < 1 || adat.osszeg > 9999999) {
            return 'Az összeg 1 és 9 999 999 Ft közötti egész szám legyen.';
        }
    } else {
        if (!Array.isArray(adat.tetelek) || adat.tetelek.length === 0) {
            return 'Válassz ki legalább egy tárgyat.';
        }
        if (tipus === 'deposit' && adat.tetelek.length !== 1) {
            return 'Kauciós kérelemhez pontosan egy tárgyat válassz.';
        }
        for (const t of adat.tetelek) {
            if (!Number.isInteger(t.termekId)) {
                return 'Érvénytelen tárgy.';
            }
            if (!Number.isInteger(t.ar) || t.ar < 1 || t.ar > 9999999) {
                return 'A tárgyak ára 1 és 9 999 999 Ft közötti egész szám legyen.';
            }
            if (!Number.isInteger(t.maxDb) || t.maxDb < 1 || t.maxDb > 20) {
                return 'Egy tárgyból diákonként 1 és 20 darab között lehet rendelni.';
            }
        }
    }
    if (!/^\d{4}-\d{2}-\d{2}$/.test(adat.hatarido || '')) {
        return 'Adj meg egy érvényes határidőt.';
    }
    if (!Array.isArray(adat.osztalyIdk) || adat.osztalyIdk.length === 0) {
        return 'Válassz ki legalább egy osztályt.';
    }
    return null;
}

async function tetelekEllenorzese(kapcsolat, tetelek, tipus, intezmenyId) {
    const idk = tetelek.map(t => t.termekId);
    if (new Set(idk).size !== idk.length) {
        return 'Egy tárgy csak egyszer szerepelhet a kérelemben.';
    }

    const [termekek] = await kapcsolat.query('SELECT id, returnable FROM products WHERE institution_id = ? AND active = TRUE AND id IN (?)', [intezmenyId, idk]);
    if (termekek.length !== idk.length) {
        return 'A kiválasztott tárgyak közül valamelyik nem található, vagy ki van vezetve.';
    }
    if (tipus === 'deposit' && termekek[0].returnable !== 1) {
        return 'Kauciós kérelemhez csak visszaadandó tárgy választható.';
    }
    return null;
}

async function tetelekMentese(kapcsolat, kerelemId, tetelek, tipus) {
    await kapcsolat.query('DELETE FROM request_items WHERE request_id = ?', [kerelemId]);
    if (tipus === 'payment') {
        return;
    }
    const sorok = tetelek.map(t => [kerelemId, t.termekId, t.ar, tipus === 'deposit' ? 1 : t.maxDb]);
    await kapcsolat.query('INSERT INTO request_items (request_id, product_id, price, max_qty) VALUES ?', [sorok]);
}

async function kerelemKeresese(kapcsolat, id, intezmenyId) {
    const [sorok] = await kapcsolat.query(`SELECT r.id, r.type, r.state, r.amount, r.school_year_id FROM requests r
        JOIN school_years sy ON sy.id = r.school_year_id
        WHERE r.id = ? AND sy.institution_id = ?`, [id, intezmenyId]);
    return sorok.length > 0 ? sorok[0] : null;
}

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [kerelmek] = await pool.query(`SELECT r.id, r.title AS cim, r.type AS tipus, r.state AS allapot,
                IFNULL(r.amount, 0) AS osszeg, DATE_FORMAT(r.due_date, '%Y. %m. %d.') AS hatarido,
                r.description AS leiras, r.teacher_can_collect AS ofoBeszedhet,
                (SELECT GROUP_CONCAT(c.name ORDER BY c.grade, c.name SEPARATOR ', ')
                    FROM request_classes rc JOIN classes c ON c.id = rc.class_id
                    WHERE rc.request_id = r.id) AS osztalyok,
                (SELECT GROUP_CONCAT(rc.class_id) FROM request_classes rc WHERE rc.request_id = r.id) AS osztalyIdk,
                (SELECT GROUP_CONCAT(p.name ORDER BY p.name SEPARATOR ', ')
                    FROM request_items ri JOIN products p ON p.id = ri.product_id
                    WHERE ri.request_id = r.id) AS tetelek,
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

router.get('/:id/obligations', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [sorok] = await pool.query(`SELECT o.id, s.name AS nev, IFNULL(c.name, '–') AS osztaly,
                o.due_amount AS osszeg, o.discount AS kedvezmeny, o.discount_reason AS indoklas,
                o.with_teacher AS ofonel, o.status AS statusz,
                DATE_FORMAT(o.refunded_at, '%Y. %m. %d.') AS visszaadva,
                (SELECT IFNULL(SUM(p.cash_amount), 0) FROM payments p WHERE p.obligation_id = o.id) AS keszpenz,
                (SELECT IFNULL(SUM(p.transfer_amount), 0) FROM payments p WHERE p.obligation_id = o.id) AS utalas,
                (SELECT GROUP_CONCAT(CONCAT(ol.qty, '× ', pr.name, IF(v.name IS NULL, '', CONCAT(' ', v.name)))
                        ORDER BY pr.name, v.sort_order SEPARATOR ', ')
                    FROM order_lines ol
                    JOIN products pr ON pr.id = ol.product_id
                    LEFT JOIN product_variants v ON v.id = ol.variant_id
                    WHERE ol.obligation_id = o.id) AS rendeles,
                (SELECT GROUP_CONCAT(DISTINCT ol.item_status) FROM order_lines ol WHERE ol.obligation_id = o.id) AS targyAllapot
            FROM obligations o
            JOIN requests r ON r.id = o.request_id
            JOIN school_years sy ON sy.id = r.school_year_id
            JOIN students s ON s.id = o.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            WHERE o.request_id = ? AND sy.institution_id = ?
            ORDER BY c.grade, c.name, s.name`, [req.params.id, req.user.institutionId]);
            
        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/:id/items', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }

        const [tetelek] = await pool.query(`SELECT ri.product_id AS termekId, p.name AS nev, ri.price AS ar, ri.max_qty AS maxDb
            FROM request_items ri JOIN products p ON p.id = ri.product_id
            WHERE ri.request_id = ? ORDER BY p.name`, [k.id]);

        const [valtozatok] = await pool.query(`SELECT v.id, v.product_id, v.name AS nev, v.price_diff AS arKulonbseg
            FROM product_variants v JOIN request_items ri ON ri.product_id = v.product_id
            WHERE ri.request_id = ? AND v.active = TRUE ORDER BY v.sort_order`, [k.id]);

        for (const t of tetelek) {
            t.valtozatok = valtozatok.filter(v => v.product_id === t.termekId);
        }

        res.json(tetelek);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/:id/orders/:obligationId', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }

        const [sorok] = await pool.query(`SELECT ol.product_id AS termekId, IFNULL(ol.variant_id, 0) AS valtozatId, ol.qty AS db
            FROM order_lines ol JOIN obligations o ON o.id = ol.obligation_id
            WHERE o.id = ? AND o.request_id = ?`, [req.params.obligationId, k.id]);

        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id/orders/:obligationId', bejelentkezve, csakAdmin, async (req, res) => {
    const { sorok } = req.body;
    if (!Array.isArray(sorok)) {
        return res.status(400).json({ error: 'Érvénytelen kérés.' });
    }
    for (const s of sorok) {
        if (!Number.isInteger(s.termekId) || !Number.isInteger(s.valtozatId) || !Number.isInteger(s.db) || s.db < 0 || s.db > 20) {
            return res.status(400).json({ error: 'A darabszám 0 és 20 közötti egész szám legyen.' });
        }
    }

    const kapcsolat = await pool.getConnection();
    try {
        const k = await kerelemKeresese(kapcsolat, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.type === 'payment') {
            return res.status(400).json({ error: 'Fizetési kérelemhez nem tartozik rendelés.' });
        }
        if (k.state !== 'open') {
            return res.status(400).json({ error: 'Rendelést csak nyitott kérelemhez lehet rögzíteni.' });
        }

        const [kotelezettsegek] = await kapcsolat.query('SELECT id, due_amount, discount, paid_amount, with_teacher, status FROM obligations WHERE id = ? AND request_id = ?', [req.params.obligationId, k.id]);
        if (kotelezettsegek.length === 0) {
            return res.status(404).json({ error: 'A diák nem tartozik ehhez a kérelemhez.' });
        }
        const o = kotelezettsegek[0];
        if (o.status === 'waived' || o.status === 'cancelled') {
            return res.status(400).json({ error: 'Ennél a diáknál nem lehet rendelést rögzíteni.' });
        }

        const [haladt] = await kapcsolat.query(`SELECT COUNT(*) AS db FROM order_lines WHERE obligation_id = ? AND item_status <> 'ordered'`, [o.id]);
        if (haladt[0].db > 0) {
            return res.status(400).json({ error: 'A diák tárgyai már beérkeztek, a rendelése nem módosítható.' });
        }

        const [tetelek] = await kapcsolat.query('SELECT product_id, price, max_qty FROM request_items WHERE request_id = ?', [k.id]);
        const [valtozatok] = await kapcsolat.query(`SELECT v.id, v.product_id, v.price_diff FROM product_variants v
            JOIN request_items ri ON ri.product_id = v.product_id
            WHERE ri.request_id = ? AND v.active = TRUE`, [k.id]);

        const ujSorok = [];
        let osszeg = 0;

        for (const s of sorok) {
            if (s.db > 0 && !tetelek.some(t => t.product_id === s.termekId)) {
                return res.status(400).json({ error: 'A rendelésben olyan tárgy van, ami nem szerepel a kérelemben.' });
            }
        }

        for (const t of tetelek) {
            const sajatValtozatok = valtozatok.filter(v => v.product_id === t.product_id);
            let darab = 0;

            for (const s of sorok) {
                if (s.termekId !== t.product_id || s.db === 0) {
                    continue;
                }

                let ar = t.price;
                let valtozatId = null;
                if (sajatValtozatok.length > 0) {
                    const v = sajatValtozatok.find(x => x.id === s.valtozatId);
                    if (!v) {
                        return res.status(400).json({ error: 'Válassz változatot (pl. méretet) minden rendelt tárgyhoz.' });
                    }
                    ar = Math.max(1, t.price + v.price_diff);
                    valtozatId = v.id;
                }

                darab += s.db;
                osszeg += ar * s.db;
                ujSorok.push([o.id, t.product_id, valtozatId, s.db, ar]);
            }

            if (darab > t.max_qty) {
                return res.status(400).json({ error: 'Egy tárgyból diákonként legfeljebb ' + t.max_qty + ' darab rendelhető.' });
            }
        }

        if (osszeg - o.discount < o.paid_amount) {
            return res.status(400).json({ error: 'A diák már ' + o.paid_amount + ' Ft-ot fizetett (kedvezmény: ' + o.discount + ' Ft), a rendelése ennél nem lehet kevesebb.' });
        }

        await kapcsolat.beginTransaction();
        await kapcsolat.query('DELETE FROM order_lines WHERE obligation_id = ?', [o.id]);
        if (ujSorok.length > 0) {
            await kapcsolat.query('INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price) VALUES ?', [ujSorok]);
        }
        const statusz = ujStatusz({ due_amount: osszeg, paid_amount: o.paid_amount, with_teacher: o.with_teacher }, o.discount);
        await kapcsolat.query('UPDATE obligations SET due_amount = ?, status = ? WHERE id = ?', [osszeg, statusz, o.id]);
        await kapcsolat.commit();

        res.json({ message: osszeg > 0 ? 'A rendelés elmentve (' + osszeg + ' Ft).' : 'A rendelés törölve.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.get('/:id/order-summary', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }

        const [sorok] = await pool.query(`SELECT IFNULL(c.name, '–') AS osztaly, ol.product_id AS termekId,
                IFNULL(ol.variant_id, 0) AS valtozatId, SUM(ol.qty) AS db
            FROM order_lines ol
            JOIN obligations o ON o.id = ol.obligation_id
            JOIN students s ON s.id = o.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            WHERE o.request_id = ? AND o.status <> 'cancelled'
            GROUP BY c.id, c.name, c.grade, ol.product_id, ol.variant_id
            ORDER BY c.grade, c.name`, [k.id]);

        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/:id/item-progress', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }

        const [sorok] = await pool.query(`SELECT IFNULL(c.id, 0) AS osztalyId, IFNULL(c.name, '–') AS osztaly,
                SUM(ol.qty) AS rendelve,
                SUM(IF(ol.item_status <> 'ordered', ol.qty, 0)) AS beerkezett,
                SUM(IF(ol.item_status = 'received', ol.qty, 0)) AS atadhato,
                SUM(IF(ol.item_status IN ('sent', 'with_teacher', 'handed_out', 'signed', 'returned', 'lost'), ol.qty, 0)) AS atadva,
                SUM(IF(ol.item_status IN ('with_teacher', 'handed_out', 'signed', 'returned', 'lost'), ol.qty, 0)) AS atveve,
                SUM(IF(ol.item_status IN ('handed_out', 'signed', 'returned', 'lost'), ol.qty, 0)) AS kiosztva,
                SUM(IF(ol.item_status IN ('signed', 'returned', 'lost'), ol.qty, 0)) AS alairva
            FROM order_lines ol
            JOIN obligations o ON o.id = ol.obligation_id
            JOIN students s ON s.id = o.student_id
            LEFT JOIN classes c ON c.id = s.class_id
            WHERE o.request_id = ? AND o.status <> 'cancelled'
            GROUP BY c.id, c.name, c.grade
            ORDER BY c.grade, c.name`, [k.id]);

        res.json(sorok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/items-received', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.type === 'payment' || (k.state !== 'open' && k.state !== 'closed')) {
            return res.status(400).json({ error: 'Beérkezést csak nyitott vagy lezárt rendelési és kauciós kérelemnél lehet rögzíteni.' });
        }

        const [eredmeny] = await pool.query(`UPDATE order_lines ol JOIN obligations o ON o.id = ol.obligation_id
            SET ol.item_status = 'received'
            WHERE o.request_id = ? AND o.status <> 'cancelled' AND ol.item_status = 'ordered'`, [k.id]);

        if (eredmeny.affectedRows === 0) {
            return res.status(400).json({ error: 'Nincs beérkezésre váró tárgy.' });
        }
        res.json({ message: eredmeny.affectedRows + ' rendelési sor beérkezettként rögzítve. Most már átadhatod az osztályfőnököknek.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/classes/:classId/handover', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }

        const [eredmeny] = await pool.query(`UPDATE order_lines ol
            JOIN obligations o ON o.id = ol.obligation_id
            JOIN students s ON s.id = o.student_id
            SET ol.item_status = 'sent'
            WHERE o.request_id = ? AND s.class_id = ? AND o.status <> 'cancelled' AND ol.item_status = 'received'`, [k.id, req.params.classId]);

        if (eredmeny.affectedRows === 0) {
            return res.status(400).json({ error: 'Ennek az osztálynak nincs átadható tárgya.' });
        }

        res.json({ message: 'Az osztály tárgyai átadva (' + eredmeny.affectedRows + ' rendelési sor). Az osztályfőnök a webes felületén erősíti meg az átvételt.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/', bejelentkezve, csakAdmin, async (req, res) => {
    const { tipus, cim, osszeg, hatarido, osztalyIdk, ofoBeszedhet, leiras, tetelek } = req.body;

    const hiba = adatokEllenorzese(req.body, tipus);
    if (hiba) {
        return res.status(400).json({ error: hiba });
    }

    const kapcsolat = await pool.getConnection();
    try {
        const [tanevek] = await kapcsolat.query('SELECT id FROM school_years WHERE institution_id = ? AND is_active = TRUE', [req.user.institutionId]);
        if (tanevek.length === 0) {
            return res.status(400).json({ error: 'Nincs aktív tanév.' });
        }
        const tanevId = tanevek[0].id;

        const [osztalyok] = await kapcsolat.query('SELECT id FROM classes WHERE school_year_id = ? AND id IN (?)', [tanevId, osztalyIdk]);
        if (osztalyok.length !== osztalyIdk.length) {
            return res.status(400).json({ error: 'A kiválasztott osztályok közül valamelyik nem található.' });
        }
        if (tipus !== 'payment') {
            const tetelHiba = await tetelekEllenorzese(kapcsolat, tetelek, tipus, req.user.institutionId);
            if (tetelHiba) {
                return res.status(400).json({ error: tetelHiba });
            }
        }

        await kapcsolat.beginTransaction();

        const [uj] = await kapcsolat.query(`INSERT INTO requests (school_year_id, type, title, description, amount, due_date, teacher_can_collect, created_by) VALUES (?, ?, ?, ?, ?, ?, ?, ?)`,
            [tanevId, tipus, cim.trim(), leiras && leiras.trim() ? leiras.trim() : null, tipus === 'payment' ? osszeg : null, hatarido, ofoBeszedhet === true, req.user.userId]);

        const sorok = osztalyIdk.map(id => [uj.insertId, id]);
        await kapcsolat.query('INSERT INTO request_classes (request_id, class_id) VALUES ?', [sorok]);
        await tetelekMentese(kapcsolat, uj.insertId, tetelek, tipus);

        await kapcsolat.commit();
        res.status(201).json({ id: uj.insertId, message: 'A kérelem piszkozatként elmentve.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.post('/:id/open', bejelentkezve, csakAdmin, async (req, res) => {
    const kapcsolat = await pool.getConnection();
    try {
        const k = await kerelemKeresese(kapcsolat, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'draft') {
            return res.status(400).json({ error: 'Csak piszkozatot lehet megnyitni.' });
        }
        if (k.type === 'payment' && !k.amount) {
            return res.status(400).json({ error: 'A kérelemhez nincs összeg megadva.' });
        }
        if (k.type !== 'payment') {
            const [tetelek] = await kapcsolat.query('SELECT COUNT(*) AS db FROM request_items WHERE request_id = ?', [k.id]);
            if (tetelek[0].db === 0) {
                return res.status(400).json({ error: 'A kérelemhez nincs tárgy kiválasztva.' });
            }
        }

        await kapcsolat.beginTransaction();

        const [uj] = await kapcsolat.query(`INSERT INTO obligations (request_id, student_id, due_amount, due_date)
            SELECT r.id, s.id, IF(r.type = 'payment', r.amount, 0), r.due_date
            FROM requests r
            JOIN request_classes rc ON rc.request_id = r.id
            JOIN students s ON s.class_id = rc.class_id
            WHERE r.id = ? AND s.status = 'active'`, [k.id]);

        if (uj.affectedRows === 0) {
            await kapcsolat.rollback();
            return res.status(400).json({ error: 'A kiválasztott osztályokban nincs aktív diák.' });
        }

        await kapcsolat.query(`UPDATE requests SET state = 'open', published_at = NOW() WHERE id = ?`, [k.id]);

        await kapcsolat.commit();
        const vege = k.type === 'payment' ? ' diáknál létrejött a kötelezettség.' : ' diák rendelhet a kérelemből.';
        res.json({ message: 'A kérelem megnyitva. ' + uj.affectedRows + vege });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.post('/:id/close', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'open') {
            return res.status(400).json({ error: 'Csak nyitott kérelmet lehet lezárni.' });
        }

        await pool.query(`UPDATE requests SET state = 'closed', closed_at = NOW() WHERE id = ?`, [k.id]);
        res.json({ message: 'A kérelem lezárva.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/reopen', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'closed') {
            return res.status(400).json({ error: 'Csak lezárt kérelmet lehet újranyitni.' });
        }

        await pool.query(`UPDATE requests SET state = 'open', closed_at = NULL WHERE id = ?`, [k.id]);
        res.json({ message: 'A kérelem újra nyitott.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/cancel', bejelentkezve, csakAdmin, async (req, res) => {
    const kapcsolat = await pool.getConnection();
    try {
        const k = await kerelemKeresese(kapcsolat, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'draft' && k.state !== 'open') {
            return res.status(400).json({ error: 'Ez a kérelem már le van zárva vagy vissza van vonva.' });
        }

        await kapcsolat.beginTransaction();
        await kapcsolat.query(`UPDATE obligations SET status = 'cancelled' WHERE request_id = ?`, [k.id]);
        await kapcsolat.query(`UPDATE requests SET state = 'cancelled', closed_at = NOW() WHERE id = ?`, [k.id]);
        const [fizettek] = await kapcsolat.query(`SELECT COUNT(*) AS db FROM obligations WHERE request_id = ? AND paid_amount > 0`, [k.id]);
        await kapcsolat.commit();

        const db = fizettek[0].db;
        res.json({ message: db > 0 ? 'A kérelem visszavonva. ' + db + ' diák már fizetett vagy az ofőnek adta a pénzt, nekik vissza kell adni. A visszaadást az osztályfőnök is rögzítheti, vagy te a Diákok fülön.' : 'A kérelem visszavonva.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.delete('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const k = await kerelemKeresese(pool, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'draft') {
            return res.status(400).json({ error: 'Csak piszkozatot lehet törölni. A megnyitott kérelmet vissza lehet vonni.' });
        }

        const [kotelezettsegek] = await pool.query('SELECT COUNT(*) AS db FROM obligations WHERE request_id = ?', [k.id]);
        if (kotelezettsegek[0].db > 0) {
            return res.status(400).json({ error: 'Ehhez a kérelemhez már tartoznak diákok, nem törölhető.' });
        }

        await pool.query('DELETE FROM requests WHERE id = ?', [k.id]);
        res.json({ message: 'A piszkozat törölve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    const { cim, osszeg, hatarido, osztalyIdk, ofoBeszedhet, leiras, tetelek } = req.body;
    const leirasErtek = leiras && leiras.trim() ? leiras.trim() : null;

    const kapcsolat = await pool.getConnection();
    try {
        const k = await kerelemKeresese(kapcsolat, req.params.id, req.user.institutionId);
        if (k === null) {
            return res.status(404).json({ error: 'A kérelem nem található.' });
        }
        if (k.state !== 'draft' && k.state !== 'open') {
            return res.status(400).json({ error: 'Lezárt vagy visszavont kérelem nem módosítható.' });
        }

        const hiba = adatokEllenorzese(req.body, k.type);
        if (hiba) {
            return res.status(400).json({ error: hiba });
        }

        if (k.state === 'draft') {
            const [osztalyok] = await kapcsolat.query('SELECT id FROM classes WHERE school_year_id = ? AND id IN (?)', [k.school_year_id, osztalyIdk]);
            if (osztalyok.length !== osztalyIdk.length) {
                return res.status(400).json({ error: 'A kiválasztott osztályok közül valamelyik nem található.' });
            }
            if (k.type !== 'payment') {
                const tetelHiba = await tetelekEllenorzese(kapcsolat, tetelek, k.type, req.user.institutionId);
                if (tetelHiba) {
                    return res.status(400).json({ error: tetelHiba });
                }
            }
        }

        await kapcsolat.beginTransaction();

        if (k.state === 'draft') {
            await kapcsolat.query('UPDATE requests SET title = ?, description = ?, amount = ?, due_date = ?, teacher_can_collect = ? WHERE id = ?',
                [cim.trim(), leirasErtek, k.type === 'payment' ? osszeg : null, hatarido, ofoBeszedhet === true, k.id]);
            await kapcsolat.query('DELETE FROM request_classes WHERE request_id = ?', [k.id]);
            await kapcsolat.query('INSERT INTO request_classes (request_id, class_id) VALUES ?', [osztalyIdk.map(id => [k.id, id])]);
            await tetelekMentese(kapcsolat, k.id, tetelek, k.type);
        } else {
            await kapcsolat.query('UPDATE requests SET title = ?, description = ?, due_date = ?, teacher_can_collect = ? WHERE id = ?',
                [cim.trim(), leirasErtek, hatarido, ofoBeszedhet === true, k.id]);
            await kapcsolat.query(`UPDATE obligations SET due_date = ? WHERE request_id = ? AND status IN ('open', 'with_teacher', 'partial')`, [hatarido, k.id]);
        }

        await kapcsolat.commit();
        res.json({ message: 'A kérelem módosítva.' });
    } catch (err) {
        await kapcsolat.rollback();
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

export default router;
