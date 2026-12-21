-- =====================================================================
-- Oktatási Pénzügykezelő (OP) – a jelenleg használt táblák
-- Csak szerkezet, adat (INSERT) nélkül. Az adatokat kézzel kell felvinni.
--
-- Biztonságosan futtatható a meglévő adatbázison is: semmit nem töröl,
-- a már létező táblákat kihagyja (IF NOT EXISTS).
-- =====================================================================

CREATE DATABASE IF NOT EXISTS oktatasi_penzugykezelo
  DEFAULT CHARACTER SET utf8mb4 -- A magyar betuket is jol kezeli
  DEFAULT COLLATE utf8mb4_hungarian_ci; -- A magyar betuket konnyebben es jobban rendezi
USE oktatasi_penzugykezelo;


-- Iskolák. Csak az 'active' iskola látszik a belépésnél.
CREATE TABLE IF NOT EXISTS institutions (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  code VARCHAR(20) NOT NULL UNIQUE, -- OM-azonosító
  name VARCHAR(200) NOT NULL, -- teljes név
  short_name VARCHAR(60) NOT NULL, -- rövid név (menü)
  address VARCHAR(255) NULL,
  email VARCHAR(190) NULL, -- hivatalos e-mail cím
  phone VARCHAR(30) NULL,
  foundation_name VARCHAR(200) NULL, -- alapítvány neve (bizonylaton)
  account_number VARCHAR(40) NULL, -- bankszámlaszám (ide utalnak)
  tax_number VARCHAR(20) NULL,
  status ENUM('pending','active','inactive') NOT NULL DEFAULT 'pending',
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Felhasználók. Jelszó csak bcrypt hash-ként.
-- admin: az iskola pénzügyese, a desktopot használja; iskolánként EGY (a szerver ellenőrzi)
-- teacher: osztályfőnök (web), student: diák (telefonos app) – ezekből akármennyi
CREATE TABLE IF NOT EXISTS users (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  name VARCHAR(120) NOT NULL,
  email VARCHAR(190) NOT NULL,
  password_hash VARCHAR(255) NOT NULL,
  role ENUM('admin','teacher','student') NOT NULL,
  must_change_password BOOLEAN NOT NULL DEFAULT TRUE, -- első belépéskor jelszót kell cserélnie
  active BOOLEAN NOT NULL DEFAULT TRUE,
  failed_logins TINYINT UNSIGNED NOT NULL DEFAULT 0, -- rossz jelszavak száma
  locked_until DATETIME NULL, -- 5 rossz jelszó után 15 percre zárolva
  last_login_at DATETIME NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  UNIQUE (institution_id, email), -- egy iskolán belül egyedi e-mail
  FOREIGN KEY (institution_id) REFERENCES institutions(id)
);

-- Iskolák regisztrációja (a desktopról beküldött űrlap).
-- pending_review → (a készítők e-mailben elfogadják) approved → (beírták a kódot) activated
--                → (elutasítják) rejected
CREATE TABLE IF NOT EXISTS institution_registrations (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  om_code VARCHAR(20) NOT NULL,
  name VARCHAR(200) NOT NULL,
  short_name VARCHAR(60) NOT NULL,
  address VARCHAR(255) NOT NULL,
  official_email VARCHAR(190) NOT NULL, -- ide megy az aktiváló kód
  contact_name VARCHAR(120) NOT NULL, -- ő lesz az első admin
  contact_position VARCHAR(80) NOT NULL,
  contact_email VARCHAR(190) NOT NULL,
  contact_phone VARCHAR(30) NULL,
  status ENUM('pending_review','approved','rejected','activated') NOT NULL DEFAULT 'pending_review',
  review_token_hash CHAR(64) NOT NULL, -- az Elfogad/Elutasít link titkos részének SHA-256 hash-e
  reject_reason VARCHAR(255) NULL,
  institution_id INT UNSIGNED NULL, -- elfogadáskor létrejött iskola
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  reviewed_at DATETIME NULL,

  FOREIGN KEY (institution_id) REFERENCES institutions(id)
);

-- E-mailben küldött 6 jegyű kódok (iskola aktiválása, elfelejtett jelszó).
-- A kódból csak SHA-256 hash kerül ide. Lejár, egyszer használható, max. 5 próba.
CREATE TABLE IF NOT EXISTS verification_codes (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  purpose ENUM('institution_activation','password_reset') NOT NULL,
  registration_id INT UNSIGNED NULL, -- iskola aktiválásánál
  user_id INT UNSIGNED NULL, -- elfelejtett jelszónál
  code_hash CHAR(64) NOT NULL,
  expires_at DATETIME NOT NULL, -- aktiválás: 24 óra, jelszó: 15 perc
  attempts TINYINT UNSIGNED NOT NULL DEFAULT 0,
  used_at DATETIME NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  FOREIGN KEY (registration_id) REFERENCES institution_registrations(id),
  FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Tanévek. Iskolánként egyszerre egy aktív (a szerver ellenőrzi).
CREATE TABLE IF NOT EXISTS school_years (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  title VARCHAR(20) NOT NULL, -- pl. 2026/27
  start_date DATE NOT NULL,
  end_date DATE NOT NULL,
  is_active BOOLEAN NOT NULL DEFAULT FALSE,
  
  UNIQUE (institution_id, title),
  FOREIGN KEY (institution_id) REFERENCES institutions(id)
);

-- Osztályok, tanévenként.
CREATE TABLE IF NOT EXISTS classes (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  school_year_id INT UNSIGNED NOT NULL,
  name VARCHAR(20) NOT NULL, -- pl. 9.A, 1/9.E
  grade TINYINT UNSIGNED NOT NULL, -- évfolyam: 9–13

  UNIQUE (school_year_id, name),
  FOREIGN KEY (school_year_id) REFERENCES school_years(id)
);

-- Osztályfőnökök és helyetteseik. Osztályonként legfeljebb egy ofő és egy helyettes.
CREATE TABLE IF NOT EXISTS class_teachers (
  class_id INT UNSIGNED NOT NULL,
  user_id INT UNSIGNED NOT NULL, -- a tanár (role = 'teacher')
  is_deputy BOOLEAN NOT NULL DEFAULT FALSE, -- FALSE: ofő, TRUE: helyettes

  PRIMARY KEY (class_id, user_id),
  FOREIGN KEY (class_id) REFERENCES classes(id),
  FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Diákok.
CREATE TABLE IF NOT EXISTS students (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  class_id INT UNSIGNED NULL, -- jelenlegi osztály
  user_id INT UNSIGNED NULL, -- a diák app fiókja (ha már belépett)
  name VARCHAR(120) NOT NULL,
  om_id CHAR(11) NULL, -- oktatási azonosító (a diák appban nem jelenik meg)
  public_code CHAR(8) NOT NULL UNIQUE, -- belső diákkód: keresés, utalási közlemény
  qr_token CHAR(32) NOT NULL UNIQUE, -- a diák QR-kódja a pénztárhoz
  status ENUM('active','graduated','left') NOT NULL DEFAULT 'active', -- aktív / végzett / elment
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  INDEX (name), -- gyors névkeresés a pénztárban
  FOREIGN KEY (institution_id) REFERENCES institutions(id),
  FOREIGN KEY (class_id) REFERENCES classes(id),
  FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Meghívók: az admin hívja meg a tanárokat és a diákokat (8 karakteres kód).
-- Diákoknál a kódot kinyomtatva kapják meg, 14 napig érvényes.
CREATE TABLE IF NOT EXISTS invitations (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  email VARCHAR(190) NULL, -- tanárnál a meghívott címe; diáknál a beváltáskor kerül bele
  role ENUM('teacher','student') NOT NULL,
  student_id INT UNSIGNED NULL, -- diák meghívásánál: melyik diákhoz tartozik a fiók
  code_hash CHAR(64) NOT NULL, -- a meghívókód SHA-256 hash-e
  invited_by INT UNSIGNED NOT NULL, -- az admin
  expires_at DATETIME NOT NULL,
  used_at DATETIME NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  FOREIGN KEY (institution_id) REFERENCES institutions(id),
  FOREIGN KEY (invited_by) REFERENCES users(id),
  FOREIGN KEY (student_id) REFERENCES students(id)
);

-- Tárgyak (katalógus), iskolánként. Tárgyat nem törlünk, csak kivezetünk (active = FALSE),
-- mert a régi kérelmek és rendelések hivatkoznak rá.
CREATE TABLE IF NOT EXISTS products (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  name VARCHAR(120) NOT NULL, -- pl. Iskolapóló
  category VARCHAR(60) NULL, -- pl. Ruházat, Jegyzet, Kulcs
  base_price INT UNSIGNED NOT NULL, -- alapár forintban
  returnable BOOLEAN NOT NULL DEFAULT FALSE, -- vissza kell-e adni (kauciós tárgy)
  deposit INT UNSIGNED NOT NULL DEFAULT 0, -- kaució összege
  active BOOLEAN NOT NULL DEFAULT TRUE, -- kivezetett tárgy nem választható új kérelembe
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  UNIQUE (institution_id, name),
  FOREIGN KEY (institution_id) REFERENCES institutions(id)
);

-- Tárgyváltozatok (méret, szín). Ha egy tárgynak nincs változata, nincs ide sora.
CREATE TABLE IF NOT EXISTS product_variants (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  product_id INT UNSIGNED NOT NULL,
  name VARCHAR(40) NOT NULL, -- pl. S, M, XL
  price_diff INT NOT NULL DEFAULT 0, -- eltérés az alapártól (lehet negatív)
  sort_order TINYINT UNSIGNED NOT NULL DEFAULT 0, -- sorrend a listákban (S → XXL)
  active BOOLEAN NOT NULL DEFAULT TRUE, -- törölt változat: a régi rendelések miatt megmarad

  UNIQUE (product_id, name),
  FOREIGN KEY (product_id) REFERENCES products(id)
);

-- Kérelmek: fizetési, rendelési vagy kauciós. Tanévhez kötődnek.
-- draft (piszkozat) → open (nyitott) → closed (lezárt), vagy cancelled (visszavont)
CREATE TABLE IF NOT EXISTS requests (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  school_year_id INT UNSIGNED NOT NULL,
  type ENUM('payment','order','deposit') NOT NULL DEFAULT 'payment',
  title VARCHAR(160) NOT NULL,
  description TEXT NULL,
  amount INT UNSIGNED NULL, -- fizetési kérelemnél: összeg diákonként; rendelésinél és kauciósnál NULL
  due_date DATE NULL, -- fizetési határidő
  teacher_can_collect BOOLEAN NOT NULL DEFAULT TRUE, -- az ofő beszedheti-e készpénzben
  state ENUM('draft','open','closed','cancelled') NOT NULL DEFAULT 'draft',
  published_at DATETIME NULL, -- megnyitás ideje
  closed_at DATETIME NULL,
  created_by INT UNSIGNED NOT NULL, -- az admin
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  INDEX (school_year_id, state),
  FOREIGN KEY (school_year_id) REFERENCES school_years(id),
  FOREIGN KEY (created_by) REFERENCES users(id)
);

-- Mely osztályoknak szól a kérelem.
CREATE TABLE IF NOT EXISTS request_classes (
  request_id INT UNSIGNED NOT NULL,
  class_id INT UNSIGNED NOT NULL,

  PRIMARY KEY (request_id, class_id),
  FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE,
  FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Kérelem tételei: rendelési és kauciós kérelemnél a választható tárgyak.
-- Az ár itt rögzül, így a katalógus későbbi árváltozása nem módosítja a kiadott kérelmet.
CREATE TABLE IF NOT EXISTS request_items (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id INT UNSIGNED NOT NULL,
  product_id INT UNSIGNED NOT NULL,
  price INT UNSIGNED NOT NULL, -- egységár ebben a kérelemben (kauciónál a kaució)
  max_qty TINYINT UNSIGNED NOT NULL DEFAULT 1, -- diákonként legfeljebb ennyi darab

  UNIQUE (request_id, product_id),
  FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE,
  FOREIGN KEY (product_id) REFERENCES products(id)
);

-- Kötelezettségek: diákonként, hogy mennyit kell fizetnie egy kérelemre.
-- A kérelem megnyitásakor jönnek létre a célcsoport aktív diákjainak.
-- Rendelési és kauciós kérelemnél a due_amount 0-ról indul, és a rendelés összege lesz.
CREATE TABLE IF NOT EXISTS obligations (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id INT UNSIGNED NOT NULL,
  student_id INT UNSIGNED NOT NULL,
  due_amount INT UNSIGNED NOT NULL, -- az eredeti összeg
  discount INT UNSIGNED NOT NULL DEFAULT 0, -- kedvezmény forintban
  discount_reason VARCHAR(255) NULL, -- a kedvezmény vagy az elengedés indoklása
  paid_amount INT UNSIGNED NOT NULL DEFAULT 0, -- befizetve összesen (készpénz + utalás)
  with_teacher INT UNSIGNED NOT NULL DEFAULT 0, -- a befizetett készpénzből az ofőnél lévő, még le nem adott rész (mindig készpénz)
  status ENUM('open','with_teacher','partial','paid','waived','cancelled') NOT NULL DEFAULT 'open',
  due_date DATE NULL,
  refunded_at DATETIME NULL, -- visszavont kérelemnél: mikor kapta vissza a pénzt
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  UNIQUE (request_id, student_id), -- egy diáknak egy kérelemre egy kötelezettsége van
  INDEX (student_id, status),
  FOREIGN KEY (request_id) REFERENCES requests(id),
  FOREIGN KEY (student_id) REFERENCES students(id)
);

-- Rendelési sorok: mit kért a diák (a kötelezettségéhez kötve), és hol tart a tárgy.
-- ordered (rendelve) → received (beérkezett) → sent (átadva az ofőnek, megerősítésre vár)
-- → with_teacher (ofőnél) → handed_out (kiosztva) → signed (aláírva);
-- kauciós tárgynál utána returned (visszahozva) vagy lost (elveszett).
CREATE TABLE IF NOT EXISTS order_lines (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  obligation_id INT UNSIGNED NOT NULL,
  product_id INT UNSIGNED NOT NULL,
  variant_id INT UNSIGNED NULL, -- NULL, ha a tárgynak nincs változata
  qty TINYINT UNSIGNED NOT NULL,
  unit_price INT UNSIGNED NOT NULL, -- a rendeléskori egységár (változat árkülönbözetével)
  item_status ENUM('ordered','received','sent','with_teacher','handed_out','signed','returned','lost') NOT NULL DEFAULT 'ordered',
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  INDEX (obligation_id),
  FOREIGN KEY (obligation_id) REFERENCES obligations(id),
  FOREIGN KEY (product_id) REFERENCES products(id),
  FOREIGN KEY (variant_id) REFERENCES product_variants(id)
);

-- Ofői leadások: az ofő a webes felületen leadja a beszedett készpénzt, a pénztáros megszámolja és átveszi.
CREATE TABLE IF NOT EXISTS cash_handovers (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  teacher_id INT UNSIGNED NOT NULL,
  class_id INT UNSIGNED NOT NULL,
  expected_amount INT UNSIGNED NOT NULL, -- a beszedések összege
  counted_amount INT UNSIGNED NULL, -- amit a pénztáros megszámolt
  status ENUM('submitted','accepted','accepted_with_difference','rejected') NOT NULL DEFAULT 'submitted',
  note VARCHAR(255) NULL,
  difference_reason VARCHAR(255) NULL,
  submitted_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  received_by INT UNSIGNED NULL,
  received_at DATETIME NULL,

  INDEX (institution_id, status),
  FOREIGN KEY (institution_id) REFERENCES institutions(id),
  FOREIGN KEY (teacher_id) REFERENCES users(id),
  FOREIGN KEY (class_id) REFERENCES classes(id),
  FOREIGN KEY (received_by) REFERENCES users(id)
);

-- Bizonylatok: egy befizetés (pénztárban vagy ofői leadás átvételekor). Iskolánként saját számozás (pl. 2026/000419).
CREATE TABLE IF NOT EXISTS receipts (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  number VARCHAR(20) NOT NULL, -- bizonylatszám
  student_id INT UNSIGNED NOT NULL,
  cash_amount INT UNSIGNED NOT NULL DEFAULT 0, -- készpénz (a visszajáró nélkül)
  transfer_amount INT UNSIGNED NOT NULL DEFAULT 0, -- utalás
  note VARCHAR(255) NULL,
  source ENUM('desk','handover') NOT NULL DEFAULT 'desk', -- pénztár vagy ofői leadás
  handover_id INT UNSIGNED NULL,
  recorded_by INT UNSIGNED NOT NULL, -- ki rögzítette
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  cancelled_at DATETIME NULL, -- sztornó: a bizonylat nem törlődik
  cancelled_by INT UNSIGNED NULL,
  cancel_reason VARCHAR(255) NULL,

  UNIQUE (institution_id, number),
  INDEX (student_id),
  FOREIGN KEY (institution_id) REFERENCES institutions(id),
  FOREIGN KEY (student_id) REFERENCES students(id),
  FOREIGN KEY (handover_id) REFERENCES cash_handovers(id),
  FOREIGN KEY (recorded_by) REFERENCES users(id),
  FOREIGN KEY (cancelled_by) REFERENCES users(id)
);

-- Bizonylattételek: melyik kötelezettségre mennyi ment készpénzben és utalással.
CREATE TABLE IF NOT EXISTS payments (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  receipt_id INT UNSIGNED NOT NULL,
  obligation_id INT UNSIGNED NOT NULL,
  cash_amount INT UNSIGNED NOT NULL DEFAULT 0,
  transfer_amount INT UNSIGNED NOT NULL DEFAULT 0,

  INDEX (obligation_id),
  FOREIGN KEY (receipt_id) REFERENCES receipts(id),
  FOREIGN KEY (obligation_id) REFERENCES obligations(id)
);

-- Ofői beszedések: az ofő a diáktól átvett készpénzt rögzíti, a leadáskor kapnak handover_id-t.
CREATE TABLE IF NOT EXISTS collections (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  obligation_id INT UNSIGNED NOT NULL,
  teacher_id INT UNSIGNED NOT NULL,
  amount INT UNSIGNED NOT NULL,
  collected_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  handover_id INT UNSIGNED NULL, -- NULL, amíg nincs leadva
  cancelled_at DATETIME NULL, -- visszavonás: a sor nem törlődik
  cancel_reason VARCHAR(255) NULL,

  INDEX (teacher_id, handover_id),
  FOREIGN KEY (obligation_id) REFERENCES obligations(id),
  FOREIGN KEY (teacher_id) REFERENCES users(id),
  FOREIGN KEY (handover_id) REFERENCES cash_handovers(id)
);

-- Napi pénztárzárás: a várt és a megszámolt készpénz naponta egyszer.
CREATE TABLE IF NOT EXISTS cash_closings (
  id INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NOT NULL,
  day DATE NOT NULL,
  expected_cash INT NOT NULL,
  counted_cash INT NOT NULL,
  note VARCHAR(255) NULL,
  closed_by INT UNSIGNED NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  UNIQUE (institution_id, day),
  FOREIGN KEY (institution_id) REFERENCES institutions(id),
  FOREIGN KEY (closed_by) REFERENCES users(id)
);