-- =====================================================================
-- Oktatási Pénzügykezelő (OP) – a tesztadatok törlése egy iskolából
-- Csak a teszt_adatok_meglevo_iskolaba.sql által létrehozott adatokat törli:
-- a 4 tesztkérelmet, a 12 tesztdiákot (OM-azonosító és app fiók nélkül),
-- a TESZT/ kezdetű bizonylatokat és a 3 tesztárgyat. Osztályt és tanévet nem töröl.
-- Futtatás előtt írd be az OM-kódot, és készíts mentést!
-- =====================================================================

USE oktatasi_penzugykezelo;
SET NAMES utf8mb4 COLLATE utf8mb4_hungarian_ci;

SET @om = 'IDE_AZ_ISKOLA_OM_KODJA';
SET @iskola = (SELECT id FROM institutions WHERE code = @om);

START TRANSACTION;

CREATE TEMPORARY TABLE teszt_kerelmek AS
SELECT r.id FROM requests r
JOIN school_years sy ON sy.id = r.school_year_id
WHERE sy.institution_id = @iskola
  AND r.title IN ('Színházjegy', 'Gólyatábor 2027', 'Iskolapóló és nyakkendő', 'Szekrénykulcs 2026/27');

CREATE TEMPORARY TABLE teszt_diakok AS
SELECT id FROM students
WHERE institution_id = @iskola AND om_id IS NULL AND user_id IS NULL
  AND name IN ('Kiss Anna', 'Nagy Bence', 'Tóth Lili', 'Szabó Márk', 'Kovács Zsófia', 'Horváth Dániel',
               'Varga Eszter', 'Molnár Péter', 'Farkas Réka', 'Balogh Ádám', 'Papp Nóra', 'Lakatos Bálint');

CREATE TEMPORARY TABLE teszt_kotelezettsegek AS
SELECT id FROM obligations
WHERE request_id IN (SELECT id FROM teszt_kerelmek);

INSERT INTO teszt_kotelezettsegek (id)
SELECT id FROM obligations
WHERE student_id IN (SELECT id FROM teszt_diakok);

DELETE FROM payments WHERE obligation_id IN (SELECT id FROM teszt_kotelezettsegek);
DELETE FROM receipts WHERE institution_id = @iskola AND number LIKE 'TESZT/%';
DELETE FROM order_lines WHERE obligation_id IN (SELECT id FROM teszt_kotelezettsegek);
DELETE FROM obligations WHERE id IN (SELECT id FROM teszt_kotelezettsegek);
DELETE FROM request_items WHERE request_id IN (SELECT id FROM teszt_kerelmek);
DELETE FROM request_classes WHERE request_id IN (SELECT id FROM teszt_kerelmek);
DELETE FROM requests WHERE id IN (SELECT id FROM teszt_kerelmek);
DELETE FROM invitations WHERE student_id IN (SELECT id FROM teszt_diakok);
DELETE FROM students WHERE id IN (SELECT id FROM teszt_diakok);

DELETE FROM product_variants WHERE product_id IN (
    SELECT id FROM products WHERE institution_id = @iskola AND name IN ('Iskolapóló', 'Nyakkendő', 'Szekrénykulcs'));
DELETE FROM products WHERE institution_id = @iskola AND name IN ('Iskolapóló', 'Nyakkendő', 'Szekrénykulcs');

DROP TEMPORARY TABLE teszt_kerelmek;
DROP TEMPORARY TABLE teszt_diakok;
DROP TEMPORARY TABLE teszt_kotelezettsegek;

COMMIT;
