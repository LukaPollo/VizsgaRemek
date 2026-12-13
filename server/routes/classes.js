import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

async function aktivTanevId(intezmenyId) {
    const [sorok] = await pool.query('SELECT id FROM school_years WHERE institution_id = ? AND is_active = TRUE', [intezmenyId]);
    return sorok.length > 0 ? sorok[0].id : null;
}

async function tanarJo(tanarId, intezmenyId) {
    if (!tanarId) {
        return true;
    }
    const [sorok] = await pool.query(`SELECT id FROM users WHERE id = ? AND institution_id = ? AND role = 'teacher'`, [tanarId, intezmenyId]);
    return sorok.length > 0;
}

async function adatokEllenorzese(adatok, intezmenyId) {
    const { nev, evfolyam, ofoId, helyettesId } = adatok;

    if (!nev || nev.trim() === '') {
        return 'Add meg az osztály nevét.';
    }
    if (!Number.isInteger(evfolyam) || evfolyam < 9 || evfolyam > 13) {
        return 'Válassz évfolyamot (9–13).';
    }

    const talalat = nev.trim().toUpperCase().match(/^(\d{1,2}\/)?(\d{1,2})\.([A-Z]{1,3})$/);
    if (!talalat) {
        return 'Az osztály neve ilyen formájú legyen: 9.A, 10.C, 11.BH vagy 1/9.E';
    }
    if (Number(talalat[2]) !== evfolyam) {
        return 'Az osztály nevében lévő évfolyam (' + talalat[2] + ') nem egyezik a kiválasztott évfolyammal (' + evfolyam + ').';
    }

    if (ofoId && helyettesId && ofoId === helyettesId) {
        return 'Az osztályfőnök és a helyettes nem lehet ugyanaz a tanár.';
    }
    if (!(await tanarJo(ofoId, intezmenyId)) || !(await tanarJo(helyettesId, intezmenyId))) {
        return 'A kiválasztott tanár nem található.';
    }
    return null;
}

async function nevFoglalt(nev, tanevId, osztalyId) {
    const [sorok] = await pool.query('SELECT id FROM classes WHERE school_year_id = ? AND name = ? AND id <> ?', [tanevId, nev, osztalyId]);
    return sorok.length > 0;
}

async function tanarokMentese(osztalyId, ofoId, helyettesId) {
    await pool.query('DELETE FROM class_teachers WHERE class_id = ?', [osztalyId]);
    if (ofoId) {
        await pool.query('INSERT INTO class_teachers (class_id, user_id, is_deputy) VALUES (?, ?, FALSE)', [osztalyId, ofoId]);
    }
    if (helyettesId) {
        await pool.query('INSERT INTO class_teachers (class_id, user_id, is_deputy) VALUES (?, ?, TRUE)', [osztalyId, helyettesId]);
    }
}

router.get('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const [osztalyok] = await pool.query(`SELECT c.id, c.name AS nev, c.grade AS evfolyam, (SELECT COUNT(*) FROM students s WHERE s.class_id = c.id AND s.status = 'active') AS letszam FROM classes c JOIN school_years sy ON sy.id = c.school_year_id WHERE sy.institution_id = ? AND sy.is_active = TRUE ORDER BY c.grade, c.name`, [req.user.institutionId]);
        
        const [tanarok] = await pool.query(`SELECT ct.class_id, ct.user_id, ct.is_deputy, u.name FROM class_teachers ct JOIN users u ON u.id = ct.user_id JOIN classes c ON c.id = ct.class_id JOIN school_years sy ON sy.id = c.school_year_id WHERE sy.institution_id = ? AND sy.is_active = TRUE`, [req.user.institutionId]);

        for (const o of osztalyok) {
            o.ofo = null;
            o.helyettes = null;
            o.ofoId = 0;
            o.helyettesId = 0;

            for (const t of tanarok) {
                if (t.class_id === o.id) {
                    if (t.is_deputy === 1) {
                        o.helyettes = t.name;
                        o.helyettesId = t.user_id;
                    } else {
                        o.ofo = t.name;
                        o.ofoId = t.user_id;
                    }
                }
            }
        }

        res.json(osztalyok);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const hiba = await adatokEllenorzese(req.body, req.user.institutionId);
        if (hiba) {
            return res.status(400).json({ error: hiba });
        }

        const tanevId = await aktivTanevId(req.user.institutionId);
        if (tanevId === null) {
            return res.status(400).json({ error: 'Nincs aktív tanév.' });
        }

        const nev = req.body.nev.trim().toUpperCase();
        if (await nevFoglalt(nev, tanevId, 0)) {
            return res.status(409).json({ error: 'Ilyen nevű osztály már van ebben a tanévben.' });
        }

        const [eredmeny] = await pool.query('INSERT INTO classes (school_year_id, name, grade) VALUES (?, ?, ?)', [tanevId, nev, req.body.evfolyam]);
        await tanarokMentese(eredmeny.insertId, req.body.ofoId, req.body.helyettesId);

        res.status(201).json({ id: eredmeny.insertId, message: 'Az osztály létrejött.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.put('/:id', bejelentkezve, csakAdmin, async (req, res) => {
    const osztalyId = req.params.id;

    try {
        const tanevId = await aktivTanevId(req.user.institutionId);
        const [osztalyok] = await pool.query('SELECT id FROM classes WHERE id = ? AND school_year_id = ?', [osztalyId, tanevId]);
        if (osztalyok.length === 0) {
            return res.status(404).json({ error: 'Az osztály nem található.' });
        }

        const hiba = await adatokEllenorzese(req.body, req.user.institutionId);
        if (hiba) {
            return res.status(400).json({ error: hiba });
        }

        const nev = req.body.nev.trim().toUpperCase();
        if (await nevFoglalt(nev, tanevId, osztalyId)) {
            return res.status(409).json({ error: 'Ilyen nevű osztály már van ebben a tanévben.' });
        }

        await pool.query('UPDATE classes SET name = ?, grade = ? WHERE id = ?', [nev, req.body.evfolyam, osztalyId]);
        await tanarokMentese(osztalyId, req.body.ofoId, req.body.helyettesId);

        res.json({ message: 'Az osztály elmentve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;