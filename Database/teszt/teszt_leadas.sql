-- Teszt: egy ofői leadás szimulálása (amíg a webes felület nincs kész).
-- Az osztály nevét írd át, ha kell. Az osztálynak kell, hogy legyen ofője és nyitott kérelme.
SET @iskola = 2;

SET @osztaly = (SELECT s.class_id
  FROM obligations o
  JOIN students s ON s.id = o.student_id
  JOIN requests r ON r.id = o.request_id
  JOIN school_years sy ON sy.id = r.school_year_id
  WHERE sy.institution_id = @iskola AND r.state = 'open' AND r.teacher_can_collect = TRUE
    AND o.status IN ('open', 'partial') AND o.paid_amount + o.discount + 2000 <= o.due_amount
  LIMIT 1);

SET @tanar = COALESCE(
  (SELECT user_id FROM class_teachers WHERE class_id = @osztaly ORDER BY is_deputy LIMIT 1),
  (SELECT id FROM users WHERE institution_id = @iskola AND role = 'teacher' LIMIT 1),
  (SELECT id FROM users WHERE institution_id = @iskola AND role = 'admin' LIMIT 1)
);

CREATE TEMPORARY TABLE teszt_kot AS
SELECT o.id, 2000 AS osszeg
FROM obligations o
JOIN students s ON s.id = o.student_id
JOIN requests r ON r.id = o.request_id
WHERE s.class_id = @osztaly AND r.state = 'open' AND r.teacher_can_collect = TRUE
  AND o.status IN ('open', 'partial') AND o.paid_amount + o.discount + 2000 <= o.due_amount
LIMIT 2;

INSERT INTO cash_handovers (institution_id, teacher_id, class_id, expected_amount, note)
SELECT sy.institution_id, @tanar, @osztaly, (SELECT SUM(osszeg) FROM teszt_kot), 'Teszt leadás'
FROM classes c JOIN school_years sy ON sy.id = c.school_year_id
WHERE c.id = @osztaly;
SET @leadas = LAST_INSERT_ID();

INSERT INTO collections (obligation_id, teacher_id, amount, handover_id)
SELECT id, @tanar, osszeg, @leadas FROM teszt_kot;

UPDATE obligations o JOIN teszt_kot t ON t.id = o.id
SET o.paid_amount = o.paid_amount + t.osszeg, o.with_teacher = o.with_teacher + t.osszeg, o.status = 'with_teacher';

DROP TEMPORARY TABLE teszt_kot;

SELECT @osztaly AS osztaly, @tanar AS tanar, @leadas AS leadas;
