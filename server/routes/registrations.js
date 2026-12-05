import express from 'express';
import pool from '../src/db.js';
import { hash, linkToken } from '../components/kodok.js';
import { emailKuldes } from '../components/mailer.js';

const router = express.Router();

router.post('/', async (req, res) => {
    const { omCode, name, shortName, address, officialEmail, contactName, contactPosition, contactEmail, contactPhone, termsAccepted } = req.body;


    if (!omCode || !name || !shortName || !address || !officialEmail || !contactName || !contactPosition || !contactEmail) {
        return res.status(400).json({ Hiba: 'Minden kötelező mezőt ki kell tölteni.' });
    }

    if (omCode.length !== 6 || isNaN(omCode)) {
        return res.status(400).json({ Hiba: 'Az OM-azonosító 6 számjegyből áll.' });
    }
    if (!officialEmail.includes('@') || !contactEmail.includes('@')) {
        return res.status(400).json({ Hiba: 'Érvénytelen e-mail cím.' });
    }
    if (termsAccepted !== true) {
        return res.status(400).json({ Hiba: 'A felhasználási feltételeket el kell fogadni.' });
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

        const szoveg =
            'Új iskolaregisztráció érkezett.\n\n' +
            'OM-azonosító: ' + omCode + '\n' +
            'Iskola: ' + name + ' (' + shortName + ')\n' +
            'Cím: ' + address + '\n' +
            'Hivatalos e-mail: ' + officialEmail + '\n' +
            'Kapcsolattartó: ' + contactName + ', ' + contactPosition + '\n' +
            'E-mail: ' + contactEmail + '\n' +
            'Telefon: ' + (contactPhone || '-') + '\n\n' +
            'Elfogadás vagy elutasítás:\n' + link;

        await emailKuldes(process.env.OPERATOR_EMAIL, 'Új iskolaregisztráció: ' + shortName, szoveg);

        await pool.query(`INSERT INTO institution_registrations (om_code, name, short_name, address, official_email, contact_name, contact_position, contact_email, contact_phone, review_token_hash) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)`,
            [omCode, name, shortName, address, officialEmail, contactName, contactPosition, contactEmail, contactPhone || null, hash(token)]
        );

        res.status(201).json({Uzenet: 'A jelentkezést megkaptuk. Elbírálás után az iskola hivatalos e-mail címére küldjük az aktiváló kódot.'});
        
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

export default router;