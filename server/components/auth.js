import express from 'express';
import bcrypt from 'bcryptjs';
import jwt from 'jsonwebtoken';
import rateLimit from 'express-rate-limit';
import pool from '../src/db.js';
import escapeHtml from 'escape-html';
import { hash, registerCode } from '../components/kodok.js';
import { emailKuldes, levelSablon } from '../components/mailer.js';
import { bejelentkezve } from '../middleware/authmiddleware.js'

const router = express.Router();

const loginKorlat = rateLimit({
    windowMs: 15 * 60 * 1000,
    limit: 30,
    message: { error: 'Túl sok belépési kísérlet. Próbáld újra 15 perc múlva.' }
});

const jelszoKorlat = rateLimit({
    windowMs: 15 * 60 * 1000,
    limit: 10,
    message: { error: 'Túl sok próbálkozás. Próbáld újra 15 perc múlva.' }
});

router.post('/login', loginKorlat, async (req, res) => {
    const { institutionCode, email, password, client } = req.body;

    if (!institutionCode || !email || !password) {
        return res.status(400).json({ error: 'Minden mezőt ki kell tölteni.' });
    }

    const HIBAS = 'Hibás intézmény, e-mail cím vagy jelszó.';

    try {
        const [sorok] = await pool.query("SELECT u.*, u.locked_until > NOW() AS zarolva, i.code AS inst_code, i.short_name AS inst_short_name, i.name AS inst_name FROM users u JOIN institutions i ON i.id = u.institution_id WHERE i.code = ? AND u.email = ? AND i.status = 'active'", [institutionCode, email.trim()]);
        if (sorok.length === 0) {
            return res.status(401).json({ error: HIBAS });
        }
        const u = sorok[0];

        if (!u.active) {
            return res.status(401).json({ error: HIBAS });
        }

        if (u.zarolva) {
            return res.status(423).json({ error: 'Túl sok hibás jelszó miatt a fiók 15 percre zárolva van.' });
        }

        const joJelszo = await bcrypt.compare(password, u.password_hash);
        if (!joJelszo) {
            const hibak = u.failed_logins + 1;
            if (hibak >= 5) {
                await pool.query('UPDATE users SET failed_logins = 0, locked_until = NOW() + INTERVAL 15 MINUTE WHERE id = ?', [u.id]);
            } else {
                await pool.query('UPDATE users SET failed_logins = ? WHERE id = ?', [hibak, u.id]);
            }
            return res.status(401).json({ error: HIBAS });
        }

        if (client === 'desktop' && u.role !== 'admin') {
            return res.status(403).json({ error: 'Ebbe a programba csak az iskola admin fiókjával lehet belépni.' });
        }
        if (client === 'web' && u.role !== 'teacher') {
            return res.status(403).json({ error: 'A webes felületre csak tanári fiókkal lehet belépni.' });
        }

        await pool.query('UPDATE users SET failed_logins = 0, locked_until = NULL, last_login_at = NOW() WHERE id = ?', [u.id]);

        const [tanevek] = await pool.query('SELECT title FROM school_years WHERE institution_id = ? AND is_active = TRUE', [u.institution_id]);
        let tanev = null;
        if (tanevek.length > 0) {
            tanev = tanevek[0].title;
        }

        const token = jwt.sign({ userId: u.id, institutionId: u.institution_id, role: u.role }, process.env.JWT_SECRET, { expiresIn: '8h' });

        res.json({
            token: token,
            user: {
                id: u.id,
                name: u.name,
                email: u.email,
                role: u.role,
                mustChangePassword: u.must_change_password === 1
            },
            institution: {
                code: u.inst_code,
                shortName: u.inst_short_name,
                name: u.inst_name
            },
            schoolYear: tanev
        });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

async function felhasznaloKeresese(institutionCode, email) {
    const [sorok] = await pool.query("SELECT u.* FROM users u JOIN institutions i ON i.id = u.institution_id WHERE i.code = ? AND u.email = ? AND i.status = 'active' AND u.active = TRUE", [institutionCode, email.trim()]);
    if (sorok.length === 0) {
        return null;
    }
    return sorok[0];
}

router.post('/forgot-password', jelszoKorlat, async (req, res) => {
    const { institutionCode, email } = req.body;

    if (!institutionCode || !email) {
        return res.status(400).json({ error: 'Válassz intézményt, és add meg az e-mail címed.' });
    }

    const VALASZ = { message: 'Ha létezik ilyen fiók, a kódot elküldtük az e-mail címére. A kód 15 percig érvényes.' };

    try {
        const u = await felhasznaloKeresese(institutionCode, email);
        if (u === null) {
            return res.json(VALASZ);
        }

        await pool.query("UPDATE verification_codes SET expires_at = NOW() WHERE user_id = ? AND purpose = 'password_reset' AND used_at IS NULL", [u.id]);

        const kod = registerCode();
        await pool.query("INSERT INTO verification_codes (purpose, user_id, code_hash, expires_at) VALUES ('password_reset', ?, ?, NOW() + INTERVAL 15 MINUTE)", [u.id, hash(kod)]);

        const tartalom =
            '<p>Kedves ' + escapeHtml(u.name) + '!</p>' +
            '<p>Jelszó-visszaállítást kértek a fiókodhoz. A kód:</p>' +
            '<p style="font-size:32px; font-weight:bold; letter-spacing:8px; text-align:center; background:#f3f5f9; padding:16px; border-radius:8px;">' + kod + '</p>' +
            '<p>A kód <b>15 percig</b> érvényes. Ha nem te kérted, hagyd figyelmen kívül ezt a levelet, a jelszavad nem változik.</p>';
        await emailKuldes(u.email, 'Jelszó-visszaállítás', levelSablon('Jelszó-visszaállítás', tartalom));

        res.json(VALASZ);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.post('/reset-password', jelszoKorlat, async (req, res) => {
    const { institutionCode, email, code, password } = req.body;

    if (!institutionCode || !email || !code || !password) {
        return res.status(400).json({ error: 'Minden mezőt ki kell tölteni.' });
    }
    if (password.length < 8) {
        return res.status(400).json({ error: 'A jelszó legalább 8 karakter legyen.' });
    }

    const HIBAS = 'Hibás vagy lejárt kód.';

    try {
        const u = await felhasznaloKeresese(institutionCode, email);
        if (u === null) {
            return res.status(400).json({ error: HIBAS });
        }

        const [kodok] = await pool.query("SELECT *, expires_at < NOW() AS lejart FROM verification_codes WHERE user_id = ? AND purpose = 'password_reset' AND used_at IS NULL ORDER BY id DESC LIMIT 1", [u.id]);
        if (kodok.length === 0) {
            return res.status(400).json({ error: HIBAS });
        }

        const v = kodok[0];

        if (v.lejart) {
            return res.status(400).json({ error: 'A kód lejárt. Kérj újat.' });
        }
        if (v.attempts >= 5) {
            return res.status(400).json({ error: 'Túl sok hibás próbálkozás. Kérj új kódot.' });
        }
        if (hash(code) !== v.code_hash) {
            await pool.query('UPDATE verification_codes SET attempts = attempts + 1 WHERE id = ?', [v.id]);
            return res.status(400).json({ error: HIBAS });
        }

        const jelszoHash = await bcrypt.hash(password, 12);
        await pool.query('UPDATE users SET password_hash = ?, failed_logins = 0, locked_until = NULL, must_change_password = FALSE WHERE id = ?', [jelszoHash, u.id]);
        await pool.query('UPDATE verification_codes SET used_at = NOW() WHERE id = ?', [v.id]);

        res.json({ message: 'A jelszavad megváltozott. Most már beléphetsz az új jelszóval.' });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

// web apphoz a "Maradjak bejelentkezve" funkciohoz
router.get('/me', bejelentkezve, async (req, res) => {
    try {
        const [sorok] = await pool.query('SELECT u.name, u.email, u.role, i.name AS inst_name FROM users u JOIN institutions i ON i.id = u.institution_id WHERE u.id = ?', [req.user.userId]);
        if (sorok.length === 0) {
            return res.status(404).json({ error: 'A felhasználó nem található.' });
        }
        res.json(sorok[0]);
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;