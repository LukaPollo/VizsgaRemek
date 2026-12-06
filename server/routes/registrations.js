import express from 'express';
import escapeHtml from 'escape-html';
import pool from '../src/db.js';
import { hash, linkToken, registerCode } from '../components/kodok.js';
import { emailKuldes, levelSablon } from '../components/mailer.js';

const router = express.Router();

const EMAIL_MINTA = /^\S+@\S+\.\S+$/;

router.post('/', async (req, res) => {
    const { omCode, name, shortName, address, officialEmail, contactName, contactPosition, contactEmail, contactPhone, termsAccepted } = req.body;


    if (!omCode || !name || !shortName || !address || !officialEmail || !contactName || !contactPosition || !contactEmail) {
        return res.status(400).json({ error: 'Minden kötelező mezőt ki kell tölteni.' });
    }

    if (omCode.length !== 6 || isNaN(omCode)) {
        return res.status(400).json({ error: 'Az OM-azonosító 6 számjegyből áll.' });
    }
    if (!EMAIL_MINTA.test(officialEmail) || !EMAIL_MINTA.test(contactEmail)) {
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

function oldal(cim, tartalom) {
    return `<!DOCTYPE html>
            <html lang="hu">
            <head><meta charset="utf-8"><title>${cim}</title></head>
            <body style="margin:0;">${levelSablon(cim, tartalom)}</body>
            </html>`;
}

router.get('/review', async (req, res) => {
    const token = req.query.token;

    if (!token) {
        return res.status(400).send(oldal('Hiba', '<p>Hiányzik a token.</p>'));
    }

    try {
        const [sorok] = await pool.query('SELECT * FROM institution_registrations WHERE review_token_hash = ?', [hash(token)]);
        if (sorok.length === 0) {
            return res.status(404).send(oldal('Hiba', '<p>Érvénytelen link.</p>'));
        }

        const r = sorok[0];
        if (r.status !== 'pending_review') {
            return res.send(oldal('Már elbírálva', '<p>Erről a jelentkezésről már döntöttetek. Állapota: <b>' + r.status + '</b></p>'));
        }

        const tartalom =
            '<table style="font-size:14px;">' +
            '<tr><td style="color:#6b7280; padding-right:16px;">OM-azonosító</td><td><b>' + escapeHtml(r.om_code) + '</b></td></tr>' +
            '<tr><td style="color:#6b7280;">Iskola</td><td><b>' + escapeHtml(r.name) + '</b> (' + escapeHtml(r.short_name) + ')</td></tr>' +
            '<tr><td style="color:#6b7280;">Cím</td><td>' + escapeHtml(r.address) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">Hivatalos e-mail</td><td>' + escapeHtml(r.official_email) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">Kapcsolattartó</td><td>' + escapeHtml(r.contact_name) + ', ' + escapeHtml(r.contact_position) + '</td></tr>' +
            '<tr><td style="color:#6b7280;">E-mail</td><td>' + escapeHtml(r.contact_email) + '</td></tr>' +
            '</table>' +
            '<form method="POST" action="review" style="margin-top:24px;">' +
            '<input type="hidden" name="token" value="' + escapeHtml(token) + '">' +
            '<p>Elutasítás indoka (csak elutasításnál):</p>' +
            '<textarea name="indok" rows="3" style="width:100%;"></textarea>' +
            '<p style="margin-top:16px;">' +
            '<button name="dontes" value="elfogad" style="background:#16a34a; color:#fff; border:0; padding:10px 20px; border-radius:8px; font-weight:bold; cursor:pointer;">Elfogadás</button> ' +
            '<button name="dontes" value="elutasit" style="background:#dc2626; color:#fff; border:0; padding:10px 20px; border-radius:8px; font-weight:bold; cursor:pointer;">Elutasítás</button>' +
            '</p>' +
            '</form>';

        res.send(oldal('Jelentkezés elbírálása', tartalom));
    } catch (err) {
        console.error(err);
        res.status(500).send(oldal('Hiba', '<p>Szerverhiba.</p>'));
    }
});

router.post('/review', async (req, res) => {
    const { token, dontes, indok } = req.body;

    try {
        const [sorok] = await pool.query("SELECT * FROM institution_registrations WHERE review_token_hash = ? AND status = 'pending_review'", [hash(token || '')]);
        if (sorok.length === 0) {
            return res.status(404).send(oldal('Hiba', '<p>Érvénytelen link, vagy már döntöttetek róla.</p>'));
        }

        const r = sorok[0];

        if (dontes === 'elfogad') {
            const [uj] = await pool.query(
                "INSERT INTO institutions (code, name, short_name, address, email, status) VALUES (?, ?, ?, ?, ?, 'pending')",
                [r.om_code, r.name, r.short_name, r.address, r.official_email]
            );

            const kod = registerCode();
            await pool.query("INSERT INTO verification_codes (purpose, registration_id, code_hash, expires_at) VALUES ('institution_activation', ?, ?, NOW() + INTERVAL 24 HOUR)", [r.id, hash(kod)]);

            await pool.query("UPDATE institution_registrations SET status = 'approved', institution_id = ?, reviewed_at = NOW() WHERE id = ?", [uj.insertId, r.id]);

            const tartalom =
                '<p>Az iskola regisztrációját elfogadtuk: <b>' + escapeHtml(r.name) + '</b></p>' +
                '<p>Az aktiváló kód:</p>' +
                '<p style="font-size:32px; font-weight:bold; letter-spacing:8px; text-align:center; background:#f3f5f9; padding:16px; border-radius:8px;">' + kod + '</p>' +
                '<p>A programban kattints a <b>Van meghívókódom</b> gombra, és írd be ezt a kódot. A kód <b>24 óráig</b> érvényes.</p>';
            await emailKuldes(r.official_email, 'Aktiváló kód – ' + r.short_name, levelSablon('Regisztráció elfogadva', tartalom));

            return res.send(oldal('Elfogadva', '<p>Az iskolát létrehoztuk, az aktiváló kódot elküldtük ide: <b>' + escapeHtml(r.official_email) + '</b></p>'));
        }

        if (dontes === 'elutasit') {
            await pool.query("UPDATE institution_registrations SET status = 'rejected', reject_reason = ?, reviewed_at = NOW() WHERE id = ?", [indok || null, r.id]);

            const tartalom =
                '<p>Sajnáljuk, az iskola (<b>' + escapeHtml(r.name) + '</b>) regisztrációját elutasítottuk.</p>' +
                '<p>Indok: ' + escapeHtml(indok || 'nincs megadva') + '</p>';
            await emailKuldes(r.contact_email, 'Regisztráció elutasítva – ' + r.short_name, levelSablon('Regisztráció elutasítva', tartalom));

            return res.send(oldal('Elutasítva', '<p>A jelentkezést elutasítottuk, a kapcsolattartót értesítettük.</p>'));
        }

        res.status(400).send(oldal('Hiba', '<p>Ismeretlen döntés.</p>'));
    } catch (err) {
        console.error(err);
        res.status(500).send(oldal('Hiba', '<p>Szerverhiba.</p>'));
    }
});

export default router;