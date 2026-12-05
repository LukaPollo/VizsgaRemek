import express from 'express';
import escapeHtml from 'escape-html';
import pool from '../src/db.js';
import { hash, linkToken } from '../components/kodok.js';
import { emailKuldes, levelSablon } from '../components/mailer.js';

const router = express.Router();

router.post('/', async (req, res) => {
    const { omCode, name, shortName, address, officialEmail, contactName, contactPosition, contactEmail, contactPhone, termsAccepted } = req.body;


    if (!omCode || !name || !shortName || !address || !officialEmail || !contactName || !contactPosition || !contactEmail) {
        return res.status(400).json({ error: 'Minden kötelező mezőt ki kell tölteni.' });
    }

    if (omCode.length !== 6 || isNaN(omCode)) {
        return res.status(400).json({ error: 'Az OM-azonosító 6 számjegyből áll.' });
    }
    if (!officialEmail.includes('@') || !contactEmail.includes('@')) {
        return res.status(400).json({ error: 'Érvénytelen e-mail cím.' });
    }
    if (termsAccepted !== true) {
        return res.status(400).json({ error: 'A felhasználási feltételeket el kell fogadni.' });
    }

    try {
        const [iskolak] = await pool.query('SELECT id FROM institutions WHERE code = ?', [omCode]);
        if (iskolak.length > 0) {
            return res.status(409).json({ error: 'Ezzel az OM-azonosítóval már van regisztrált iskola.' });
        }

        const [jelentkezesek] = await pool.query("SELECT id FROM institution_registrations WHERE om_code = ? AND status = 'pending_review'", [omCode]);
        if (jelentkezesek.length > 0) {
            return res.status(409).json({ error: 'Ezzel az OM-azonosítóval már van elbírálásra váró jelentkezés.' });
        }

        const token = linkToken();
        const link = process.env.PUBLIC_URL + '/api/v1/registrations/review?token=' + token;

        const tartalom =
            '<p>Új iskolaregisztráció érkezett.</p>' +
            '<table style="font-size:14px;">' +
            '<tr><td style="color:#6b7280; padding-right:16px;">OM-azonosító</td><td><b>' + escapeHtml(omCode) + '</b></td></tr>' +
            '<tr><td style="color:#6b7280;">Iskola</td><td><b>' + escapeHtml(name) + '</b> (' + escapeHtml(shortName) + ')</td></tr>' +
            '<tr><td style="color:#6b7280;">Cím</td><td>' + escapeHtml(address) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">Hivatalos e-mail</td><td>' + escapeHtml(officialEmail) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">Kapcsolattartó</td><td>' + escapeHtml(contactName) + ', ' + escapeHtml(contactPosition) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">E-mail</td><td>' + escapeHtml(contactEmail) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">Telefon</td><td>' + escapeHtml(contactPhone || '-') + '</td></tr>' +
            '</table>' +
            '<p style="text-align:center; margin-top:28px;">' +
            '<a href="' + link + '" style="background:#3d6fe0; color:#ffffff; padding:12px 24px; border-radius:8px; text-decoration:none; font-weight:bold;">Elfogadás vagy elutasítás</a>' +
            '</p>';

        await emailKuldes(process.env.OPERATOR_EMAIL, 'Új iskolaregisztráció: ' + shortName, levelSablon('Új iskolaregisztráció', tartalom));

        await pool.query(`INSERT INTO institution_registrations (om_code, name, short_name, address, official_email, contact_name, contact_position, contact_email, contact_phone, review_token_hash) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`,
            [omCode, name, shortName, address, officialEmail, contactName, contactPosition, contactEmail, contactPhone || null, hash(token)]
        );

        res.status(201).json({message: 'A jelentkezést megkaptuk. Elbírálás után az iskola hivatalos e-mail címére küldjük az aktiváló kódot.'});

    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;