-- =====================================================================
-- Oktatási Pénzügykezelő (OP) – adatbázis-séma
-- Egyetlen központi szerver és egyetlen adatbázis: a desktop, a web és a
-- diák app (PWA) is ugyanahhoz a Node.js API-hoz kapcsolódik.
-- MySQL 8.0.16+ (CHECK megkötések miatt), InnoDB, utf8mb4
-- Pénzösszegek: DECIMAL(10,2), forintban
-- Minden módosítható táblán: version (ütközésvédelem, If-Match),
-- created_at, updated_at. Pénzügyi rekord nem törölhető, csak sztornózható.
-- =====================================================================

DROP DATABASE IF EXISTS oktatasi_penzugykezelo;
CREATE DATABASE oktatasi_penzugykezelo
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_hungarian_ci;
USE oktatasi_penzugykezelo;

SET NAMES utf8mb4;
SET time_zone = '+00:00';

-- ---------------------------------------------------------------------
-- 0. Intézmények (belépéskor az intézményt is ki kell választani)
-- ---------------------------------------------------------------------

CREATE TABLE institutions (
  id                INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  code              VARCHAR(20)   NOT NULL,          -- belépési kód, pl. OM intézményi azonosító
  name              VARCHAR(200)  NOT NULL,          -- teljes név (bizonylatfejléc)
  short_name        VARCHAR(60)   NOT NULL,          -- rövid név (menü, belépés)
  address           VARCHAR(255)  NULL,
  email             VARCHAR(190)  NULL,
  phone             VARCHAR(30)   NULL,
  foundation_name   VARCHAR(200)  NULL,              -- kedvezményezett (alapítvány) neve
  account_number    VARCHAR(40)   NULL,              -- ide utalnak a diákok
  tax_number        VARCHAR(20)   NULL,
  logo_path         VARCHAR(255)  NULL,
  active            BOOLEAN       NOT NULL DEFAULT TRUE,
  version           INT UNSIGNED  NOT NULL DEFAULT 1,
  updated_by        INT UNSIGNED  NULL,              -- users.id (FK a fájl végén, mert a users később jön létre)
  created_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_institution_code (code)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 1. Felhasználók és hitelesítés
-- ---------------------------------------------------------------------

CREATE TABLE users (
  id                    INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id        INT UNSIGNED  NULL,                -- NULL csak sysadmin esetén (nem tartozik iskolához)
  name                  VARCHAR(120)  NOT NULL,
  email                 VARCHAR(190)  NOT NULL,
  password_hash         VARCHAR(255)  NOT NULL,
  role                  ENUM('sysadmin','admin','finance','teacher','student','parent') NOT NULL,
                        -- sysadmin: a rendszer üzemeltetője, jóváhagyja az iskolák regisztrációját
  must_change_password  BOOLEAN       NOT NULL DEFAULT TRUE,
  active                BOOLEAN       NOT NULL DEFAULT TRUE,
  theme                 ENUM('system','light','dark') NOT NULL DEFAULT 'system',
  notify_email          BOOLEAN       NOT NULL DEFAULT TRUE,
  notify_push           BOOLEAN       NOT NULL DEFAULT TRUE,
  last_login_at         DATETIME      NULL,
  failed_logins         TINYINT UNSIGNED NOT NULL DEFAULT 0,
  locked_until          DATETIME      NULL,
  version               INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at            DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at            DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_users_email (institution_id, email),
  CONSTRAINT ck_users_institution CHECK ((role = 'sysadmin') = (institution_id IS NULL)),
  KEY ix_users_role (role, active),
  CONSTRAINT fk_users_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE refresh_tokens (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  user_id       INT UNSIGNED  NOT NULL,
  token_hash    CHAR(64)      NOT NULL,              -- SHA-256 a tokenről
  client        ENUM('desktop','web','student_app') NOT NULL,
  expires_at    DATETIME      NOT NULL,
  revoked_at    DATETIME      NULL,
  replaced_by   BIGINT UNSIGNED NULL,                -- tokenforgatás
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_refresh_token (token_hash),
  KEY ix_refresh_user (user_id, expires_at),
  CONSTRAINT fk_refresh_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE password_resets (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  user_id       INT UNSIGNED  NOT NULL,
  code_hash     CHAR(64)      NOT NULL,              -- 6 jegyű kód hash-e
  expires_at    DATETIME      NOT NULL,              -- 15 perc
  used_at       DATETIME      NULL,
  attempts      TINYINT UNSIGNED NOT NULL DEFAULT 0,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_pwreset_user (user_id, expires_at),
  CONSTRAINT fk_pwreset_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Meghívók: iskolán belüli fiókok létrehozása (nyilvános regisztráció nincs).
-- sysadmin → iskola első adminja; admin → pénzügyes, ofő, további admin.
CREATE TABLE invitations (
  id                BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  email             VARCHAR(190)  NOT NULL,
  name              VARCHAR(120)  NULL,
  role              ENUM('admin','finance','teacher') NOT NULL,
  token_hash        CHAR(64)      NOT NULL,            -- SHA-256 az egyszer használható kódról
  invited_by        INT UNSIGNED  NULL,                -- NULL: iskolaregisztráció jóváhagyásakor jött létre
  expires_at        DATETIME      NOT NULL,            -- 72 óra
  accepted_at       DATETIME      NULL,
  accepted_user_id  INT UNSIGNED  NULL,
  revoked_at        DATETIME      NULL,
  attempts          TINYINT UNSIGNED NOT NULL DEFAULT 0,
  created_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_invitation_token (token_hash),
  KEY ix_invitation_inst (institution_id, email),
  CONSTRAINT fk_inv_inst FOREIGN KEY (institution_id) REFERENCES institutions(id),
  CONSTRAINT fk_inv_by   FOREIGN KEY (invited_by) REFERENCES users(id),
  CONSTRAINT fk_inv_user FOREIGN KEY (accepted_user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- Iskolák önregisztrációja (a desktop belépő ablakán egyetlen űrlap küldi be).
-- Lépések e-mailben: kapcsolattartó megerősítő linkje → iskola hivatalos címének jóváhagyása
-- → sysadmin jóváhagyása → intézmény + első admin meghívója létrejön.
CREATE TABLE institution_registrations (
  id                    BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  om_code               VARCHAR(20)   NOT NULL,
  name                  VARCHAR(200)  NOT NULL,
  short_name            VARCHAR(60)   NOT NULL,
  address               VARCHAR(255)  NOT NULL,
  official_email        VARCHAR(190)  NOT NULL,        -- az iskola hivatalos címe (KIR alapján ellenőrizve)
  contact_name          VARCHAR(120)  NOT NULL,
  contact_position      VARCHAR(80)   NOT NULL,        -- pl. gazdasági vezető
  contact_email         VARCHAR(190)  NOT NULL,
  contact_phone         VARCHAR(30)   NULL,
  status                ENUM('email_pending','school_pending','review','approved','rejected','expired')
                          NOT NULL DEFAULT 'email_pending',
  contact_token_hash    CHAR(64)      NULL,            -- megerősítő link a kapcsolattartónak
  contact_verified_at   DATETIME      NULL,
  school_token_hash     CHAR(64)      NULL,            -- link az iskola hivatalos címére
  school_confirmed_at   DATETIME      NULL,
  attempts              TINYINT UNSIGNED NOT NULL DEFAULT 0,
  reviewed_by           INT UNSIGNED  NULL,            -- sysadmin
  reviewed_at           DATETIME      NULL,
  reject_reason         VARCHAR(255)  NULL,
  institution_id        INT UNSIGNED  NULL,            -- jóváhagyás után a létrejött intézmény
  terms_accepted_at     DATETIME      NOT NULL,
  client_ip             VARCHAR(45)   NULL,            -- rate limit és napló
  expires_at            DATETIME      NOT NULL,        -- 14 nap
  created_at            DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at            DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  KEY ix_reg_om (om_code, status),
  KEY ix_reg_status (status, created_at),
  CONSTRAINT fk_reg_reviewer FOREIGN KEY (reviewed_by) REFERENCES users(id),
  CONSTRAINT fk_reg_inst     FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2. Tanévek, osztályok, diákok, szülők
-- ---------------------------------------------------------------------

CREATE TABLE school_years (
  id            SMALLINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  title         VARCHAR(20)   NOT NULL,              -- pl. 2026/27
  start_date    DATE          NOT NULL,
  end_date      DATE          NOT NULL,
  is_active     BOOLEAN       NOT NULL DEFAULT FALSE,
  -- segédoszlop: intézményenként legfeljebb EGY aktív tanév lehet
  active_institution_id INT UNSIGNED AS (IF(is_active, institution_id, NULL)) STORED,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_school_year_title (institution_id, title),
  UNIQUE KEY uq_school_year_active (active_institution_id),
  CONSTRAINT ck_school_year_dates CHECK (end_date > start_date),
  CONSTRAINT fk_sy_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE classes (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  school_year_id  SMALLINT UNSIGNED NOT NULL,
  name            VARCHAR(20)   NOT NULL,            -- pl. 9.A, 1/9.E, 12.AH
  grade           TINYINT UNSIGNED NOT NULL,         -- évfolyam: 9..13
  version         INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_class_year_name (school_year_id, name),
  KEY ix_class_grade (school_year_id, grade),
  CONSTRAINT fk_class_year FOREIGN KEY (school_year_id) REFERENCES school_years(id)
) ENGINE=InnoDB;

CREATE TABLE class_teachers (
  class_id      INT UNSIGNED  NOT NULL,
  user_id       INT UNSIGNED  NOT NULL,              -- teacher szerepkörű felhasználó
  role          ENUM('head','deputy') NOT NULL,      -- osztályfőnök / helyettes
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (class_id, user_id),
  KEY ix_classteacher_user (user_id),
  CONSTRAINT fk_ct_class FOREIGN KEY (class_id) REFERENCES classes(id) ON DELETE CASCADE,
  CONSTRAINT fk_ct_user  FOREIGN KEY (user_id)  REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE students (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  user_id         INT UNSIGNED  NULL,                -- diák fiók (app)
  class_id        INT UNSIGNED  NULL,                -- aktuális osztály
  name            VARCHAR(120)  NOT NULL,
  om_id           CHAR(11)      NULL,                -- oktatási azonosító (diák app és API-válaszok nem mutatják)
  public_code     CHAR(8)       NOT NULL,            -- belső diákkód: utalási közlemény, a diák app ezt mutatja
  school_email    VARCHAR(190)  NULL,
  qr_token        CHAR(32)      NOT NULL,            -- pénztári gyors azonosítás
  archived        BOOLEAN       NOT NULL DEFAULT FALSE,
  archived_reason VARCHAR(255)  NULL,
  archived_at     DATETIME      NULL,
  version         INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_student_om (institution_id, om_id),
  UNIQUE KEY uq_student_qr (qr_token),
  UNIQUE KEY uq_student_code (public_code),
  UNIQUE KEY uq_student_user (user_id),
  KEY ix_student_class (class_id, archived),
  KEY ix_student_name (name),
  CONSTRAINT fk_student_user  FOREIGN KEY (user_id)  REFERENCES users(id) ON DELETE SET NULL,
  CONSTRAINT fk_student_class FOREIGN KEY (class_id) REFERENCES classes(id),
  CONSTRAINT fk_student_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE parents (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  user_id       INT UNSIGNED  NULL,                  -- szülői fiók (Extra)
  name          VARCHAR(120)  NOT NULL,
  email         VARCHAR(190)  NULL,
  phone         VARCHAR(30)   NULL,
  version       INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_parent_user (user_id),
  CONSTRAINT fk_parent_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL,
  CONSTRAINT fk_parent_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE parent_student (
  parent_id     INT UNSIGNED  NOT NULL,
  student_id    INT UNSIGNED  NOT NULL,
  relation      ENUM('mother','father','guardian','other') NOT NULL DEFAULT 'guardian',
  PRIMARY KEY (parent_id, student_id),
  KEY ix_ps_student (student_id),
  CONSTRAINT fk_ps_parent  FOREIGN KEY (parent_id)  REFERENCES parents(id)  ON DELETE CASCADE,
  CONSTRAINT fk_ps_student FOREIGN KEY (student_id) REFERENCES students(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE class_history (
  id              BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  student_id      INT UNSIGNED  NOT NULL,
  class_id        INT UNSIGNED  NOT NULL,
  school_year_id  SMALLINT UNSIGNED NOT NULL,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_history (student_id, school_year_id),
  CONSTRAINT fk_hist_student FOREIGN KEY (student_id)     REFERENCES students(id),
  CONSTRAINT fk_hist_class   FOREIGN KEY (class_id)       REFERENCES classes(id),
  CONSTRAINT fk_hist_year    FOREIGN KEY (school_year_id) REFERENCES school_years(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3. Kategóriák, tárgyak (katalógus)
-- ---------------------------------------------------------------------

CREATE TABLE categories (
  id            SMALLINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  name          VARCHAR(80)   NOT NULL,
  type          ENUM('income','expense') NOT NULL,
  color         CHAR(7)       NULL,                  -- #RRGGBB
  active        BOOLEAN       NOT NULL DEFAULT TRUE,
  UNIQUE KEY uq_category (institution_id, type, name),
  CONSTRAINT fk_cat_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE products (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  name            VARCHAR(120)  NOT NULL,            -- póló, nyakkendő, szekrénykulcs …
  category_id     SMALLINT UNSIGNED NULL,
  base_price      DECIMAL(10,2) NOT NULL DEFAULT 0,
  has_variants    BOOLEAN       NOT NULL DEFAULT FALSE,
  variant_label   VARCHAR(40)   NULL,                -- pl. "Méret", "Szín"
  stock           INT           NULL,                -- NULL = nincs készletkövetés
  returnable      BOOLEAN       NOT NULL DEFAULT FALSE,
  deposit         DECIMAL(10,2) NOT NULL DEFAULT 0,  -- kaució
  lost_fee        DECIMAL(10,2) NULL,                -- elveszett tárgy díja
  active          BOOLEAN       NOT NULL DEFAULT TRUE,
  version         INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  KEY ix_product_active (active),
  CONSTRAINT fk_product_cat FOREIGN KEY (category_id) REFERENCES categories(id),
  CONSTRAINT ck_product_price CHECK (base_price >= 0 AND deposit >= 0),
  CONSTRAINT fk_product_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE product_variants (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  product_id    INT UNSIGNED  NOT NULL,
  name          VARCHAR(40)   NOT NULL,              -- S, M, L … / piros / 120 cm
  price_diff    DECIMAL(10,2) NOT NULL DEFAULT 0,
  stock         INT           NULL,
  sort_order    SMALLINT      NOT NULL DEFAULT 0,
  active        BOOLEAN       NOT NULL DEFAULT TRUE,
  version       INT UNSIGNED  NOT NULL DEFAULT 1,
  UNIQUE KEY uq_variant (product_id, name),
  CONSTRAINT fk_variant_product FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4. Kérelmek
-- ---------------------------------------------------------------------

CREATE TABLE requests (
  id                   INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  school_year_id       SMALLINT UNSIGNED NOT NULL,
  type                 ENUM('payment','order','deposit') NOT NULL,
  title                VARCHAR(160)  NOT NULL,
  description          TEXT          NULL,
  category_id          SMALLINT UNSIGNED NULL,
  amount               DECIMAL(10,2) NULL,            -- fizetési kérelemnél fix összeg
  due_date             DATE          NULL,
  signup_required      BOOLEAN       NOT NULL DEFAULT FALSE,
  teacher_can_collect  BOOLEAN       NOT NULL DEFAULT TRUE,
  payment_reference    VARCHAR(60)   NULL,            -- utalási közlemény minta, pl. OP-{requestId}-{studentCode}
  state                ENUM('draft','proposed','scheduled','open','closed','completed','cancelled','rejected')
                       NOT NULL DEFAULT 'draft',
  publish_at           DATETIME      NULL,
  published_at         DATETIME      NULL,
  closed_at            DATETIME      NULL,
  cancel_reason        VARCHAR(255)  NULL,
  proposed_by          INT UNSIGNED  NULL,            -- ofő javaslata
  created_by           INT UNSIGNED  NOT NULL,
  version              INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at           DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at           DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  KEY ix_request_state (state, due_date),
  KEY ix_request_year (school_year_id, type),
  CONSTRAINT fk_req_year     FOREIGN KEY (school_year_id) REFERENCES school_years(id),
  CONSTRAINT fk_req_category FOREIGN KEY (category_id)    REFERENCES categories(id),
  CONSTRAINT fk_req_proposer FOREIGN KEY (proposed_by)    REFERENCES users(id),
  CONSTRAINT fk_req_creator  FOREIGN KEY (created_by)     REFERENCES users(id),
  CONSTRAINT ck_req_amount CHECK (amount IS NULL OR amount >= 0)
) ENGINE=InnoDB;

-- Kikre vonatkozik: osztály, évfolyam vagy egyes diák
CREATE TABLE request_targets (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id    INT UNSIGNED  NOT NULL,
  target_kind   ENUM('class','grade','student') NOT NULL,
  target_id     INT UNSIGNED  NOT NULL,              -- class.id / évfolyam száma / student.id
  UNIQUE KEY uq_target (request_id, target_kind, target_id),
  CONSTRAINT fk_target_req FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Részletfizetési terv (pl. 3 × 10 000 Ft saját határidővel)
CREATE TABLE request_installments (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id    INT UNSIGNED  NOT NULL,
  seq           TINYINT UNSIGNED NOT NULL,
  amount        DECIMAL(10,2) NOT NULL,
  due_date      DATE          NOT NULL,
  UNIQUE KEY uq_installment (request_id, seq),
  CONSTRAINT fk_inst_req FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE,
  CONSTRAINT ck_inst_amount CHECK (amount > 0)
) ENGINE=InnoDB;

-- Rendelési / kauciós kérelem választható tárgyai
CREATE TABLE request_items (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id    INT UNSIGNED  NOT NULL,
  product_id    INT UNSIGNED  NOT NULL,
  price         DECIMAL(10,2) NOT NULL,              -- a kérelemben érvényes egységár
  max_qty       SMALLINT UNSIGNED NOT NULL DEFAULT 1,
  required      BOOLEAN       NOT NULL DEFAULT FALSE,
  sort_order    SMALLINT      NOT NULL DEFAULT 0,
  UNIQUE KEY uq_req_item (request_id, product_id),
  CONSTRAINT fk_ri_req     FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE,
  CONSTRAINT fk_ri_product FOREIGN KEY (product_id) REFERENCES products(id),
  CONSTRAINT ck_ri CHECK (price >= 0 AND max_qty >= 1)
) ENGINE=InnoDB;

-- Mely változatok engedélyezettek a kérelemben (üres = mind)
CREATE TABLE request_item_variants (
  request_item_id  INT UNSIGNED NOT NULL,
  variant_id       INT UNSIGNED NOT NULL,
  PRIMARY KEY (request_item_id, variant_id),
  CONSTRAINT fk_riv_item    FOREIGN KEY (request_item_id) REFERENCES request_items(id) ON DELETE CASCADE,
  CONSTRAINT fk_riv_variant FOREIGN KEY (variant_id)      REFERENCES product_variants(id)
) ENGINE=InnoDB;

CREATE TABLE order_rounds (
  id                 INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id         INT UNSIGNED  NOT NULL,
  type               ENUM('base','extra') NOT NULL,   -- alap / pót
  seq                TINYINT UNSIGNED NOT NULL DEFAULT 1,
  deadline           DATETIME      NOT NULL,
  surcharge_percent  DECIMAL(5,2)  NOT NULL DEFAULT 0,
  state              ENUM('open','closed','ordered','received') NOT NULL DEFAULT 'open',
  created_at         DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_round (request_id, seq),
  CONSTRAINT fk_round_req FOREIGN KEY (request_id) REFERENCES requests(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Pótkör saját célcsoportja (ha üres: a kérelem célcsoportja)
CREATE TABLE order_round_targets (
  round_id      INT UNSIGNED  NOT NULL,
  target_kind   ENUM('class','grade','student') NOT NULL,
  target_id     INT UNSIGNED  NOT NULL,
  PRIMARY KEY (round_id, target_kind, target_id),
  CONSTRAINT fk_rt_round FOREIGN KEY (round_id) REFERENCES order_rounds(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5. Rendelések, jelentkezések, kötelezettségek
-- ---------------------------------------------------------------------

CREATE TABLE orders (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id      INT UNSIGNED  NOT NULL,
  round_id        INT UNSIGNED  NOT NULL,
  student_id      INT UNSIGNED  NOT NULL,
  state           ENUM('submitted','approved','rejected','cancelled') NOT NULL DEFAULT 'submitted',
  submitted_via   ENUM('student_app','web','desktop') NOT NULL,
  submitted_by    INT UNSIGNED  NOT NULL,
  approved_by     INT UNSIGNED  NULL,
  approved_at     DATETIME      NULL,
  version         INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_order (round_id, student_id),
  KEY ix_order_req_state (request_id, state),
  KEY ix_order_student (student_id),
  CONSTRAINT fk_order_req      FOREIGN KEY (request_id)   REFERENCES requests(id),
  CONSTRAINT fk_order_round    FOREIGN KEY (round_id)     REFERENCES order_rounds(id),
  CONSTRAINT fk_order_student  FOREIGN KEY (student_id)   REFERENCES students(id),
  CONSTRAINT fk_order_by       FOREIGN KEY (submitted_by) REFERENCES users(id),
  CONSTRAINT fk_order_approver FOREIGN KEY (approved_by)  REFERENCES users(id)
) ENGINE=InnoDB;

-- Rendelési sor: egy tárgy egy változatából qty darab; a tárgy állapota (kiosztva, aláírva …) soronként követett.
-- Visszaadandó tárgynál (pl. szekrénykulcs) qty = 1 és serial_no = a kulcs száma.
CREATE TABLE order_lines (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  order_id        INT UNSIGNED  NOT NULL,
  request_item_id INT UNSIGNED  NOT NULL,
  product_id      INT UNSIGNED  NOT NULL,
  variant_id      INT UNSIGNED  NULL,
  qty             SMALLINT UNSIGNED NOT NULL,
  unit_price      DECIMAL(10,2) NOT NULL,             -- pótkör felárral együtt
  item_status     ENUM('ordered','approved','supplier_ordered','received','with_teacher',
                       'distributed','signed','disputed','returned','lost')
                  NOT NULL DEFAULT 'ordered',
  serial_no       VARCHAR(40)   NULL,                 -- pl. szekrénykulcs száma
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  KEY ix_ol_order (order_id),
  KEY ix_ol_product (product_id, variant_id, item_status),
  CONSTRAINT fk_ol_order   FOREIGN KEY (order_id)        REFERENCES orders(id) ON DELETE CASCADE,
  CONSTRAINT fk_ol_ritem   FOREIGN KEY (request_item_id) REFERENCES request_items(id),
  CONSTRAINT fk_ol_product FOREIGN KEY (product_id)      REFERENCES products(id),
  CONSTRAINT fk_ol_variant FOREIGN KEY (variant_id)      REFERENCES product_variants(id),
  CONSTRAINT ck_ol CHECK (qty >= 1 AND unit_price >= 0)
) ENGINE=InnoDB;

CREATE TABLE signups (
  request_id    INT UNSIGNED  NOT NULL,
  student_id    INT UNSIGNED  NOT NULL,
  going         BOOLEAN       NOT NULL,
  submitted_via ENUM('student_app','web','desktop') NOT NULL,
  submitted_by  INT UNSIGNED  NOT NULL,
  updated_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (request_id, student_id),
  CONSTRAINT fk_signup_req     FOREIGN KEY (request_id)   REFERENCES requests(id),
  CONSTRAINT fk_signup_student FOREIGN KEY (student_id)   REFERENCES students(id),
  CONSTRAINT fk_signup_by      FOREIGN KEY (submitted_by) REFERENCES users(id)
) ENGINE=InnoDB;

-- Diák tartozása egy kérelemre. A paid / with_teacher mezőket a backend
-- tranzakcióban tartja naprakészen (gyors listázás és szűrés miatt).
CREATE TABLE obligations (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id      INT UNSIGNED  NOT NULL,
  student_id      INT UNSIGNED  NOT NULL,
  order_id        INT UNSIGNED  NULL,
  due_amount      DECIMAL(10,2) NOT NULL,
  discount        DECIMAL(10,2) NOT NULL DEFAULT 0,
  discount_reason VARCHAR(255)  NULL,
  paid_amount     DECIMAL(10,2) NOT NULL DEFAULT 0,
  with_teacher    DECIMAL(10,2) NOT NULL DEFAULT 0,   -- ofő beszedte, még nincs leadva
  status          ENUM('open','with_teacher','partial','paid','overpaid','waived','cancelled')
                  NOT NULL DEFAULT 'open',
  waived_reason   VARCHAR(255)  NULL,
  due_date        DATE          NULL,
  version         INT UNSIGNED  NOT NULL DEFAULT 1,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_obligation (request_id, student_id),
  KEY ix_obl_student_status (student_id, status),
  KEY ix_obl_status_due (status, due_date),
  CONSTRAINT fk_obl_req     FOREIGN KEY (request_id) REFERENCES requests(id),
  CONSTRAINT fk_obl_student FOREIGN KEY (student_id) REFERENCES students(id),
  CONSTRAINT fk_obl_order   FOREIGN KEY (order_id)   REFERENCES orders(id),
  CONSTRAINT ck_obl CHECK (due_amount >= 0 AND discount >= 0 AND paid_amount >= 0 AND with_teacher >= 0)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6. Pénz útja: beszedés (ofő) → leadás → befizetés
-- ---------------------------------------------------------------------

CREATE TABLE cash_handovers (
  id                 INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  teacher_id         INT UNSIGNED  NOT NULL,
  class_id           INT UNSIGNED  NULL,
  expected_total     DECIMAL(10,2) NOT NULL,
  counted_amount     DECIMAL(10,2) NULL,
  difference_reason  VARCHAR(255)  NULL,
  note               VARCHAR(255)  NULL,
  status             ENUM('submitted','accepted','accepted_with_difference','rejected')
                     NOT NULL DEFAULT 'submitted',
  submitted_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  accepted_by        INT UNSIGNED  NULL,
  accepted_at        DATETIME      NULL,
  reject_reason      VARCHAR(255)  NULL,
  protocol_pdf_path  VARCHAR(255)  NULL,
  version            INT UNSIGNED  NOT NULL DEFAULT 1,
  KEY ix_ch_status (status, submitted_at),
  KEY ix_ch_teacher (teacher_id, status),
  CONSTRAINT fk_ch_teacher  FOREIGN KEY (teacher_id)  REFERENCES users(id),
  CONSTRAINT fk_ch_class    FOREIGN KEY (class_id)    REFERENCES classes(id),
  CONSTRAINT fk_ch_accepter FOREIGN KEY (accepted_by) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE collections (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  obligation_id   INT UNSIGNED  NOT NULL,
  student_id      INT UNSIGNED  NOT NULL,
  teacher_id      INT UNSIGNED  NOT NULL,
  amount          DECIMAL(10,2) NOT NULL,
  note            VARCHAR(255)  NULL,
  collected_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  handover_id     INT UNSIGNED  NULL,                 -- NULL = még az ofőnél
  excluded        BOOLEAN       NOT NULL DEFAULT FALSE, -- leadáskor a pénzügyes kivette
  deleted_at      DATETIME      NULL,                 -- visszavonás (csak leadás előtt)
  delete_reason   VARCHAR(255)  NULL,
  KEY ix_coll_teacher_open (teacher_id, handover_id, deleted_at),
  KEY ix_coll_obligation (obligation_id),
  CONSTRAINT fk_coll_obl      FOREIGN KEY (obligation_id) REFERENCES obligations(id),
  CONSTRAINT fk_coll_student  FOREIGN KEY (student_id)    REFERENCES students(id),
  CONSTRAINT fk_coll_teacher  FOREIGN KEY (teacher_id)    REFERENCES users(id),
  CONSTRAINT fk_coll_handover FOREIGN KEY (handover_id)   REFERENCES cash_handovers(id),
  CONSTRAINT ck_coll_amount CHECK (amount > 0)
) ENGINE=InnoDB;

-- Bizonylatszámok tanévenként folytonosan (pl. 2026/000412)
CREATE TABLE receipt_sequences (
  institution_id INT UNSIGNED NOT NULL,
  year_prefix   CHAR(4)       NOT NULL,              -- '2026'
  last_no       INT UNSIGNED  NOT NULL DEFAULT 0,
  PRIMARY KEY (institution_id, year_prefix),
  CONSTRAINT fk_rs_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE payments (
  id                INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  receipt_no        VARCHAR(20)   NOT NULL,           -- 2026/000412
  student_id        INT UNSIGNED  NULL,               -- NULL: nem diáktól (adomány stb.)
  payer_name        VARCHAR(120)  NULL,
  total             DECIMAL(10,2) NOT NULL,
  source            ENUM('desk','handover','bank','online') NOT NULL,
  cash_received     DECIMAL(10,2) NULL,               -- pénztárban kapott készpénz; visszajáró = cash_received - kp rész
  cash_handover_id  INT UNSIGNED  NULL,
  note              VARCHAR(255)  NULL,
  paid_at           DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  recorded_by       INT UNSIGNED  NOT NULL,
  voided            BOOLEAN       NOT NULL DEFAULT FALSE,
  void_reason       VARCHAR(255)  NULL,
  voided_by         INT UNSIGNED  NULL,
  voided_at         DATETIME      NULL,
  void_receipt_no   VARCHAR(20)   NULL,
  created_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_receipt (institution_id, receipt_no),
  KEY ix_pay_student (student_id, paid_at),
  KEY ix_pay_date (paid_at, source),
  CONSTRAINT fk_pay_student  FOREIGN KEY (student_id)       REFERENCES students(id),
  CONSTRAINT fk_pay_handover FOREIGN KEY (cash_handover_id) REFERENCES cash_handovers(id),
  CONSTRAINT fk_pay_recorder FOREIGN KEY (recorded_by)      REFERENCES users(id),
  CONSTRAINT fk_pay_voider   FOREIGN KEY (voided_by)        REFERENCES users(id),
  CONSTRAINT ck_pay_total CHECK (total > 0),
  CONSTRAINT fk_pay_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

-- Vegyes fizetés: egy befizetés több módból (kp + utalás)
CREATE TABLE payment_parts (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  payment_id    INT UNSIGNED  NOT NULL,
  method        ENUM('cash','transfer','card','online') NOT NULL,
  amount        DECIMAL(10,2) NOT NULL,
  KEY ix_pp_payment (payment_id),
  KEY ix_pp_method (method),
  CONSTRAINT fk_pp_payment FOREIGN KEY (payment_id) REFERENCES payments(id),
  CONSTRAINT ck_pp_amount CHECK (amount > 0)
) ENGINE=InnoDB;

-- Felosztás: egy befizetés több kötelezettségre
CREATE TABLE payment_allocations (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  payment_id      INT UNSIGNED  NOT NULL,
  obligation_id   INT UNSIGNED  NOT NULL,
  collection_id   INT UNSIGNED  NULL,                 -- ha leadásból jött
  amount          DECIMAL(10,2) NOT NULL,
  KEY ix_pa_payment (payment_id),
  KEY ix_pa_obligation (obligation_id),
  CONSTRAINT fk_pa_payment    FOREIGN KEY (payment_id)    REFERENCES payments(id),
  CONSTRAINT fk_pa_obligation FOREIGN KEY (obligation_id) REFERENCES obligations(id),
  CONSTRAINT fk_pa_collection FOREIGN KEY (collection_id) REFERENCES collections(id),
  CONSTRAINT ck_pa_amount CHECK (amount > 0)
) ENGINE=InnoDB;

CREATE TABLE refunds (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  receipt_no      VARCHAR(20)   NOT NULL,
  payment_id      INT UNSIGNED  NULL,
  obligation_id   INT UNSIGNED  NULL,
  student_id      INT UNSIGNED  NULL,
  amount          DECIMAL(10,2) NOT NULL,
  method          ENUM('cash','transfer') NOT NULL,
  reason          ENUM('overpaid','cancelled_request','deposit_return','other') NOT NULL,
  note            VARCHAR(255)  NULL,
  refunded_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  recorded_by     INT UNSIGNED  NOT NULL,
  UNIQUE KEY uq_refund_receipt (institution_id, receipt_no),
  CONSTRAINT fk_ref_payment    FOREIGN KEY (payment_id)    REFERENCES payments(id),
  CONSTRAINT fk_ref_obligation FOREIGN KEY (obligation_id) REFERENCES obligations(id),
  CONSTRAINT fk_ref_student    FOREIGN KEY (student_id)    REFERENCES students(id),
  CONSTRAINT fk_ref_recorder   FOREIGN KEY (recorded_by)   REFERENCES users(id),
  CONSTRAINT ck_ref_amount CHECK (amount > 0),
  CONSTRAINT fk_ref_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 7. Bank
-- ---------------------------------------------------------------------

CREATE TABLE bank_imports (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  file_name     VARCHAR(255)  NOT NULL,
  bank_format   VARCHAR(40)   NOT NULL,              -- pl. otp, kh, mbh
  row_count     INT UNSIGNED  NOT NULL DEFAULT 0,
  imported_by   INT UNSIGNED  NOT NULL,
  imported_at   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_bi_user FOREIGN KEY (imported_by) REFERENCES users(id),
  CONSTRAINT fk_bi_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE bank_transactions (
  id                      INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  import_id               INT UNSIGNED  NOT NULL,
  booked_at               DATE          NOT NULL,
  amount                  DECIMAL(10,2) NOT NULL,
  sender_name             VARCHAR(160)  NULL,
  sender_account          VARCHAR(40)   NULL,
  reference               VARCHAR(255)  NULL,       -- közlemény
  bank_tx_id              VARCHAR(80)   NULL,       -- bank saját azonosítója (duplikáció ellen)
  status                  ENUM('unmatched','suggested','matched','ignored') NOT NULL DEFAULT 'unmatched',
  suggested_student_id    INT UNSIGNED  NULL,
  suggested_obligation_id INT UNSIGNED  NULL,
  suggestion_confidence   TINYINT UNSIGNED NULL,     -- 0..100
  payment_id              INT UNSIGNED  NULL,
  ignore_reason           VARCHAR(255)  NULL,
  matched_by              INT UNSIGNED  NULL,
  matched_at              DATETIME      NULL,
  UNIQUE KEY uq_bank_tx (bank_tx_id),
  KEY ix_bt_status (status, booked_at),
  CONSTRAINT fk_bt_import  FOREIGN KEY (import_id)               REFERENCES bank_imports(id),
  CONSTRAINT fk_bt_sstud   FOREIGN KEY (suggested_student_id)    REFERENCES students(id),
  CONSTRAINT fk_bt_sobl    FOREIGN KEY (suggested_obligation_id) REFERENCES obligations(id),
  CONSTRAINT fk_bt_payment FOREIGN KEY (payment_id)              REFERENCES payments(id),
  CONSTRAINT fk_bt_matcher FOREIGN KEY (matched_by)              REFERENCES users(id)
) ENGINE=InnoDB;

-- Diák / személy CSV importok naplója (Diákok és osztályok → CSV import)
CREATE TABLE student_imports (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id  INT UNSIGNED  NOT NULL,
  school_year_id  SMALLINT UNSIGNED NOT NULL,
  file_name       VARCHAR(255)  NOT NULL,
  row_count       INT UNSIGNED  NOT NULL DEFAULT 0,
  created_count   INT UNSIGNED  NOT NULL DEFAULT 0,
  updated_count   INT UNSIGNED  NOT NULL DEFAULT 0,
  error_count     INT UNSIGNED  NOT NULL DEFAULT 0,
  errors          JSON          NULL,                -- [{"row":12,"message":"Hiányzó OM-azonosító"}]
  imported_by     INT UNSIGNED  NOT NULL,
  imported_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_si_inst FOREIGN KEY (institution_id) REFERENCES institutions(id),
  CONSTRAINT fk_si_year FOREIGN KEY (school_year_id) REFERENCES school_years(id),
  CONSTRAINT fk_si_user FOREIGN KEY (imported_by)    REFERENCES users(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 8. Tárgyak útja: beszállító → pénzügyes → ofő → diák (→ vissza)
-- ---------------------------------------------------------------------

CREATE TABLE supplier_orders (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  round_id      INT UNSIGNED  NOT NULL,
  supplier      VARCHAR(160)  NOT NULL,
  note          VARCHAR(255)  NULL,
  status        ENUM('ordered','partially_received','received') NOT NULL DEFAULT 'ordered',
  ordered_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  received_at   DATETIME      NULL,
  created_by    INT UNSIGNED  NOT NULL,
  CONSTRAINT fk_so_round FOREIGN KEY (round_id)   REFERENCES order_rounds(id),
  CONSTRAINT fk_so_user  FOREIGN KEY (created_by) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE supplier_order_lines (
  id                 INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  supplier_order_id  INT UNSIGNED  NOT NULL,
  product_id         INT UNSIGNED  NOT NULL,
  variant_id         INT UNSIGNED  NULL,
  qty_ordered        INT UNSIGNED  NOT NULL,
  qty_received       INT UNSIGNED  NOT NULL DEFAULT 0,
  CONSTRAINT fk_sol_so      FOREIGN KEY (supplier_order_id) REFERENCES supplier_orders(id) ON DELETE CASCADE,
  CONSTRAINT fk_sol_product FOREIGN KEY (product_id)        REFERENCES products(id),
  CONSTRAINT fk_sol_variant FOREIGN KEY (variant_id)        REFERENCES product_variants(id)
) ENGINE=InnoDB;

-- Pénzügyes → ofő osztálycsomag
CREATE TABLE item_handovers (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id      INT UNSIGNED  NOT NULL,
  class_id        INT UNSIGNED  NOT NULL,
  from_user_id    INT UNSIGNED  NOT NULL,
  to_teacher_id   INT UNSIGNED  NOT NULL,
  status          ENUM('pending_confirmation','confirmed','confirmed_with_missing') NOT NULL DEFAULT 'pending_confirmation',
  sent_at         DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  confirmed_at    DATETIME      NULL,
  note            VARCHAR(255)  NULL,
  KEY ix_ih_teacher (to_teacher_id, status),
  CONSTRAINT fk_ih_req     FOREIGN KEY (request_id)    REFERENCES requests(id),
  CONSTRAINT fk_ih_class   FOREIGN KEY (class_id)      REFERENCES classes(id),
  CONSTRAINT fk_ih_from    FOREIGN KEY (from_user_id)  REFERENCES users(id),
  CONSTRAINT fk_ih_teacher FOREIGN KEY (to_teacher_id) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE item_handover_lines (
  id                INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  item_handover_id  INT UNSIGNED  NOT NULL,
  order_line_id     INT UNSIGNED  NOT NULL,
  qty               SMALLINT UNSIGNED NOT NULL,
  missing_qty       SMALLINT UNSIGNED NOT NULL DEFAULT 0,
  missing_note      VARCHAR(255)  NULL,
  UNIQUE KEY uq_ihl (item_handover_id, order_line_id),
  CONSTRAINT fk_ihl_ih   FOREIGN KEY (item_handover_id) REFERENCES item_handovers(id) ON DELETE CASCADE,
  CONSTRAINT fk_ihl_line FOREIGN KEY (order_line_id)    REFERENCES order_lines(id)
) ENGINE=InnoDB;

-- Ofő (vagy pénzügyes) → diák kiosztás
CREATE TABLE distributions (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  student_id      INT UNSIGNED  NOT NULL,
  given_by        INT UNSIGNED  NOT NULL,
  given_at        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  unpaid_warning  BOOLEAN       NOT NULL DEFAULT FALSE, -- kifizetetlenül adták ki (force)
  status          ENUM('awaiting_signature','signed','disputed','cancelled') NOT NULL DEFAULT 'awaiting_signature',
  cancel_reason   VARCHAR(255)  NULL,
  KEY ix_dist_student (student_id, status),
  CONSTRAINT fk_dist_student FOREIGN KEY (student_id) REFERENCES students(id),
  CONSTRAINT fk_dist_giver   FOREIGN KEY (given_by)   REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE distribution_lines (
  distribution_id  INT UNSIGNED NOT NULL,
  order_line_id    INT UNSIGNED NOT NULL,
  PRIMARY KEY (distribution_id, order_line_id),
  CONSTRAINT fk_dl_dist FOREIGN KEY (distribution_id) REFERENCES distributions(id) ON DELETE CASCADE,
  CONSTRAINT fk_dl_line FOREIGN KEY (order_line_id)   REFERENCES order_lines(id)
) ENGINE=InnoDB;

CREATE TABLE signatures (
  id               INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  distribution_id  INT UNSIGNED  NOT NULL,
  student_id       INT UNSIGNED  NOT NULL,
  method           ENUM('student_app','teacher_device','paper_scan') NOT NULL,
  file_path        VARCHAR(255)  NOT NULL,            -- PNG vagy szkennelt PDF
  signed_at        DATETIME      NOT NULL,
  received_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_sig_dist (distribution_id),
  CONSTRAINT fk_sig_dist    FOREIGN KEY (distribution_id) REFERENCES distributions(id),
  CONSTRAINT fk_sig_student FOREIGN KEY (student_id)      REFERENCES students(id)
) ENGINE=InnoDB;

CREATE TABLE disputes (
  id               INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  distribution_id  INT UNSIGNED  NOT NULL,
  student_id       INT UNSIGNED  NOT NULL,
  reason           VARCHAR(255)  NOT NULL,
  status           ENUM('open','resolved') NOT NULL DEFAULT 'open',
  resolution       ENUM('item_given','not_given_redistribute','other') NULL,
  resolution_note  VARCHAR(255)  NULL,
  resolved_by      INT UNSIGNED  NULL,
  created_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  resolved_at      DATETIME      NULL,
  KEY ix_disp_status (status),
  CONSTRAINT fk_disp_dist     FOREIGN KEY (distribution_id) REFERENCES distributions(id),
  CONSTRAINT fk_disp_student  FOREIGN KEY (student_id)      REFERENCES students(id),
  CONSTRAINT fk_disp_resolver FOREIGN KEY (resolved_by)     REFERENCES users(id)
) ENGINE=InnoDB;

-- Kauciós tárgy visszavétele
CREATE TABLE item_returns (
  id                INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  order_line_id     INT UNSIGNED  NOT NULL,
  student_id        INT UNSIGNED  NOT NULL,
  item_condition    ENUM('ok','damaged','lost') NOT NULL,
  deposit_action    ENUM('refund','keep','charge') NOT NULL,
  refund_id         INT UNSIGNED  NULL,
  charge_obligation_id INT UNSIGNED NULL,             -- kártérítési kötelezettség
  received_by       INT UNSIGNED  NOT NULL,
  returned_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_return_line (order_line_id),
  CONSTRAINT fk_ret_line    FOREIGN KEY (order_line_id)        REFERENCES order_lines(id),
  CONSTRAINT fk_ret_student FOREIGN KEY (student_id)           REFERENCES students(id),
  CONSTRAINT fk_ret_refund  FOREIGN KEY (refund_id)            REFERENCES refunds(id),
  CONSTRAINT fk_ret_obl     FOREIGN KEY (charge_obligation_id) REFERENCES obligations(id),
  CONSTRAINT fk_ret_user    FOREIGN KEY (received_by)          REFERENCES users(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 9. Kiadások, limitek, pénztár
-- ---------------------------------------------------------------------

CREATE TABLE expenses (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  category_id   SMALLINT UNSIGNED NOT NULL,
  request_id    INT UNSIGNED  NULL,
  supplier_order_id INT UNSIGNED NULL,
  amount        DECIMAL(10,2) NOT NULL,
  method        ENUM('cash','transfer','card') NOT NULL,
  spent_at      DATE          NOT NULL,
  description   VARCHAR(255)  NOT NULL,
  recorded_by   INT UNSIGNED  NOT NULL,
  voided        BOOLEAN       NOT NULL DEFAULT FALSE,
  void_reason   VARCHAR(255)  NULL,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_exp_date (spent_at, category_id),
  CONSTRAINT fk_exp_cat  FOREIGN KEY (category_id)       REFERENCES categories(id),
  CONSTRAINT fk_exp_req  FOREIGN KEY (request_id)        REFERENCES requests(id),
  CONSTRAINT fk_exp_so   FOREIGN KEY (supplier_order_id) REFERENCES supplier_orders(id),
  CONSTRAINT fk_exp_user FOREIGN KEY (recorded_by)       REFERENCES users(id),
  CONSTRAINT ck_exp_amount CHECK (amount > 0),
  CONSTRAINT fk_exp_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE expense_attachments (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  expense_id    INT UNSIGNED  NOT NULL,
  file_name     VARCHAR(255)  NOT NULL,
  file_path     VARCHAR(255)  NOT NULL,
  mime_type     VARCHAR(80)   NOT NULL,
  size_bytes    INT UNSIGNED  NOT NULL,
  uploaded_at   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_att_exp FOREIGN KEY (expense_id) REFERENCES expenses(id),
  CONSTRAINT ck_att_size CHECK (size_bytes <= 5242880)
) ENGINE=InnoDB;

CREATE TABLE spending_limits (
  id             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  month          CHAR(7)       NOT NULL,              -- 2026-12
  category_id    SMALLINT UNSIGNED NULL,              -- NULL = teljes havi keret
  amount         DECIMAL(10,2) NOT NULL,
  warn_percent   TINYINT UNSIGNED NOT NULL DEFAULT 80,
  version        INT UNSIGNED  NOT NULL DEFAULT 1,
  UNIQUE KEY uq_limit (institution_id, month, category_id),
  CONSTRAINT fk_limit_cat FOREIGN KEY (category_id) REFERENCES categories(id),
  CONSTRAINT ck_limit CHECK (amount > 0 AND warn_percent BETWEEN 1 AND 100),
  CONSTRAINT fk_limit_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE cash_closings (
  id                 INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id    INT UNSIGNED  NOT NULL,
  closing_date       DATE          NOT NULL,
  opening_balance    DECIMAL(10,2) NOT NULL,
  cash_in            DECIMAL(10,2) NOT NULL,
  cash_out           DECIMAL(10,2) NOT NULL,
  expected_balance   DECIMAL(10,2) NOT NULL,
  counted_balance    DECIMAL(10,2) NOT NULL,
  difference_reason  VARCHAR(255)  NULL,
  closed_by          INT UNSIGNED  NOT NULL,
  closed_at          DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  protocol_pdf_path  VARCHAR(255)  NULL,
  UNIQUE KEY uq_closing_date (institution_id, closing_date),
  CONSTRAINT fk_close_user FOREIGN KEY (closed_by) REFERENCES users(id),
  CONSTRAINT ck_close_reason CHECK (counted_balance = expected_balance OR difference_reason IS NOT NULL),
  CONSTRAINT fk_close_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 10. Értesítések, emlékeztetők, mentett szűrők
-- ---------------------------------------------------------------------

CREATE TABLE notifications (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  user_id       INT UNSIGNED  NOT NULL,
  type          VARCHAR(40)   NOT NULL,              -- request_published, due_soon, collected, …
  title         VARCHAR(160)  NOT NULL,
  body          VARCHAR(500)  NULL,
  link          VARCHAR(255)  NULL,                  -- pl. /requests/45
  send_push     BOOLEAN       NOT NULL DEFAULT FALSE,
  send_email    BOOLEAN       NOT NULL DEFAULT FALSE,
  emailed_at    DATETIME      NULL,
  read_at       DATETIME      NULL,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_notif_user (user_id, read_at, created_at),
  CONSTRAINT fk_notif_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE push_subscriptions (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  user_id       INT UNSIGNED  NOT NULL,
  endpoint      VARCHAR(500)  NOT NULL,
  p256dh        VARCHAR(255)  NOT NULL,
  auth          VARCHAR(255)  NOT NULL,
  source        ENUM('web','student_app') NOT NULL,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_push_endpoint (endpoint(255)),
  CONSTRAINT fk_push_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE reminders (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  request_id    INT UNSIGNED  NOT NULL,
  sent_by       INT UNSIGNED  NULL,                  -- NULL = automatikus (ütemező)
  audience      ENUM('unpaid','not_ordered','not_signed','selected') NOT NULL,
  class_id      INT UNSIGNED  NULL,
  recipient_count INT UNSIGNED NOT NULL,
  channels      SET('push','email') NOT NULL,
  message       VARCHAR(500)  NULL,
  sent_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_rem_req (request_id, class_id, sent_at),
  CONSTRAINT fk_rem_req   FOREIGN KEY (request_id) REFERENCES requests(id),
  CONSTRAINT fk_rem_user  FOREIGN KEY (sent_by)    REFERENCES users(id),
  CONSTRAINT fk_rem_class FOREIGN KEY (class_id)   REFERENCES classes(id)
) ENGINE=InnoDB;

CREATE TABLE saved_filters (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  user_id       INT UNSIGNED  NOT NULL,
  name          VARCHAR(80)   NOT NULL,
  view_name     VARCHAR(40)   NOT NULL,              -- stats, payments, obligations …
  filters       JSON          NOT NULL,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_filter (user_id, view_name, name),
  CONSTRAINT fk_filter_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 11. Rendszer: napló, beállítások, idempotencia, események, szinkron
-- ---------------------------------------------------------------------

CREATE TABLE audit_log (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  institution_id INT UNSIGNED NULL,
  user_id       INT UNSIGNED  NULL,
  action        VARCHAR(40)   NOT NULL,              -- create, update, void, login …
  entity        VARCHAR(40)   NOT NULL,              -- payments, requests …
  entity_id     VARCHAR(40)   NULL,
  old_values    JSON          NULL,
  new_values    JSON          NULL,
  client        ENUM('desktop','web','student_app','system') NOT NULL,
  ip            VARCHAR(45)   NULL,
  created_at    DATETIME(3)   NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  KEY ix_audit_inst (institution_id, created_at),
  KEY ix_audit_entity (entity, entity_id),
  KEY ix_audit_user (user_id, created_at),
  KEY ix_audit_time (created_at)
) ENGINE=InnoDB;                                     -- szándékosan nincs FK: a napló sosem sérülhet

CREATE TABLE settings (
  institution_id INT UNSIGNED NOT NULL,
  setting_key   VARCHAR(80)   NOT NULL,
  setting_value JSON          NOT NULL,
  updated_by    INT UNSIGNED  NULL,
  updated_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (institution_id, setting_key),
  CONSTRAINT fk_set_inst FOREIGN KEY (institution_id) REFERENCES institutions(id)
) ENGINE=InnoDB;

CREATE TABLE idempotency_keys (
  id_key          CHAR(36)      NOT NULL,
  user_id         INT UNSIGNED  NOT NULL,
  endpoint        VARCHAR(120)  NOT NULL,
  request_hash    CHAR(64)      NOT NULL,
  response_status SMALLINT      NOT NULL,
  response_body   JSON          NOT NULL,
  created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id_key, user_id),
  KEY ix_idem_created (created_at)                   -- 48 óra után törölhető
) ENGINE=InnoDB;

-- Valós idejű események naplója (GET /events?since=…, 24 óra)
CREATE TABLE realtime_events (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  event_type    VARCHAR(40)   NOT NULL,              -- collection.created …
  room          VARCHAR(40)   NOT NULL,              -- finance, class:12
  payload       JSON          NOT NULL,
  created_at    DATETIME(3)   NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  KEY ix_rt_room (room, id),
  KEY ix_rt_time (created_at)
) ENGINE=InnoDB;

CREATE TABLE backups (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  file_path     VARCHAR(255)  NOT NULL,
  size_bytes    BIGINT UNSIGNED NOT NULL,
  kind          ENUM('auto','manual') NOT NULL,
  created_by    INT UNSIGNED  NULL,
  created_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  restored_at   DATETIME      NULL,
  CONSTRAINT fk_backup_user FOREIGN KEY (created_by) REFERENCES users(id)
) ENGINE=InnoDB;

ALTER TABLE institutions
  ADD CONSTRAINT fk_inst_updated_by FOREIGN KEY (updated_by) REFERENCES users(id);

-- ---------------------------------------------------------------------
-- 12. Nézetek a gyakori lekérdezésekhez
-- ---------------------------------------------------------------------

-- Diákonkénti egyenleg (nyitott kérelmekre)
CREATE OR REPLACE VIEW v_student_balance AS
SELECT
  s.id                                     AS student_id,
  s.name                                   AS student_name,
  s.class_id,
  COALESCE(SUM(o.due_amount - o.discount), 0)           AS due_total,
  COALESCE(SUM(o.paid_amount), 0)                       AS paid_total,
  COALESCE(SUM(o.with_teacher), 0)                      AS with_teacher_total,
  COALESCE(SUM(GREATEST(o.due_amount - o.discount - o.paid_amount, 0)), 0) AS remaining_total
FROM students s
LEFT JOIN obligations o
       ON o.student_id = s.id
      AND o.status NOT IN ('waived','cancelled')
WHERE s.archived = FALSE
GROUP BY s.id, s.name, s.class_id;

-- Melyik ofőnél mennyi le nem adott pénz van
CREATE OR REPLACE VIEW v_teacher_cash_on_hand AS
SELECT
  c.teacher_id,
  u.name                    AS teacher_name,
  COUNT(*)                  AS collection_count,
  SUM(c.amount)             AS amount_on_hand,
  MIN(c.collected_at)       AS oldest_collected_at
FROM collections c
JOIN users u ON u.id = c.teacher_id
WHERE c.handover_id IS NULL
  AND c.deleted_at IS NULL
GROUP BY c.teacher_id, u.name;

-- Tárgy × változat darabszám kérelmenként, alap/pót bontásban
CREATE OR REPLACE VIEW v_product_variant_counts AS
SELECT
  ord.request_id,
  st.class_id,
  ol.product_id,
  p.name                    AS product_name,
  ol.variant_id,
  pv.name                   AS variant_name,
  r.type                    AS round_type,
  SUM(ol.qty)               AS qty
FROM order_lines ol
JOIN orders ord           ON ord.id = ol.order_id AND ord.state IN ('submitted','approved')
JOIN order_rounds r       ON r.id = ord.round_id
JOIN students st          ON st.id = ord.student_id
JOIN products p           ON p.id = ol.product_id
LEFT JOIN product_variants pv ON pv.id = ol.variant_id
GROUP BY ord.request_id, st.class_id, ol.product_id, p.name, ol.variant_id, pv.name, r.type;

-- Befolyt összeg fizetési mód szerint (sztornózottak nélkül)
CREATE OR REPLACE VIEW v_payments_by_method AS
SELECT
  p.id               AS payment_id,
  p.student_id,
  st.class_id,
  p.source,
  pp.method,
  pp.amount,
  DATE(p.paid_at)    AS paid_date
FROM payments p
JOIN payment_parts pp ON pp.payment_id = p.id
LEFT JOIN students st ON st.id = p.student_id
WHERE p.voided = FALSE;

-- ---------------------------------------------------------------------
-- 13. Alapadatok
-- ---------------------------------------------------------------------

-- Az intézmény kódját és adatait telepítéskor pontosítani kell.
INSERT INTO institutions (code, name, short_name, foundation_name, account_number) VALUES
  ('000000', 'Budapesti Gazdasági SZC Logisztikai és Kereskedelmi Technikum és Szakképző Iskola',
   'BGSZC LKT', 'Logiker Alapítvány', NULL);

INSERT INTO school_years (institution_id, title, start_date, end_date, is_active) VALUES
  (1, '2026/27', '2026-09-01', '2027-08-31', TRUE);

INSERT INTO classes (school_year_id, name, grade) VALUES
  (1,'1/9.E',9),(1,'9.A',9),(1,'9.B',9),(1,'9.C',9),(1,'9.D',9),
  (1,'10.A',10),(1,'10.B',10),(1,'10.C',10),(1,'10.D',10),
  (1,'11.A',11),(1,'11.B',11),(1,'11.C',11),(1,'11.D',11),
  (1,'12.A',12),(1,'12.B',12),(1,'12.C',12),(1,'12.AH',12),(1,'12.BH',12),
  (1,'13.A',13),(1,'13.B',13),(1,'13.C',13),(1,'13.AH',13),(1,'13.BH',13);

INSERT INTO categories (institution_id, name, type, color) VALUES
  (1, 'Beiratkozási csomag', 'income',  '#15803D'),
  (1, 'Kirándulás, tábor',   'income',  '#1D4ED8'),
  (1, 'Rendezvény',          'income',  '#7C3AED'),
  (1, 'Kaució',              'income',  '#EA580C'),
  (1, 'Adomány, támogatás',  'income',  '#0F766E'),
  (1, 'Beszerzés',           'expense', '#B91C1C'),
  (1, 'Szállítás, utazás',   'expense', '#C2410C'),
  (1, 'Rendezvény költség',  'expense', '#A16207'),
  (1, 'Egyéb',               'expense', '#525252');

INSERT INTO products (institution_id, name, category_id, base_price, has_variants, variant_label, returnable, deposit) VALUES
  (1, 'Iskolapóló',    1, 4500, TRUE,  'Méret', FALSE, 0),
  (1, 'Nyakkendő',     1, 2500, FALSE, NULL,    FALSE, 0),
  (1, 'Gallér',        1, 1500, FALSE, NULL,    FALSE, 0),
  (1, 'Szekrénykulcs', 4, 2000, FALSE, NULL,    TRUE,     0);  -- éves bérleti díj, a kulcsot év végén vissza kell adni

INSERT INTO product_variants (product_id, name, sort_order) VALUES
  (1,'XXS',1),(1,'XS',2),(1,'S',3),(1,'M',4),(1,'L',5),(1,'XL',6),(1,'XXL',7),(1,'XXXL',8);

INSERT INTO receipt_sequences (institution_id, year_prefix, last_no) VALUES (1, '2026', 0), (1, '2027', 0);

-- Az iskola neve, alapítvány, számlaszám az institutions táblában van.
INSERT INTO settings (institution_id, setting_key, setting_value) VALUES
  (1, 'payment_reference', JSON_QUOTE('OP-{requestId}-{studentCode}')),
  (1, 'reminders',         JSON_OBJECT('daysBeforeDue',JSON_ARRAY(3,1),'teacherCashWarnDays',7)),
  (1, 'collection_undo_minutes', '10'),
  (1, 'limits',            JSON_OBJECT('defaultWarnPercent',80));

-- Első rendszergazda (sysadmin): csak a szerveren futtatott paranccsal hozható létre
-- (npm run create-sysadmin), itt csak helykitöltő van, ezzel belépni nem lehet.
-- Az iskolák adminjai meghívóval vagy iskolaregisztrációval jönnek létre.
INSERT INTO users (institution_id, name, email, password_hash, role, must_change_password) VALUES
  (NULL, 'Rendszergazda', 'sysadmin@op.local', '!SET_BY_SEED_SCRIPT!', 'sysadmin', TRUE);

