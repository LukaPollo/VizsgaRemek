-- =====================================================================
-- Oktatási Pénzügykezelő (OP) – tesztadatok egy üres adatbázishoz
-- Futtatás előtt az @jelszo sorba írd be a bcrypt hash-t (lásd lent).
-- Belépés: OM-kód 203050 · admin@teszt.hu · Teszt1234!
-- A rendelési rész táblái (products, request_items, order_lines…) is kellenek hozzá.
-- =====================================================================

USE oktatasi_penzugykezelo;
SET NAMES utf8mb4 COLLATE utf8mb4_hungarian_ci;

-- A "Teszt1234!" jelszó bcrypt hash-e (a szerver mappájában generáld).
SET @jelszo = 'IDE_MASOLD_A_HASH-T';

-- Iskola
INSERT INTO institutions (code, name, short_name, address, email, foundation_name, account_number, status)
VALUES ('203050', 'Teszt Technikum és Gimnázium', 'Teszt Technikum', '1111 Budapest, Teszt utca 1.',
        'iskola@teszt.hu', 'Teszt Diákokért Alapítvány', '11111111-22222222-33333333', 'active');
SET @iskola = LAST_INSERT_ID();

-- Admin (pénzügyes) – nem kell jelszót cserélnie az első belépéskor
INSERT INTO users (institution_id, name, email, password_hash, role, must_change_password)
VALUES (@iskola, 'Teszt Admin', 'admin@teszt.hu', @jelszo, 'admin', FALSE);
SET @admin = LAST_INSERT_ID();

-- Aktív tanév
INSERT INTO school_years (institution_id, title, start_date, end_date, is_active)
VALUES (@iskola, '2026/27', '2026-09-01', '2027-06-30', TRUE);
SET @tanev = LAST_INSERT_ID();

-- Osztályok
INSERT INTO classes (school_year_id, name, grade) VALUES (@tanev, '9.A', 9);
SET @o9a = LAST_INSERT_ID();
INSERT INTO classes (school_year_id, name, grade) VALUES (@tanev, '9.B', 9);
SET @o9b = LAST_INSERT_ID();
INSERT INTO classes (school_year_id, name, grade) VALUES (@tanev, '10.A', 10);
SET @o10a = LAST_INSERT_ID();

-- Diákok (belső kód: 8 karakter, QR token: 32 karakter, mindkettő egyedi)
INSERT INTO students (institution_id, class_id, name, om_id, public_code, qr_token) VALUES
(@iskola, @o9a,  'Kiss Anna',      '71234567890', 'VZTJRQ9L', 'b1fd0210d55e0f85926cc50475064a1e'),
(@iskola, @o9a,  'Nagy Bence',     '71234567891', 'VZSJJXCD', '26f9a5d65c2476168384a5fe9b3fe351'),
(@iskola, @o9a,  'Tóth Lili',      NULL,          'M7SS8LKV', 'fd145c2b89254109f334aaefe3f79d95'),
(@iskola, @o9a,  'Szabó Márk',     '71234567892', 'BJNPYZZP', '0b555065187a6ede7b9ce207dcf60084'),
(@iskola, @o9b,  'Kovács Zsófia',  '71234567893', 'WWB4J76Y', 'fa25617f53333b4fea9d4f7311c07ba3'),
(@iskola, @o9b,  'Horváth Dániel', NULL,          'HHF2BW8Z', 'e20e2ab824657dfab768b726ad70f882'),
(@iskola, @o9b,  'Varga Eszter',   '71234567894', '4JMS6ND4', 'b27371ffd340eab2bf5d500fcb20bf81'),
(@iskola, @o9b,  'Molnár Péter',   '71234567895', '5PEZV98R', '0b54ab26327c1dffef69a85b5bdbcebf'),
(@iskola, @o10a, 'Farkas Réka',    '71234567896', 'BQGS9SU4', '0bb2a52cd8643b66e422c303425d9588'),
(@iskola, @o10a, 'Balogh Ádám',    NULL,          '88JM9P9L', '629663d12ebc35cd34996078e6dd08ca'),
(@iskola, @o10a, 'Papp Nóra',      '71234567897', 'EZTQZFTL', 'c2d29cec10af8dc2fe3593a902c9c045'),
(@iskola, @o10a, 'Lakatos Bálint', '71234567898', 'HCQN77UD', 'a7e66d5242ebc1db5b3c2f7b8299fad8');

-- 1. kérelem: piszkozat (még nincsenek kötelezettségek)
INSERT INTO requests (school_year_id, type, title, description, amount, due_date, created_by)
VALUES (@tanev, 'payment', 'Színházjegy', 'Tavaszi színházlátogatás', 3200, '2027-03-10', @admin);
SET @k1 = LAST_INSERT_ID();
INSERT INTO request_classes (request_id, class_id) VALUES (@k1, @o10a);

-- 2. kérelem: nyitott, a két 9. osztálynak
INSERT INTO requests (school_year_id, type, title, description, amount, due_date, state, published_at, created_by)
VALUES (@tanev, 'payment', 'Gólyatábor 2027', 'Háromnapos gólyatábor', 25000, '2027-02-15', 'open', NOW(), @admin);
SET @k2 = LAST_INSERT_ID();
INSERT INTO request_classes (request_id, class_id) VALUES (@k2, @o9a), (@k2, @o9b);

-- A megnyitáskor létrejövő kötelezettségek (ugyanaz a lekérdezés, mint a szerveren)
INSERT INTO obligations (request_id, student_id, due_amount, due_date)
SELECT r.id, s.id, r.amount, r.due_date
FROM requests r
JOIN request_classes rc ON rc.request_id = r.id
JOIN students s ON s.class_id = rc.class_id
WHERE r.id = @k2 AND s.status = 'active';

-- Egy befizetés: Kiss Anna 10 000 Ft készpénz + 5 000 Ft utalás
SET @kot = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id
            WHERE o.request_id = @k2 AND s.name = 'Kiss Anna');

INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, recorded_by)
SELECT @iskola, '2027/000001', o.student_id, 10000, 5000, @admin FROM obligations o WHERE o.id = @kot;
INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount)
VALUES (LAST_INSERT_ID(), @kot, 10000, 5000);
UPDATE obligations SET paid_amount = 15000, status = 'partial' WHERE id = @kot;

-- Egy kedvezmény: Horváth Dániel 5 000 Ft testvérkedvezmény
UPDATE obligations o JOIN students s ON s.id = o.student_id
SET o.discount = 5000, o.discount_reason = 'Testvérkedvezmény'
WHERE o.request_id = @k2 AND s.name = 'Horváth Dániel';

-- Tárgykatalógus
INSERT INTO products (institution_id, name, category, base_price) VALUES (@iskola, 'Iskolapóló', 'Ruházat', 4500);
SET @polo = LAST_INSERT_ID();
INSERT INTO product_variants (product_id, name, price_diff, sort_order) VALUES
(@polo, 'S', 0, 0), (@polo, 'M', 0, 1), (@polo, 'L', 0, 2), (@polo, 'XL', 0, 3), (@polo, 'XXL', 500, 4);
SET @polo_s = (SELECT id FROM product_variants WHERE product_id = @polo AND name = 'S');
SET @polo_m = (SELECT id FROM product_variants WHERE product_id = @polo AND name = 'M');
SET @polo_l = (SELECT id FROM product_variants WHERE product_id = @polo AND name = 'L');
SET @polo_xxl = (SELECT id FROM product_variants WHERE product_id = @polo AND name = 'XXL');

INSERT INTO products (institution_id, name, category, base_price) VALUES (@iskola, 'Nyakkendő', 'Ruházat', 2500);
SET @nyak = LAST_INSERT_ID();

INSERT INTO products (institution_id, name, category, base_price, returnable, deposit) VALUES (@iskola, 'Szekrénykulcs', 'Kulcs', 3000, TRUE, 3000);
SET @kulcs = LAST_INSERT_ID();

-- 3. kérelem: nyitott rendelési kérelem a két 9. osztálynak
INSERT INTO requests (school_year_id, type, title, description, amount, due_date, state, published_at, created_by)
VALUES (@tanev, 'order', 'Iskolapóló és nyakkendő', 'Az ünnepélyekre kötelező póló és nyakkendő.', NULL, '2027-02-28', 'open', NOW(), @admin);
SET @k3 = LAST_INSERT_ID();
INSERT INTO request_classes (request_id, class_id) VALUES (@k3, @o9a), (@k3, @o9b);
INSERT INTO request_items (request_id, product_id, price, max_qty) VALUES (@k3, @polo, 4500, 3), (@k3, @nyak, 2500, 1);

INSERT INTO obligations (request_id, student_id, due_amount, due_date)
SELECT r.id, s.id, 0, r.due_date
FROM requests r
JOIN request_classes rc ON rc.request_id = r.id
JOIN students s ON s.class_id = rc.class_id
WHERE r.id = @k3 AND s.status = 'active';

-- 9.A: Kiss Anna 2× M póló + nyakkendő (aláírta), kifizette készpénzben
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Kiss Anna');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_m, 2, 4500, 'signed'), (@o, @nyak, NULL, 1, 2500, 'signed');
INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, recorded_by)
SELECT @iskola, '2027/000002', o.student_id, 11500, 0, @admin FROM obligations o WHERE o.id = @o;
INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (LAST_INSERT_ID(), @o, 11500, 0);
UPDATE obligations SET due_amount = 11500, paid_amount = 11500, status = 'paid' WHERE id = @o;

-- 9.A: Nagy Bence 1× L póló (kiosztva, még nem írta alá), nem fizetett
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Nagy Bence');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_l, 1, 4500, 'handed_out');
UPDATE obligations SET due_amount = 4500 WHERE id = @o;

-- 9.A: Szabó Márk 1× S póló + nyakkendő (az ofőnél), 3 000 Ft utalás
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Szabó Márk');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_s, 1, 4500, 'with_teacher'), (@o, @nyak, NULL, 1, 2500, 'with_teacher');
INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, recorded_by)
SELECT @iskola, '2027/000003', o.student_id, 0, 3000, @admin FROM obligations o WHERE o.id = @o;
INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (LAST_INSERT_ID(), @o, 0, 3000);
UPDATE obligations SET due_amount = 7000, paid_amount = 3000, status = 'partial' WHERE id = @o;

-- 9.B: a tárgyak beérkeztek, még nincsenek átadva az ofőnek
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Kovács Zsófia');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_m, 1, 4500, 'received');
UPDATE obligations SET due_amount = 4500 WHERE id = @o;

SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Horváth Dániel');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_xxl, 1, 5000, 'received'), (@o, @nyak, NULL, 1, 2500, 'received');
UPDATE obligations SET due_amount = 7500 WHERE id = @o;

-- 9.B: Molnár Péter 2× L póló, még nem érkezett be (így a rendelése még módosítható)
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k3 AND s.name = 'Molnár Péter');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES
(@o, @polo, @polo_l, 2, 4500, 'ordered');
UPDATE obligations SET due_amount = 9000 WHERE id = @o;

-- 4. kérelem: nyitott kauciós kérelem a 10.A-nak
INSERT INTO requests (school_year_id, type, title, description, amount, due_date, state, published_at, created_by)
VALUES (@tanev, 'deposit', 'Szekrénykulcs 2026/27', 'A kaucióval kiadott szekrénykulcsot a tanév végén vissza kell hozni.', NULL, '2027-01-31', 'open', NOW(), @admin);
SET @k4 = LAST_INSERT_ID();
INSERT INTO request_classes (request_id, class_id) VALUES (@k4, @o10a);
INSERT INTO request_items (request_id, product_id, price, max_qty) VALUES (@k4, @kulcs, 3000, 1);

INSERT INTO obligations (request_id, student_id, due_amount, due_date)
SELECT r.id, s.id, 0, r.due_date
FROM requests r
JOIN request_classes rc ON rc.request_id = r.id
JOIN students s ON s.class_id = rc.class_id
WHERE r.id = @k4 AND s.status = 'active';

-- Farkas Réka és Balogh Ádám kifizette a kauciót és megkapta a kulcsot
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k4 AND s.name = 'Farkas Réka');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES (@o, @kulcs, NULL, 1, 3000, 'signed');
INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, recorded_by)
SELECT @iskola, '2027/000004', o.student_id, 3000, 0, @admin FROM obligations o WHERE o.id = @o;
INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (LAST_INSERT_ID(), @o, 3000, 0);
UPDATE obligations SET due_amount = 3000, paid_amount = 3000, status = 'paid' WHERE id = @o;

SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k4 AND s.name = 'Balogh Ádám');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES (@o, @kulcs, NULL, 1, 3000, 'handed_out');
INSERT INTO receipts (institution_id, number, student_id, cash_amount, transfer_amount, recorded_by)
SELECT @iskola, '2027/000005', o.student_id, 0, 3000, @admin FROM obligations o WHERE o.id = @o;
INSERT INTO payments (receipt_id, obligation_id, cash_amount, transfer_amount) VALUES (LAST_INSERT_ID(), @o, 0, 3000);
UPDATE obligations SET due_amount = 3000, paid_amount = 3000, status = 'paid' WHERE id = @o;

-- Papp Nóra kér kulcsot, de még nem fizetett
SET @o = (SELECT o.id FROM obligations o JOIN students s ON s.id = o.student_id WHERE o.request_id = @k4 AND s.name = 'Papp Nóra');
INSERT INTO order_lines (obligation_id, product_id, variant_id, qty, unit_price, item_status) VALUES (@o, @kulcs, NULL, 1, 3000, 'ordered');
UPDATE obligations SET due_amount = 3000 WHERE id = @o;
