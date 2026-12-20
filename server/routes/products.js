import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

function adatokEllenorzese(adat) {
    if (!adat.nev || adat.nev.trim().length < 2) {
        return 'Add meg a tárgy nevét (legalább 2 karakter).';
    }
    if (!Number.isInteger(adat.alapar) || adat.alapar < 1 || adat.alapar > 9999999) {
        return 'Az alapár 1 és 9 999 999 Ft közötti egész szám legyen.';
    }
    if (adat.visszaadando === true && (!Number.isInteger(adat.kaucio) || adat.kaucio < 1 || adat.kaucio > 9999999)) {
        return 'Visszaadandó tárgynál add meg a kauciót (1 és 9 999 999 Ft között).';
    }
    if (!Array.isArray(adat.valtozatok)) {
        return 'Érvénytelen változatlista.';
    }

    const nevek = [];
    for (const v of adat.valtozatok) {
        const nev = (v.nev || '').trim();
        if (nev === '' || nev.length > 40) {
            return 'A változatok neve 1–40 karakter legyen.';
        }
        if (!Number.isInteger(v.arKulonbseg) || adat.alapar + v.arKulonbseg < 1) {
            return 'A(z) ' + nev + ' változat ára nem lehet 1 Ft-nál kevesebb.';
        }
        if (nevek.includes(nev.toUpperCase())) {
            return 'A(z) ' + nev + ' változat kétszer szerepel.';
        }
        nevek.push(nev.toUpperCase());
    }
    return null;
}

async function valtozatokMentese(kapcsolat, termekId, valtozatok) {
    const [regiek] = await kapcsolat.query('SELECT id, name FROM product_variants WHERE product_id = ?', [termekId]);
    const megtartott = [];

    for (let i = 0; i < valtozatok.length; i++) {
        const v = valtozatok[i];
        const nev = v.nev.trim();
        let meglevo = regiek.find(r => r.id === v.id);
        if (!meglevo) {
            meglevo = regiek.find(r => r.name.toUpperCase() === nev.toUpperCase());
        }

        if (meglevo) {
            await kapcsolat.query('UPDATE product_variants SET name = ?, price_diff = ?, sort_order = ?, active = TRUE WHERE id = ?', [nev, v.arKulonbseg, i, meglevo.id]);
            megtartott.push(meglevo.id);
        } else {
            await kapcsolat.query('INSERT INTO product_variants (product_id, name, price_diff, sort_order) VALUES (?, ?, ?, ?)', [termekId, nev, v.arKulonbseg, i]);
        }
    }

    for (const r of regiek) {
        if (!megtartott.includes(r.id)) {
            await kapcsolat.query('UPDATE product_variants SET active = FALSE WHERE id = ?', [r.id]);
        }
    }
}

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [termekek] = await pool.query(`SELECT id, name AS nev, IFNULL(category, '') AS kategoria, base_price AS alapar,
                returnable AS visszaadando, deposit AS kaucio, active AS aktiv
            FROM products WHERE institution_id = ? ORDER BY active DESC, name`, [req.user.institutionId]);

        const [valtozatok] = await pool.query(`SELECT v.id, v.product_id, v.name AS nev, v.price_diff AS arKulonbseg
            FROM product_variants v JOIN products p ON p.id = v.product_id
            WHERE p.institution_id = ? AND v.active = TRUE ORDER BY v.sort_order`, [req.user.institutionId]);

        for (const t of termekek) {
            t.valtozatok = valtozatok.filter(v => v.product_id === t.id);
        }

        res.json(termekek);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/', bejelentkezve, csakAdmin, async (req, res) => {
    const hiba = adatokEllenorzese(req.body);
    if (hiba) {
        return res.status(400).json({ error: hiba });
    }
    const { nev, kategoria, alapar, visszaadando, kaucio, valtozatok } = req.body;

    const kapcsolat = await pool.getConnection();
    try {
        await kapcsolat.beginTransaction();
        const [uj] = await kapcsolat.query(`INSERT INTO products (institution_id, name, category, base_price, returnable, deposit) VALUES (?, ?, ?, ?, ?, ?)`,
            [req.user.institutionId, nev.trim(), kategoria && kategoria.trim() ? kategoria.trim() : null, alapar, visszaadando === true, visszaadando === true ? kaucio : 0]);
        await valtozatokMentese(kapcsolat, uj.insertId, valtozatok);
        await kapcsolat.commit();

        res.status(201).json({ id: uj.insertId, message: 'A tárgy felvéve a katalógusba.' });
    } catch (err) {
        await kapcsolat.rollback();
        if (err.code === 'ER_DUP_ENTRY') {
            return res.status(409).json({ error: 'Ilyen nevű tárgy (vagy egy tárgyon belül ilyen nevű változat) már van.' });
        }
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.put('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    const hiba = adatokEllenorzese(req.body);
    if (hiba) {
        return res.status(400).json({ error: hiba });
    }
    const { nev, kategoria, alapar, visszaadando, kaucio, valtozatok } = req.body;

    const kapcsolat = await pool.getConnection();
    try {
        const [termekek] = await kapcsolat.query('SELECT id FROM products WHERE id = ? AND institution_id = ?', [req.params.id, req.user.institutionId]);
        if (termekek.length === 0) {
            return res.status(404).json({ error: 'A tárgy nem található.' });
        }

        await kapcsolat.beginTransaction();
        await kapcsolat.query('UPDATE products SET name = ?, category = ?, base_price = ?, returnable = ?, deposit = ? WHERE id = ?',
            [nev.trim(), kategoria && kategoria.trim() ? kategoria.trim() : null, alapar, visszaadando === true, visszaadando === true ? kaucio : 0, termekek[0].id]);
        await valtozatokMentese(kapcsolat, termekek[0].id, valtozatok);
        await kapcsolat.commit();

        res.json({ message: 'A tárgy elmentve. A már kiadott kérelmek árai nem változnak.' });
    } catch (err) {
        await kapcsolat.rollback();
        if (err.code === 'ER_DUP_ENTRY') {
            return res.status(409).json({ error: 'Ilyen nevű tárgy (vagy egy tárgyon belül ilyen nevű változat) már van.' });
        }
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    } finally {
        kapcsolat.release();
    }
});

router.put('/:id/active', bejelentkezve, csakAdmin, async (req, res) => {
    const { aktiv } = req.body;
    if (typeof aktiv !== 'boolean') {
        return res.status(400).json({ error: 'Érvénytelen kérés.' });
    }

    try {
        const [eredmeny] = await pool.query('UPDATE products SET active = ? WHERE id = ? AND institution_id = ?', [aktiv, req.params.id, req.user.institutionId]);
        if (eredmeny.affectedRows === 0) {
            return res.status(404).json({ error: 'A tárgy nem található.' });
        }
        res.json({ message: aktiv ? 'A tárgy újra választható.' : 'A tárgy kivezetve. Új kérelembe már nem választható, a régiekben megmarad.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;
