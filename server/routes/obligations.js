import express from 'express';
import pool from '../src/db.js';
import { bejelentkezve } from '../middleware/authmiddleware.js';
import { csakAdmin } from '../middleware/adminmiddleware.js';

const router = express.Router();

async function kotelezettsegKeresese(id, intezmenyId) {
    const [sorok] = await pool.query(`SELECT o.id, o.due_amount, o.paid_amount, o.with_teacher, o.status, o.refunded_at, r.state
        FROM obligations o
        JOIN requests r ON r.id = o.request_id
        JOIN school_years sy ON sy.id = r.school_year_id
        WHERE o.id = ? AND sy.institution_id = ?`, [id, intezmenyId]);
    return sorok.length > 0 ? sorok[0] : null;
}

function ujStatusz(o, kedvezmeny) {
    if (o.paid_amount >= o.due_amount - kedvezmeny) {
        return 'paid';
    }
    if (o.paid_amount > 0) {
        return 'partial';
    }
    if (o.with_teacher > 0) {
        return 'with_teacher';
    }
    return 'open';
}

router.put('/:id/discount', bejelentkezve, csakAdmin, async (req, res) => {
    const { elengedes, kedvezmeny, indoklas } = req.body;
    const indoklasErtek = indoklas ? indoklas.trim() : '';

    try {
        const o = await kotelezettsegKeresese(req.params.id, req.user.institutionId);
        if (o === null) {
            return res.status(404).json({ error: 'A kötelezettség nem található.' });
        }
        if (o.state !== 'open' && o.state !== 'closed') {
            return res.status(400).json({ error: 'Csak nyitott vagy lezárt kérelemnél adható kedvezmény.' });
        }
        if (o.status === 'cancelled') {
            return res.status(400).json({ error: 'Ez a kötelezettség vissza van vonva.' });
        }

        const penz = o.paid_amount + o.with_teacher;

        if (elengedes === true) {
            if (penz > 0) {
                return res.status(400).json({ error: 'Aki már fizetett, annak nem lehet elengedni. Adj kedvezményt a hátralévő részre.' });
            }
            if (indoklasErtek.length < 3) {
                return res.status(400).json({ error: 'Add meg az indoklást.' });
            }
            await pool.query(`UPDATE obligations SET discount = 0, discount_reason = ?, status = 'waived' WHERE id = ?`, [indoklasErtek, o.id]);
            return res.json({ message: 'A tartozás elengedve.' });
        }

        if (!Number.isInteger(kedvezmeny) || kedvezmeny < 0 || kedvezmeny > o.due_amount - penz) {
            return res.status(400).json({ error: 'A kedvezmény 0 és ' + (o.due_amount - penz) + ' Ft között lehet.' });
        }
        if (penz === 0 && kedvezmeny === o.due_amount) {
            return res.status(400).json({ error: 'A teljes összeghez válaszd az elengedést.' });
        }
        if (kedvezmeny > 0 && indoklasErtek.length < 3) {
            return res.status(400).json({ error: 'Add meg az indoklást.' });
        }

        await pool.query('UPDATE obligations SET discount = ?, discount_reason = ?, status = ? WHERE id = ?',
            [kedvezmeny, kedvezmeny > 0 ? indoklasErtek : null, ujStatusz(o, kedvezmeny), o.id]);
        res.json({ message: kedvezmeny > 0 ? 'A kedvezmény elmentve.' : 'A kedvezmény törölve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/:id/refund', bejelentkezve, csakAdmin, async (req, res) => {
    try {
        const o = await kotelezettsegKeresese(req.params.id, req.user.institutionId);
        if (o === null) {
            return res.status(404).json({ error: 'A kötelezettség nem található.' });
        }
        if (o.state !== 'cancelled') {
            return res.status(400).json({ error: 'Csak visszavont kérelemnél lehet visszafizetést rögzíteni.' });
        }
        if (o.paid_amount + o.with_teacher === 0) {
            return res.status(400).json({ error: 'Ennél a diáknál nincs visszajáró pénz.' });
        }
        if (o.refunded_at !== null) {
            return res.status(400).json({ error: 'A visszafizetés már rögzítve van.' });
        }

        await pool.query('UPDATE obligations SET refunded_at = NOW() WHERE id = ?', [o.id]);
        res.json({ message: 'A visszafizetés rögzítve.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;