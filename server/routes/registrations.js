import express from 'express';
import escapeHtml from 'escape-html';
import pool from '../src/db.js';
import { hash, linkToken, registerCode } from '../components/kodok.js';
import { emailKuldes, levelSablon } from '../components/mailer.js';
import rateLimit from 'express-rate-limit';
import bcrypt from 'bcryptjs';

const router = express.Router();

const EMAIL_MINTA = /^\S+@\S+\.\S+$/;

const regisztracioKorlat = rateLimit({
    windowMs: 15 * 60 * 1000,
    limit: 5,
    message: { error: 'Túl sok regisztráció. Próbáld újra 15 perc múlva.' }
});

const aktivalasKorlat = rateLimit({
    windowMs: 15 * 60 * 1000,
    limit: 10,
    message: { error: 'Túl sok próbálkozás. Próbáld újra 15 perc múlva.' }
});

router.post('/', regisztracioKorlat, async (req, res) => {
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

async function aktivaloKodKuldes(r, levelCim, bevezeto) {
    await pool.query('UPDATE verification_codes SET expires_at = NOW() WHERE registration_id = ? AND used_at IS NULL', [r.id]);

    const kod = registerCode();
    await pool.query("INSERT INTO verification_codes (purpose, registration_id, code_hash, expires_at) VALUES ('institution_activation', ?, ?, NOW() + INTERVAL 24 HOUR)", [r.id, hash(kod)]);

    const tartalom =
        '<p>' + bevezeto + '</p>' +
        '<p>Az aktiváló kód:</p>' +
        '<p style="font-size:32px; font-weight:bold; letter-spacing:8px; text-align:center; background:#f3f5f9; padding:16px; border-radius:8px;">' + kod + '</p>' +
        '<p>A programban kattints a <b>Van meghívókódom</b> gombra, és írd be az OM-azonosítót és ezt a kódot. A kód <b>24 óráig</b> érvényes, a korábbi kódok már nem használhatók.</p>';
    await emailKuldes(r.official_email, levelCim + ' – ' + r.short_name, levelSablon(levelCim, tartalom));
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
            const [uj] = await pool.query("INSERT INTO institutions (code, name, short_name, address, email, status) VALUES (?, ?, ?, ?, ?, 'pending')", [r.om_code, r.name, r.short_name, r.address, r.official_email]);

            await pool.query("UPDATE institution_registrations SET status = 'approved', institution_id = ?, reviewed_at = NOW() WHERE id = ?", [uj.insertId, r.id]);

            await aktivaloKodKuldes(r, 'Regisztráció elfogadva', 'Az iskola regisztrációját elfogadtuk: <b>' + escapeHtml(r.name) + '</b>');

            const ujKodLink = process.env.PUBLIC_URL + '/api/v1/registrations/resend-code?om=' + r.om_code;
            const tartalom =
                '<p>Kedves ' + escapeHtml(r.contact_name) + '!</p>' +
                '<p>Az iskola (<b>' + escapeHtml(r.name) + '</b>) regisztrációs kérelmét elfogadtuk.</p>' +
                '<p>Az aktiváló kódot az iskola hivatalos e-mail címére küldtük: <b>' + escapeHtml(r.official_email) + '</b></p>' +
                '<p>A kóddal a programban a <b>Van meghívókódom</b> gombra kattintva aktiválhatod az iskolát. Ekkor te leszel az iskola adminja, és ezzel az e-mail címmel tudsz majd belépni.</p>' +
                '<p>A kód 24 óráig érvényes. Ha lejárt, itt kérhetsz újat:</p>' +
                '<p style="text-align:center; margin-top:24px;">' +
                '<a href="' + ujKodLink + '" style="background:#3d6fe0; color:#ffffff; padding:12px 24px; border-radius:8px; text-decoration:none; font-weight:bold;">Új kód kérése</a>' +
                '</p>';
            await emailKuldes(r.contact_email, 'Regisztráció elfogadva – ' + r.short_name, levelSablon('Regisztráció elfogadva', tartalom));

            return res.send(oldal('Elfogadva', '<p>Az iskolát létrehoztuk. A kódot elküldtük ide: <b>' + escapeHtml(r.official_email) + '</b>, a kapcsolattartót (' + escapeHtml(r.contact_email) + ') értesítettük.</p>'));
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

router.post('/activate', aktivalasKorlat, async (req, res) => {
    const { omCode, code, password } = req.body;

    if (!omCode || !code || !password) {
        return res.status(400).json({ error: 'Minden mezőt ki kell tölteni.' });
    }
    if (password.length < 8) {
        return res.status(400).json({ error: 'A jelszó legalább 8 karakter legyen.' });
    }

    try {
        const [jelentkezesek] = await pool.query("SELECT * FROM institution_registrations WHERE om_code = ? AND status = 'approved'", [omCode]);
        if (jelentkezesek.length === 0) {
            return res.status(400).json({ error: 'Ezzel az OM-azonosítóval nincs aktiválásra váró iskola.' });
        }
        const r = jelentkezesek[0];

        const [kodok] = await pool.query("SELECT *, expires_at < NOW() AS lejart FROM verification_codes WHERE registration_id = ? AND purpose = 'institution_activation' AND used_at IS NULL ORDER BY id DESC LIMIT 1", [r.id]);
        if (kodok.length === 0) {
            return res.status(400).json({ error: 'Nincs érvényes aktiváló kód.' });
        }

        const v = kodok[0];
        if (v.lejart) {
            return res.status(400).json({ error: 'A kód lejárt. Új kódot a kapcsolattartónak küldött levélben lévő „Új kód kérése” gombbal kérhetsz.' });
        }
        if (v.attempts >= 5) {
            return res.status(400).json({ error: 'Túl sok hibás próbálkozás. Új kódot a kapcsolattartónak küldött levélben lévő „Új kód kérése” gombbal kérhetsz.' });
        }
        if (hash(code) !== v.code_hash) {
            await pool.query('UPDATE verification_codes SET attempts = attempts + 1 WHERE id = ?', [v.id]);
            return res.status(400).json({ error: 'Hibás kód.' });
        }

        const jelszoHash = await bcrypt.hash(password, 12);
        await pool.query("INSERT INTO users (institution_id, name, email, password_hash, role, must_change_password) VALUES (?, ?, ?, ?, 'admin', FALSE)", [r.institution_id, r.contact_name, r.contact_email, jelszoHash]);

        await pool.query("UPDATE institutions SET status = 'active' WHERE id = ?", [r.institution_id]);

        const most = new Date();
        let ev = most.getFullYear();
        if (most.getMonth() < 8) {
            ev = ev - 1;
        }
        const cim = ev + '/' + String((ev + 1) % 100).padStart(2, '0');
        await pool.query('INSERT INTO school_years (institution_id, title, start_date, end_date, is_active) VALUES (?, ?, ?, ?, TRUE)', [r.institution_id, cim, ev + '-09-01', (ev + 1) + '-08-31']);

        await pool.query('UPDATE verification_codes SET used_at = NOW() WHERE id = ?', [v.id]);
        await pool.query("UPDATE institution_registrations SET status = 'activated' WHERE id = ?", [r.id]);

        res.status(201).json({
            message: 'Az iskola aktiválva! Most már bejelentkezhetsz ezzel az e-mail címmel: ' + r.contact_email
        });
    } catch (err) {
        console.error(err);
        res.status(500).json({ error: 'Szerverhiba' });
    }
});

router.get('/resend-code', async (req, res) => {
    const om = req.query.om || '';
    const tartalom =
        '<p>Ha az aktiváló kód lejárt vagy elveszett, itt kérhetsz újat. Az új kódot az iskola hivatalos e-mail címére küldjük.</p>' +
        '<form method="POST" action="resend-code" style="margin-top:24px;">' +
        '<input type="hidden" name="omCode" value="' + escapeHtml(om) + '">' +
        '<p>OM-azonosító: <b>' + escapeHtml(om) + '</b></p>' +
        '<button style="background:#3d6fe0; color:#fff; border:0; padding:10px 20px; border-radius:8px; font-weight:bold; cursor:pointer;">Új kód kérése</button>' +
        '</form>';
    res.send(oldal('Új aktiváló kód', tartalom));
});

router.post('/resend-code', aktivalasKorlat, async (req, res) => {
    const omCode = req.body.omCode;

    try {
        const [jelentkezesek] = await pool.query("SELECT * FROM institution_registrations WHERE om_code = ? AND status = 'approved'", [omCode || '']);
        if (jelentkezesek.length === 0) {
            return res.status(400).send(oldal('Hiba', '<p>Ezzel az OM-azonosítóval nincs aktiválásra váró iskola. Lehet, hogy már aktiválták.</p>'));
        }
        const r = jelentkezesek[0];

        await aktivaloKodKuldes(r, 'Új aktiváló kód', 'Új aktiváló kódot kértek ehhez az iskolához: <b>' + escapeHtml(r.name) + '</b>');

        res.send(oldal('Elküldve', '<p>Az új kódot elküldtük az iskola hivatalos e-mail címére: <b>' + escapeHtml(r.official_email) + '</b></p>'));
    } catch (err) {
        console.error(err);
        res.status(500).send(oldal('Hiba', '<p>Szerverhiba.</p>'));
    }
});

export default router;