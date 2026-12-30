# Oktatási Pénzügykezelő (OP) – Megvalósítási döntések és eltérések a specifikációtól

Ez a dokumentum a „LAPÉP 2.0 – Funkcionális specifikáció (BÉTA)” mellé készült. Azt rögzíti, **amit a fejlesztés közben ténylegesen eldöntöttünk és megvalósítottunk**, és ahol ez eltér a specifikációtól, ott megadja az eltérés okát is.

Állapot: 2026. december 20.

---

Pénz leadása az ofőtől: két lépésben. Az ofő a weben létrehozza a leadást (melyik diáktól mennyit ad le), a pénzügyes a desktop Pénztár oldalán megszámolja és átveszi; egyezéskor minden diákra befizetés és bizonylat készül, eltérésnél indoklás kell (a spec szerint).
Tárgycsomag átadása: a desktop „Átadás ofőnek” után a tárgyak „úton” állapotba kerülnek; az ofő a weben megerősíti az átvételt vagy hiányt jelez, és csak ezután lesznek „ofőnél”.
Rendelés jóváhagyása: eltérés a spectől (W-09): nincs ofői jóváhagyás, a rendelés rögzítéskor azonnal érvényes, mert ez egyszerűbb, és a gyakorlatban ritkán van rá szükség.

## 1. Architektúra és technológia

| Terület | Specifikáció | Megvalósítás | Indok |
|---|---|---|---|
| Desktop | C# .NET 8, WPF + WPF-UI, MVVM | C# **WinForms, .NET Framework 4.8**, csak beépített vezérlők | Egyszerűbb, a vizsgán minden sor megvédhető. A Guna.UI2 fizetős, a saját vezérlőkönyvtár túl bonyolult lett volna. |
| Desktop megjelenés | Fluent | Lapos (flat) beépített vezérlők + `Segedek.cs` segédmetódusok (`Lekerekit`, `Kor`, `Helyorzo`, `Mezo`, `Lista`, `LetiltottSzin`, `Monogram`) | A .NET Framework `TextBox`-ának nincs helyőrzője, a lekerekítést `Region`-nel oldjuk meg. |
| Szerver | Node1 (TypeScript, Prisma, Zod) + Node2 (felhő, SQLite) | **Egy** Node.js/Express szerver (JavaScript), MySQL, `mysql2` paraméterezett lekérdezésekkel | Egy szerver elég, egyszerűbb üzemeltetni és megvédeni. |
| Üzemeltetés | Iskolai LAN + felhős Node2 | Felhőben: API `https://api.oktatasipenzugykezelo.hu/api/v1`, web frontend a Verceln (`www.oktatasipenzugykezelo.hu`) | Az iskolának nem kell saját szervert üzemeltetnie. |
| Diák app | PWA a Node2-n | React + Vite PWA (Lukával közösen), ugyanazt az API-t hívja | Nincs külön Node2, nincs szinkron. |
| Hitelesítés | JWT 15 perc + 30 napos refresh token | JWT **8 órás** token, **nincs refresh token** | Egy munkanapra elég, egyszerűbb. |
| Védelem | – | `bejelentkezve` és `csakAdmin` middleware, CORS, rate limit | Az API kívülről elérhető, ezért minden végpont tokent és szerepkört ellenőriz. |
| Pénzösszegek | `DECIMAL(10,2)` | `INT UNSIGNED`, egész forint | Forintban nincs fillér. |
| Ütközésvédelem | `version` mező, `If-Match` | Nincs | Egy iskolában egy admin dolgozik a desktopon. |
| Valós idejű frissítés | WebSocket (Socket.IO) | Még nincs; a desktop minden művelet után újratölti az adatokat | Később bővíthető. |

### MySQL particionálás (vizsgaválasz)

> Megfontoltuk a particionálást, de az adatmennyiség ezt nem indokolja, és a MySQL particionált táblái nem támogatják az idegen kulcsokat, amelyek nálunk az adatintegritást védik. Ehelyett az `institution_id`-val kezdődő összetett indexeket és minden lekérdezésben intézményszűrést használunk.

---

## 2. Adatbázis (a jelenleg használt táblák)

A teljes szerkezet az `op_hasznalt_tablak.sql` fájlban van. A fájl biztonságosan futtatható: semmit nem töröl (`CREATE TABLE IF NOT EXISTS`).

| Tábla | Mire való |
|---|---|
| `institutions` | Iskolák (OM-kód, nevek, cím, alapítvány, számlaszám, állapot) |
| `users` | Felhasználók: `admin` (iskolánként egy), `teacher`, `student` |
| `institution_registrations` | Iskolák regisztrációja a desktopról |
| `verification_codes` | E-mailes 6 jegyű kódok (aktiválás, elfelejtett jelszó) |
| `school_years` | Tanévek, iskolánként egy aktív |
| `classes` | Osztályok tanévenként (pl. `9.A`, `11.BH`, `1/9.E`) |
| `class_teachers` | Ofő és helyettes osztályonként (`is_deputy`) |
| `students` | Diákok: `status` = `active` / `graduated` / `left`; belső kód (8 karakter) |
| `invitations` | Meghívókódok (diáknál nyomtatva, 14 napig érvényes) |
| `requests` | Kérelmek |
| `request_classes` | Mely osztályoknak szól a kérelem |
| `obligations` | Kötelezettségek: diákonként egy sor kérelmenként |
| `receipts` | Bizonylatok: egy pénztári befizetés |
| `payments` | Bizonylattételek: melyik kötelezettségre mennyi ment készpénzben és utalással |
| `products` | Tárgykatalógus iskolánként: név, kategória, alapár, visszaadandó-e, kaució, aktív-e |
| `product_variants` | Tárgyváltozatok (pl. méretek) árkülönbözettel és sorrenddel |
| `request_items` | Rendelési / kauciós kérelem tételei: tárgy, egységár, diákonként max. darab |
| `order_lines` | Rendelési sorok a diák kötelezettségéhez kötve: változat, darab, egységár, a tárgy állapota |

### Eltérések a specifikáció adatmodelljétől

- A `payments` + `payment_parts` + `payment_allocations` helyett **`receipts` + `payments`**: a bizonylaton van a készpénz és az utalás összege, a tételek pedig tartozásonként bontják szét (`cash_amount`, `transfer_amount`).
- `request_targets` helyett **`request_classes`**: a célcsoport egyelőre osztályokból áll.
- `orders` + `order_lines` + `item_handovers` + `signatures` helyett **egy `order_lines` tábla**: a rendelés a diák kötelezettségéhez kapcsolódik (egy diák + egy kérelem = egy kötelezettség), és a tárgy útját a sor `item_status` mezője követi (`ordered` → `received` → `with_teacher` → `handed_out` → `signed`, kauciónál `returned` / `lost`). A kérelem-tétel engedélyezett változatai helyett a tárgy összes aktív változata választható.
- Az ofői jóváhagyás (W-09) és a pótkör (D-08) nincs megvalósítva; a rendelést a pénzügyes rögzíti a diák helyett, amíg a PWA el nem készül.
- Készletet nem kezelünk (a rendelt tárgyakat utólag rendelik meg a beszállítótól).
- A diák fiókállapota (nincs / aktív / letiltva) nem külön mező, hanem a `students.user_id`-ből és a `users.active`-ból számoljuk.
- Pénzügyi rekord nem törlődik: a visszavont kérelem kötelezettségei `cancelled` állapotban megmaradnak.

### Mentés

Minden szerkezeti módosítás (`ALTER`, `DROP`, nagyobb SQL-futtatás) előtt **teljes mentés** (HeidiSQL: Adatbázis exportálása SQL-ként, szerkezet + adatok). Tesztadatok: `teszt_adatok.sql`. Az éles adatbázis bővítése: `migracio_2026-12-20_rendelesek.sql` (csak új táblákat hoz létre).

---

## 3. Diákok és osztályok oldal (kész)

- Diákok és osztályok a szerverről; diák felvétele és szerkesztése; osztály felvétele és szerkesztése.
- Jobb klikkes menü: Új jelszó, Fiók letiltása / engedélyezése, Archiválás / Visszaállítás.
- CSV-import előnézettel. Az osztálynév egységesítve van (`9a`, `9 A`, `9.A` ugyanaz). Ha nem ismeri fel az osztályt, a sor végén megjegyzés jelzi.
- Fiókok generálása: osztályonként nyomtatható meghívókódok (14 napig érvényesek).
- Tanévváltás: osztályonkénti, kétlépéses varázsló, diákonkénti kivétel nélkül. A tanév nevét a rendszer számolja. Új 9. osztályok és az ofők átvitele opcionális (az ofők átvitele alapból nincs bepipálva).
- Hátralék oszlop: a nyitott és lezárt kérelmek rendezetlen kötelezettségeiből számolva, sosem negatív.
- A tanárok meghívása az Adminisztráció oldalra kerül.
- Nincs külön diák-adatlap ablak: a Pénztár oldalon lesz egy „Diák adatlapja” kártya, a Diákok oldalon pedig egy „Pénztárba” menüpont.

---

## 4. Kérelmek oldal – fizetési kérelem (kész)

### 4.1 Állapotok

`draft` (piszkozat) → `open` (nyitott) → `closed` (lezárt), vagy `cancelled` (visszavont).

A specifikáció „ütemezve” és „teljesítve” állapota nincs megvalósítva.

| Művelet | Honnan | Mi történik |
|---|---|---|
| Új kérelem | Piszkozatként menti | Név (≥ 3 karakter), összeg (1–9 999 999 Ft), határidő, osztályok, „az ofő is beszedheti”, leírás |
| Szerkesztés | Piszkozat: minden, kivéve a típust; nyitott: csak név, leírás, határidő, „ofő beszedheti” | Nyitott kérelemnél az összeg és az osztályok zárolva, mert már léteznek a kötelezettségek. A határidő a rendezetlen kötelezettségeknél is frissül. |
| Megnyitás | Piszkozatból | A kiválasztott osztályok minden aktív diákjánál kötelezettség jön létre (egy tranzakcióban). Ha nincs aktív diák, nem nyílik meg. |
| Lezárás | Nyitottból | Új befizetés nem érkezhet, a meglévő tartozások megmaradnak (a hátralékba beleszámítanak). |
| Újranyitás | Lezártból | Vissza nyitott állapotba (pl. ha véletlenül zárták le). |
| Visszavonás | Piszkozatból vagy nyitottból | Minden kötelezettség `cancelled` lesz. Akik fizettek, azoknak vissza kell adni a pénzt (lásd 4.5). Végleges. |
| Törlés | Csak piszkozatból | A kérelem az osztályaival és tételeivel együtt végleg törlődik. Megnyitott, lezárt vagy visszavont kérelem nem törölhető (a megnyitott visszavonható). |

A **típus** piszkozatban sem módosítható: létrehozáskor kell eldönteni, mert ez határozza meg, hogy a kérelem összeggel vagy tárgyakkal működik. Rossz típus esetén a piszkozat visszavonható, és újat lehet létrehozni.

Desktop: kártyás lista keresővel és állapotszűrővel; jobb klikkes menü a kártyán (Szerkesztés, Megnyitás, Lezárás, Újranyitás, Visszavonás, piszkozatnál Törlés), dupla kattintásra szerkesztés.

### 4.2 Diákok fül

Oszlopok: **Diák · Fizetendő · Készpénz · Utalás · Állapot**.

- A Fizetendő kedvezménynél így jelenik meg: `20 000 Ft (−5 000 Ft) ⓘ`. Az indoklás súgóban látszik. Visszavont sornál `–`.
- Szűrők: osztály és állapot. Piszkozatnál a táblát egy felirat takarja („A diákok a megnyitás után jelennek meg.”).
- Összesítő: „N / M diák · befizetve X / Y”; visszavont kérelemnél „visszajár: N diák, X Ft”.
- Jobb klikk a diákon: „Kedvezmény, elengedés…”, illetve visszavont kérelemnél „Pénz visszaadva”. Dupla kattintás: kedvezmény.

### 4.3 Kötelezettség állapotai

| Állapot | Felirat | Szín | Mikor |
|---|---|---|---|
| `open` | Nyitott | piros | Nincs befizetés |
| `with_teacher` | Ofőnél | lila | A befizetett készpénz egy része még az ofőnél van, nem adta le |
| `partial` | Részben fizetett | narancs | 0 < befizetett < fizetendő |
| `paid` | Fizetett | zöld | befizetett = fizetendő |
| `waived` | Elengedve | szürke | A pénzügyes elengedte |
| `cancelled` | Visszavonva / Visszajár / Visszaadva | szürke / narancs / zöld | Visszavont kérelem: nem fizetett / fizetett, még nem kapta vissza / visszakapta |

Eltérés a specifikációtól: **túlfizetés (`overpaid`) nincs**, mert a szerver nem enged többet befizetni a hátraléknál.

### 4.4 Kedvezmény és elengedés (diákonként)

- A kedvezményablak „Fizetendő” sora azt mutatja, ami a kedvezmény és a már befizetett összeg levonása után még hátra van.
- **Kedvezmény:** legfeljebb a még hátralévő összeg lehet (a befizetett pénzből nem adható). Indoklás kötelező. 0 Ft = a kedvezmény törlése (így vonható vissza egy elengedés is).
- **Elengedés:** csak akkor, ha a diák még semmit nem fizetett. Indoklás kötelező. Az elengedett sor nem számít bele sem a fizetendőbe, sem a hátralékba.
- Ha a kedvezmény a teljes összegre szólna, és a diák még nem fizetett, azt elengedésként kell rögzíteni.
- A kedvezmény után a szerver újraszámolja az állapotot.
- Csak nyitott vagy lezárt kérelemnél adható.

### 4.5 Visszafizetés visszavont kérelemnél

Ha egy nyitott kérelmet visszavonnak, minden diák kötelezettsége „Visszavonva” állapotba kerül. Azoknál a diákoknál, akik már fizettek (a pénztárban vagy az osztályfőnöknek), a rendszer „Visszajár” állapotot mutat, és a Diákok fül összesítője kiírja, hány diáknak és összesen mennyi pénzt kell visszaadni.

A visszaadást két helyen lehet rögzíteni:

- **Az osztályfőnök** a saját felületén (web / PWA) bepipálja, hogy a diák megkapta a pénzét. Ezt csak a saját osztálya diákjainál teheti meg, és **csak ezt** a pipát kezelheti; a szerver ezt ellenőrzi.
- **A pénzügyes (admin)** a desktop alkalmazásban, a Diákok fülön a diákra jobb kattintással, a „Pénz visszaadva” menüponttal. Erre akkor van szükség, ha az osztályfőnök elfelejtette rögzíteni.

Mindkét felület ugyanazt az adatot módosítja (`obligations.refunded_at`), ezért a rögzítés mindenhol azonnal látszik: a diák állapota „Visszaadva” lesz, és az osztályfőnök felületén már nem jelenik meg teendőként. Egy visszaadás csak egyszer rögzíthető.

### 4.6 Rendelési és kauciós kérelem

- **Tárgykatalógus** (Kérelmek oldal → „Tárgykatalógus”): tárgy neve, kategória, alapár, „vissza kell adni” + kaució, változatok (pl. S–XXL) árkülönbözettel és sorrenddel. Tárgyat nem törlünk, csak kivezetünk; változat törlésekor a régi rendelések miatt csak inaktív lesz. A katalógus árának módosítása a már kiadott kérelmeket nem érinti, mert a kérelem tétele rögzíti az árat.
- **Új kérelem:** típusválasztó (Fizetési / Rendelési / Kauciós). Rendelésinél a katalógusból kipipált tárgyak, átírható árral és diákonkénti max. darabbal (a diák 0 és a max. darab között választ, a fizetendő a választott darabszámból jön); kauciósnál pontosan egy visszaadandó tárgy, ára a kaució, max. 1 db. Piszkozatnál a tárgyak módosíthatók, megnyitás után nem.
- **Megnyitás:** minden aktív diáknál 0 Ft-os kötelezettség jön létre („Nem rendelt” / „Nem igényelt”).
- **Rendelés rögzítése** (jobb klikk vagy dupla kattintás a diákon, csak nyitott kérelemnél): tárgyanként és változatonként darabszám. A szerver ellenőrzi a max. darabot és a változatot, kiszámolja az összeget (alapár + árkülönbözet), és ez lesz a kötelezettség összege. A rendelés nem lehet kevesebb, mint amit a diák már befizetett. Ha a diák tárgyai már beérkeztek, a rendelése nem módosítható. Lezárt kérelemhez új rendelés nem adható.
- **Rendelések fül:** osztály × tárgyváltozat darabszám-összesítő, alul összesen sorral; az oszlopok a kérelem tételeiből jönnek.
- **Tárgyak útja fül:** osztályonként „x / rendelt” formában: beérkezett, átadva ofőnek, kiosztva, aláírva. Pénzügyes műveletek: „Minden tárgy beérkezett” (minden rendelt sor → beérkezett), soronként „Átadás ofőnek” (az osztály beérkezett tárgyai → ofőnél). A kiosztást és az aláírást az ofő (web) és a diák (PWA) rögzíti majd; addig tesztadattal próbálható.
- **Kaució visszavétele** (kauciós kérelem, kiosztott vagy aláírt tárgy): „Visszavétel, kaució visszaadva” (tárgy → visszahozva, `refunded_at` beállítva) vagy „Elveszett, a kaució marad” (tárgy → elveszett).

### 4.7 Lejárt határidő, késés

- A kérelem a határidő után **nem zárul le magától**; a lezárás az admin döntése.
- Egy nyitott vagy lezárt kérelem akkor lejárt, ha a határideje korábbi a mai napnál (`határidő < ma`); a határidő napján még nem számít késésnek.
- Jelzések a desktopban: piros kártyasor, „határidő: … (lejárt)” a cím alatt, a Diákok fülön „Késésben” állapot (sötétpiros) annál, akinél még van tartozás (`open` vagy `partial`), külön „Késésben” szűrő és „késésben: N diák” számláló.
- Ez csak megjelenítés, nem új státusz: a desktop számolja a határidőből és a gép dátumából, az adatbázis nem változik. A PWA-ban külön kell majd megírni.

### 4.8 Kapcsolat a szerverrel (Railway)

- A Railway peremproxyja időnként elejt egy-egy választ („400 upstream error”), főleg ha egyszerre több kérés megy ki. A Node ilyenkor is lefuttatja a kérést, a hiba a visszaúton keletkezik.
- Megoldás: a Kérelmek oldal egymás után (`await`) tölti be a diákokat, a rendeléseket és a tárgyak útját, és csak akkor, ha másik kérelmet választanak; így egyszerre egy kérés megy ki, mint a Diákok oldalon.
- Ha a hiba mégis gyakran előjön: a `GET` kérések „upstream” hiba esetén egyszeri újrapróbálása az `ApiKliens`-ben, illetve a szerveren `keepAliveTimeout = 65000`, `headersTimeout = 66000`. Ezek most nincsenek bekapcsolva.

### 4.9 A desktop projekt felépítése

- `DTO/Kozos`, `DTO/Diakok`, `DTO/Kerelmek` – az API válaszainak osztályai.
- `Forms/` (MainForm), `Forms/Belepes`, `Forms/Diakok`, `Forms/Kerelmek` – ablakok témák szerint.
- `Pages/` – a főablak oldalai (Irányítópult, Diákok, Kérelmek, Pénztár).
- `Services/` – `ApiKliens`, `Munkamenet`, `Segedek`.
- A névterek nem követik az almappákat (`DesktopApp.DTO`, `DesktopApp.Forms`), hogy az áthelyezés ne igényeljen kódmódosítást.
- Adatbázis: `Database/op_hasznalt_tablak.sql` (a használt séma), `Database/teszt/` (tesztadatok új vagy meglévő iskolához, és a tesztadatok törlése).

---

## 5. Befizetések: pénztár, készpénz, utalás, ofő

### 5.1 Részletfizetés

A specifikáció előre beosztott részletterve (pl. 3 × 10 000 Ft saját határidőkkel) **helyett** egy tartozás **több befizetésből** is kiegyenlíthető, akár különböző módon (pl. először 5 000 Ft utalás, később 5 000 Ft készpénz). A határidő a teljes összegre egy.

### 5.2 Hol rögzítünk befizetést

- **Pénztár oldal (desktop):** diák keresése (név, belső kód, osztály) vagy „Pénztárba” a Diákok oldalról → nyitott tételek → „Most fizet” → készpénz és utalás megadása → bizonylat (`receipts` + `payments`). A Kérelmek oldalon nincs külön befizetőablak, ott a befizetések csak megjelennek.
- **Osztályfőnök (web / PWA):** rögzíti, kitől mennyi készpénzt kapott.

### 5.3 Az ofőnél lévő pénz

- Az ofőnek adott pénz **mindig készpénz**. Utalást csak a pénztár rögzíthet, mert az a bankszámlára érkezik.
- A diák szempontjából az ofőnek fizetett pénz **befizetés**: benne van a Készpénz oszlopban, és ennyivel csökken a tartozása.
- `obligations.with_teacher` = a befizetett készpénzből az a rész, ami **még az ofőnél van** (nem adta le). Ez a `paid_amount` része, ezért soha nem adjuk hozzá még egyszer (hátralék, kedvezmény, visszavonás).
- Amíg pénz van az ofőnél, a diák állapota „Ofőnél”. A súgó mutatja az összeget. Amikor az ofő leadja a pénztárban, az állapot „Fizetett” vagy „Részben fizetett” lesz.

### 5.4 Számított értékek

- `paid_amount` = készpénz + utalás (a `payments` tételeinek összege).
- Fizetendő = `due_amount − discount` (elengedett és visszavont sornál 0).
- Hátralék = `max(0, due_amount − discount − paid_amount)`, csak `open`, `with_teacher` és `partial` kötelezettségeknél, nyitott és lezárt kérelmekben.

### 5.5 Pénztár – döntések

- **Bizonylatszám:** `2026/000042` formátum, iskolánként és évenként sorszámozva. Egy befizetés = egy bizonylat (`receipts`), tételenként egy sor (`payments`). Vegyes fizetésnél a készpénz sorban fedezi a tételeket, a maradék utalás.
- **Kötelező iskolai adatok:** amíg az `institutions` táblában nincs kitöltve az iskola neve, az alapítvány neve, a cím és az adószám, nem állítható ki bizonylat (sem befizetés, sem leadás átvétele). Ezeket a szerver ellenőrzi.
- **Ofői leadás:** az ofő indítja a weben (`cash_handovers`), a pénztáros megszámolja és átveszi. Diákonként egy bizonylat készül (`source = 'handover'`). Eltérésnél kötelező az ok; a bizonylatok a beszedések szerint készülnek, a különbözetet az ofővel kell rendezni. Indoklással vissza is dobható, ilyenkor a pénz az ofőnél marad.
- **Napi zárás:** a várt készpénz a nap nem sztornózott bizonylatainak készpénz része. Eltérésnél kötelező a megjegyzés, egy nap egyszer zárható, a zárás nem vonható vissza. A mai nap lezárása után aznap nem rögzíthető bizonylat.
- **Időzóna:** a MySQL szolgáltatás a Railway-en `TZ=Europe/Budapest` beállítással fut, így a dátumok és a „mai nap” magyar idő szerint számolódnak.
- **QR-kód:** kikerült a rendszerből. A pénztárban nincs olvasó, a diákot név, belső kód vagy osztály alapján keresik (a `students.qr_token` oszlop törölve).
- **Bizonylat PDF-ben:** A4-es lapon két példányban (befizetőé, pénztáré), a fejlécben az alapítvány és az iskola adataival. A PDF a Windows beépített „Microsoft Print to PDF” nyomtatójával készül, külső csomag nélkül.
- **Sztornó:** csak a Pénzügyek → Bizonylatok fülön, indoklással. A bizonylat megmarad (`cancelled_at`, `cancelled_by`, `cancel_reason`), a tételek összege visszakerül a hátralékba, az állapot újraszámolódik. Visszavont kérelemhez tartozó bizonylat nem sztornózható (ott visszafizetés van). A már lezárt nap zárása nem változik.
- **Irányítópult:** a „Pénztár egyenleg” a még le nem zárt napok nem sztornózott bizonylatainak készpénz része (zárás után nullázódik). A „Kiadásra vár” a beérkezett, de diáknak még ki nem osztott tárgyak darabszáma (`received`, `sent`, `with_teacher`). Az eseményfolyamhoz nincs külön naplótábla: a meglévő táblák időpontjaiból áll össze az elmúlt 7 napra (bizonylat és sztornó, ofői beszedés és annak visszavonása, leadás, átvétel, visszadobás, napi zárás, kérelem létrehozása, megnyitása, lezárása és visszavonása, rendelések kérelmenként és naponként összesítve, visszafizetés, új diák, fiókaktiválás). A tárgyak állapotváltásai (átadás, kiosztás, aláírás) nem jelennek meg, mert ezeknek nincs időpontja. A banki import esemény nincs benne, mert a banki import nem készült el.
- **Pénzügyek oldal:** a specifikáció füleiből a Bizonylatok, a Leadások (előzmény) és a Napi zárások készült el. A Bank (kivonat importálása), a Kiadások és a Limitek nem készült el: a banki CSV formátuma nem ismert, a kiadások és limitek pedig nem részei a befizetések kezelésének. A Visszatérítések fül később jöhet.

---

## 6. Megvalósított végpontok (eddig)

| Végpont | Leírás |
|---|---|
| `GET /requests` | Az aktív tanév kérelmei osztályokkal, befizetett és fizetendő összeggel |
| `POST /requests` | Új kérelem (piszkozat) |
| `PUT /requests/:id` | Szerkesztés (piszkozat: minden; nyitott: korlátozottan) |
| `POST /requests/:id/open` | Megnyitás, kötelezettségek létrehozása (specifikációban: `/publish`) |
| `POST /requests/:id/close` | Lezárás |
| `POST /requests/:id/reopen` | Újranyitás |
| `POST /requests/:id/cancel` | Visszavonás |
| `DELETE /requests/:id` | Piszkozat törlése |
| `GET /requests/:id/obligations` | Diákonkénti sorok: összeg, kedvezmény, indoklás, ofőnél, állapot, visszaadva, készpénz, utalás |
| `PUT /obligations/:id/discount` | Kedvezmény vagy elengedés (specifikációban: `PATCH /obligations/:id`) |
| `POST /obligations/:id/refund` | Visszafizetés rögzítése (admin) |
| `POST /obligations/:id/return` | Kauciós tárgy visszavétele vagy elveszettként rögzítése |
| `GET /products`, `POST /products`, `PUT /products/:id`, `PUT /products/:id/active` | Tárgykatalógus |
| `GET /requests/:id/items` | A kérelem tételei változatokkal |
| `GET /requests/:id/orders/:obligationId`, `PUT …` | Egy diák rendelése, rögzítése |
| `GET /requests/:id/order-summary` | Rendelések fül: osztály × változat darabszám |
| `GET /requests/:id/item-progress` | Tárgyak útja fül: osztályonkénti haladás |
| `POST /requests/:id/items-received` | Minden rendelt tárgy beérkezett |
| `POST /requests/:id/classes/:classId/handover` | Az osztály tárgyainak átadása az ofőnek |
| `GET /students`, `POST`, `PUT /:id`, `/:id/archive`, `/:id/account`, `/:id/password`, `/import`, `DELETE /:id`, `/invitations` | Diákok kezelése |
| `GET /school-years/active`, `POST /school-years/rollover` | Aktív tanév, tanévváltás |
| `POST /auth/redeem-invite` | Meghívókód beváltása |
| `GET /cashdesk/status` | Hiányzó iskolai adatok, le van-e zárva a mai nap |
| `GET /cashdesk/students/:id/open-items` | A diák fizethető tételei |
| `POST /cashdesk/receipts`, `GET /cashdesk/receipts/:id` | Befizetés rögzítése bizonylatszámmal, egy bizonylat adatai (nyomtatáshoz) |
| `GET /cashdesk/handovers`, `GET /cashdesk/handovers/:id/items`, `POST …/accept`, `POST …/reject` | Ofői leadások listája, tételei, átvétele, visszadobása |
| `GET /cashdesk/day`, `POST /cashdesk/day/close` | Napi forgalom, napi zárás |
| `GET /cashdesk/receipts?tol&ig`, `POST /cashdesk/receipts/:id/cancel` | Bizonylatok listája időszakra, sztornó indoklással |
| `GET /cashdesk/handovers/history?tol&ig`, `GET /cashdesk/closings?tol&ig` | Leadások és napi zárások előzményei |
| `GET /dashboard` | Irányítópult: kártyák, események (7 nap), közelgő határidők, napi befizetések (7 nap) |

---

## 7. Hátralévő feladatok

### Kérelmek
- Éles használat előtt: `Database/teszt/teszt_adatok_torlese.sql`, valamint a kézzel létrehozott tesztkérelmek (pl. Jegyzetcsomag) és tárgyak (pl. Jegyzet) törlése.
- (Opcionális) „Mentés és megnyitás” gomb; pótkör; ofői jóváhagyás.

### Pénzügyek
- (Opcionális) Visszatérítések fül: a visszavont kérelmek és kauciók visszajáró pénze egy listában.
- (Opcionális) „Diák adatlapja” kártya (fülek: Befizetések, Kérelmek, Tárgyak, Adatok).
- Apróság: a keresők helyőrzője ablakváltás után néha fekete (javítás: natív `EM_SETCUEBANNER`).

### Osztályfőnök (web / PWA)
- Beszedés rögzítése (csak készpénz) → `with_teacher` nő, állapot „Ofőnél”.
- Leadás a pénztárban → `with_teacher` csökken, állapot újraszámolva.
- Visszavont kérelemnél „megkapta” pipa (csak a saját osztálynál; ugyanaz a `refunded_at`).
- Tárgycsomag átvétele, kiosztás pipálása (`with_teacher` → `handed_out`); diák: aláírás (`handed_out` → `signed`).
- Saját végpontok osztályellenőrzéssel.

### Egyéb
- Adminisztráció oldal (tanárok meghívása).
- PWA „Van kódom” képernyő (Lukával).
- Alkalmazásikon beállítása (Properties → Application → Icon: `Assets\desktop.ico`).
