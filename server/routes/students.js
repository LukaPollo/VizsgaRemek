import express from 'express';
import pool from '../src/db.js';
import bcrypt from 'bcryptjs';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';
import { diakKod, qrToken, ideiglenesJelszo, hash } from '../components/kodok.js';

const router = express.Router();

function adatokEllenorzese(nev, omAzonosito) {
    if (!nev || nev.trim().length < 3) {
        return 'Add meg a diák teljes nevét.';
    }
    if (omAzonosito && !/^7\d{10}$/.test(omAzonosito)) {
        return 'Az OM-azonosító 11 számjegyből áll, és 7-essel kezdődik.';
    }
    return null;
}

async function osztalyLetezik(osztalyId, intezmenyId) {
    const [sorok] = await pool.query(`SELECT c.id FROM classes c JOIN school_years sy ON sy.id = c.school_year_id WHERE c.id = ? AND sy.institution_id = ? AND sy.is_active = TRUE`, [osztalyId, intezmenyId]);
    return sorok.length > 0;
}

async function omFoglalt(omAzonosito, intezmenyId, diakId) {
    const [sorok] = await pool.query(`SELECT id FROM students WHERE institution_id = ? AND om_id = ? AND id <> ?`, [intezmenyId, omAzonosito, diakId]);
    return sorok.length > 0;
}

async function diakKeresese(diakId, intezmenyId) {
    const [sorok] = await pool.query('SELECT s.id, s.user_id, s.status, u.active AS fiok_aktiv FROM students s LEFT JOIN users u ON u.id = s.user_id WHERE s.id = ? AND s.institution_id = ?', [diakId, intezmenyId]);
    return sorok.length > 0 ? sorok[0] : null;
}

async function szabadKod() {
    let kod = diakKod();
    let [foglalt] = await pool.query('SELECT id FROM students WHERE public_code = ?', [kod]);
    while (foglalt.length > 0) {
        kod = diakKod();
        [foglalt] = await pool.query('SELECT id FROM students WHERE public_code = ?', [kod]);
    }
    return kod;
}

function osztalyNevEgyseges(nev) {
    let n = (nev || '').replace(/\s/g, '').toUpperCase();
    if (/^(\d{1,2}\/)?\d{1,2}[A-Z]{1,3}$/.test(n)) {
        n = n.replace(/(\d)([A-Z])/, '$1.$2');
    }
    return n;
}

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [diakok] = await pool.query(`SELECT s.id, s.name AS nev, IFNULL(s.class_id, 0) AS osztalyId, IFNULL(c.name, '–') AS osztaly, s.public_code AS kod, s.om_id AS omAzonosito, u.email, s.status AS statusz, IF(s.user_id IS NULL, 'nincs', IF(u.active, 'aktiv', 'letiltva')) AS fiok, IFNULL((SELECT SUM(GREATEST(CAST(o.due_amount AS SIGNED) - o.discount - o.paid_amount - o.with_teacher, 0)) FROM obligations o JOIN requests r ON r.id = o.request_id WHERE o.student_id = s.id AND o.status IN ('open', 'with_teacher', 'partial') AND r.state IN ('open', 'closed')), 0) AS hatralek FROM students s LEFT JOIN classes c ON c.id = s.class_id LEFT JOIN users u ON u.id = s.user_id WHERE s.institution_id = ? ORDER BY s.name`, [req.user.institutionId]);
        
        res.json(diakok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/', bejelentkezve, csakAdmin, async (req, res) => {
    const { nev, omAzonosito, osztalyId } = req.body;

    const hiba = adatokEllenorzese(nev, omAzonosito);
    if (hiba) {
        return res.status(400).json({ error: hiba });
    }

    try {
        if (!(await osztalyLetezik(osztalyId, req.user.institutionId))) {
            return res.status(400).json({ error: 'A kiválasztott osztály nem található.' });
        }
        if (omAzonosito && await omFoglalt(omAzonosito, req.user.institutionId, 0)) {
            return res.status(409).json({ error: 'Ezzel az OM-azonosítóval már van diák az iskolában.' });
        }

        const kod = await szabadKod();

        const [eredmeny] = await pool.query(`INSERT INTO students (institution_id, class_id, name, om_id, public_code, qr_token) VALUES (?, ?, ?, ?, ?, ?)`, [req.user.institutionId, osztalyId, nev.trim(), omAzonosito || null, kod, qrToken()]);

        res.status(201).json({ id: eredmeny.insertId, message: 'A diák felvéve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    const { nev, omAzonosito, osztalyId } = req.body;
    const diakId = req.params.id;

    const hiba = adatokEllenorzese(nev, omAzonosito);
    if (hiba) {
        return res.status(400).json({ error: hiba });
    }

    try {
        const [diakok] = await pool.query('SELECT id FROM students WHERE id = ? AND institution_id = ?', [diakId, req.user.institutionId]);
        if (diakok.length === 0) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }
        if (!(await osztalyLetezik(osztalyId, req.user.institutionId))) {
            return res.status(400).json({ error: 'A kiválasztott osztály nem található.' });
        }
        if (omAzonosito && await omFoglalt(omAzonosito, req.user.institutionId, diakId)) {
            return res.status(409).json({ error: 'Ezzel az OM-azonosítóval már van diák az iskolában.' });
        }

        await pool.query('UPDATE students SET name = ?, om_id = ?, class_id = ? WHERE id = ?', [nev.trim(), omAzonosito || null, osztalyId, diakId]);

        res.json({ message: 'A diák adatai elmentve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id/archive', bejelentkezve, csakAdmin, async (req, res) => {
    const { statusz } = req.body;
    if (!['active', 'graduated', 'left'].includes(statusz)) {
        return res.status(400).json({ error: 'Érvénytelen státusz.' });
    }

    try {
        const diak = await diakKeresese(req.params.id, req.user.institutionId);
        if (diak === null) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }

        await pool.query('UPDATE students SET status = ? WHERE id = ?', [statusz, diak.id]);
        if (diak.user_id !== null) {
            await pool.query('UPDATE users SET active = ? WHERE id = ?', [statusz === 'active', diak.user_id]);
        }

        res.json({ message: statusz === 'active' ? 'A diák visszaállítva.' : 'A diák archiválva.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id/account', bejelentkezve, csakAdmin, async (req, res) => {
    const { aktiv } = req.body;
    if (typeof aktiv !== 'boolean') {
        return res.status(400).json({ error: 'Érvénytelen kérés.' });
    }

    try {
        const diak = await diakKeresese(req.params.id, req.user.institutionId);
        if (diak === null) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }
        if (diak.user_id === null) {
            return res.status(400).json({ error: 'A diáknak nincs app fiókja.' });
        }
        if (aktiv && diak.status !== 'active') {
            return res.status(400).json({ error: 'Archivált diák fiókja nem engedélyezhető. Előbb állítsd vissza a diákot.' });
        }

        await pool.query('UPDATE users SET active = ? WHERE id = ?', [aktiv, diak.user_id]);
        res.json({ message: aktiv ? 'A fiók engedélyezve.' : 'A fiók letiltva.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/password', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const diak = await diakKeresese(req.params.id, req.user.institutionId);
        if (diak === null) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }
        if (diak.user_id === null) {
            return res.status(400).json({ error: 'A diáknak nincs app fiókja.' });
        }
        if (diak.status !== 'active') {
            return res.status(400).json({ error: 'Archivált diáknak nem adható új jelszó.' });
        }
        if (diak.fiok_aktiv === 0) {
            return res.status(400).json({ error: 'A fiók le van tiltva. Előbb engedélyezd a fiókot.' });
        }

        const jelszo = ideiglenesJelszo();
        const jelszoHash = await bcrypt.hash(jelszo, 12);
        await pool.query('UPDATE users SET password_hash = ?, must_change_password = TRUE, failed_logins = 0, locked_until = NULL WHERE id = ?', [jelszoHash, diak.user_id]);

        res.json({ message: 'Új jelszó beállítva.', jelszo: jelszo });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/import', bejelentkezve, csakAdmin, async (req, res) => {
    const { sorok, mentes } = req.body;
    if (!Array.isArray(sorok) || sorok.length === 0 || sorok.length > 2000) {
        return res.status(400).json({ error: 'A fájl üres, vagy több mint 2000 sort tartalmaz.' });
    }

    try {
        const [osztalyok] = await pool.query(`SELECT c.id, c.name FROM classes c JOIN school_years sy ON sy.id = c.school_year_id WHERE sy.institution_id = ? AND sy.is_active = TRUE`, [req.user.institutionId]);
        const fajlbanLevoOmok = [];

        for (const s of sorok) {
            const nev = (s.nev || '').trim();
            const om = (s.omAzonosito || '').trim();
            const osztalyNev = osztalyNevEgyseges(s.osztaly);
            s.osztalyId = 0;

            const hiba = adatokEllenorzese(nev, om);
            if (hiba) {
                s.eredmeny = hiba;
                continue;
            }

            const osztaly = osztalyok.find(o => osztalyNevEgyseges(o.name) === osztalyNev);
            if (!osztaly) {
                s.eredmeny = 'Nincs ilyen osztály: ' + (osztalyNev || '(üres)');
                continue;
            }

            if (om && fajlbanLevoOmok.includes(om)) {
                s.eredmeny = 'Ez az OM-azonosító többször szerepel a fájlban.';
                continue;
            }
            if (om && await omFoglalt(om, req.user.institutionId, 0)) {
                s.eredmeny = 'Ezzel az OM-azonosítóval már van diák.';
                continue;
            }

            if (om) {
                fajlbanLevoOmok.push(om);
            }
            s.osztalyId = osztaly.id;
            s.eredmeny = 'Felvehető';
        }

        if (!mentes) {
            return res.json(sorok);
        }

        let felvett = 0;
        for (const s of sorok) {
            if (s.eredmeny !== 'Felvehető') {
                continue;
            }
            const kod = await szabadKod();
            await pool.query(`INSERT INTO students (institution_id, class_id, name, om_id, public_code, qr_token) VALUES (?, ?, ?, ?, ?, ?)`, [req.user.institutionId, s.osztalyId, s.nev.trim(), (s.omAzonosito || '').trim() || null, kod, qrToken()]);
            felvett++;
        }

        res.json({ message: felvett + ' diák felvéve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.delete('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const diak = await diakKeresese(req.params.id, req.user.institutionId);
        if (diak === null) {
            return res.status(404).json({ error: 'A diák nem található.' });
        }
        if (diak.user_id !== null) {
            return res.status(400).json({ error: 'A diáknak van app fiókja, ezért nem törölhető. Archiváld helyette.' });
        }

        await pool.query('DELETE FROM invitations WHERE student_id = ? AND used_at IS NULL', [diak.id]);
        await pool.query('DELETE FROM students WHERE id = ?', [diak.id]);

        res.json({ message: 'A diák törölve.' });
    } catch (err) {
        if (err.code === 'ER_ROW_IS_REFERENCED_2') {
            return res.status(409).json({ error: 'A diákhoz már tartoznak adatok (pl. rendelés vagy befizetés), ezért nem törölhető. Archiváld helyette.' });
        }
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/invitations', bejelentkezve, csakAdmin, async (req, res) => {
    const { osztalyId } = req.body;

    try {
        if (!(await osztalyLetezik(osztalyId, req.user.institutionId))) {
            return res.status(400).json({ error: 'A kiválasztott osztály nem található.' });
        }

        const [diakok] = await pool.query(`SELECT id, name, public_code FROM students WHERE institution_id = ? AND class_id = ? AND status = 'active' AND user_id IS NULL ORDER BY name`, [req.user.institutionId, osztalyId]);
        if (diakok.length === 0) {
            return res.status(400).json({ error: 'Ebben az osztályban mindenkinek van már app fiókja.' });
        }

        const [datum] = await pool.query(`SELECT DATE_FORMAT(NOW() + INTERVAL 14 DAY, '%Y. %m. %d.') AS ervenyes`);
        const ervenyes = datum[0].ervenyes;
        const eredmeny = [];

        for (const d of diakok) {
            await pool.query('UPDATE invitations SET expires_at = NOW() WHERE student_id = ? AND used_at IS NULL AND expires_at > NOW()', [d.id]);

            const kod = diakKod();
            await pool.query(`INSERT INTO invitations (institution_id, email, role, student_id, code_hash, invited_by, expires_at) VALUES (?, NULL, 'student', ?, ?, ?, NOW() + INTERVAL 14 DAY)`, [req.user.institutionId, d.id, hash(kod), req.user.userId]);

            eredmeny.push({
                nev: d.name,
                kod: d.public_code,
                meghivo: kod.substring(0, 4) + '-' + kod.substring(4),
                ervenyes: ervenyes
            });
        }

        res.json(eredmeny);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;