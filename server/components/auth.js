import express from 'express';
import bcrypt from 'bcryptjs';
import jwt from 'jsonwebtoken';
import rateLimit from 'express-rate-limit';
import pool from '../src/db.js';

const router = express.Router();

const loginKorlat = rateLimit({
    windowMs: 15 * 60 * 1000,
    limit: 30,
    message: { error: 'Túl sok belépési kísérlet. Próbáld újra 15 perc múlva.' }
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

export default router;