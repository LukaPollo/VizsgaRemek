# OP Desktop – felhasználói leírás

A desktop alkalmazás az iskola **pénzügyesének** és **rendszergazdájának** a munkahelye. Itt kezelik a diákokat és az osztályokat, itt adják ki a befizetési, rendelési és kauciós kérelmeket, és itt követik, ki mennyit fizetett, és hol tartanak a rendelt tárgyak.

Az osztályfőnökök a webes felületet, a diákok a telefonos alkalmazást (PWA) használják. Mindhárom felület ugyanazt az adatot látja.

---

## 1. Belépés

| Mit szeretnél | Hogyan |
|---|---|
| Belépni | Válaszd ki az iskolát, add meg az e-mail címed és a jelszavad, majd **Bejelentkezés**. |
| Új iskolát regisztrálni | **Iskola regisztrálása**: az iskola adatai (OM-azonosító, név, cím, hivatalos e-mail) és a kapcsolattartó. A jelentkezést ellenőrzés után hagyják jóvá. |
| Aktiválni a jóváhagyott iskolát | **Van meghívókódom**: az iskola hivatalos e-mail címére küldött kód, az OM-azonosító és az admin jelszava. |
| Új jelszót kérni | **Elfelejtett jelszó?**: kódot kapsz e-mailben, ezzel adhatsz meg új jelszót. |

A jelszó legalább 8 karakter, betű és szám is legyen benne. Ha a munkamenet lejár, a program kijelentkeztet, és újra be kell lépni.

---

## 2. A főablak

Bal oldalon a menü (Irányítópult, Kérelmek, Pénztár, Pénzügyek, Diákok és osztályok, Statisztika, Adminisztráció), fent az iskola és az aktív tanév, jobb felül a bejelentkezett felhasználó.

Belépés után az **Irányítópult** nyílik meg. Felül öt kártya: a mai befizetések, a nyitott kérelmek (és hány jár le 7 napon belül), a teljes hátralék, a kasszában lévő készpénz (a még le nem zárt napokból) és a kiadásra váró tárgyak. Alatta az elmúlt 7 nap eseményei (bizonylatok és sztornók, ofői beszedések és leadások, zárások, kérelmek létrehozása, megnyitása és lezárása, leadott rendelések, visszafizetések, új diákok és aktivált fiókok), a közelgő határidők a befizetett diákok számával, és egy oszlopdiagram az elmúlt 7 nap befizetéseiről. A **Frissítés** gomb újratölti az adatokat.

---

## 3. Diákok és osztályok

Bal oldalon az osztályok évfolyamonként, jobbra a kiválasztott osztály diákjai: név, belső kód, iskolai e-mail, app fiók állapota és **hátralék** (az összes kérelemből még fizetendő összeg).

### Osztályok
- **+ Új osztály**: név, évfolyam, osztályfőnök és helyettes.
- Jobb klikk az osztályon → **Osztály szerkesztése…**
- Az osztály kiválasztásakor alul látszik az ofő és a helyettes neve.

### Diákok
- **+ Új diák** (ha ki van választva egy osztály): név, OM-azonosító, osztály. A program minden diáknak egyedi **belső kódot** ad.
- **Keresés**: név, OM-azonosító vagy belső kód alapján.
- Dupla kattintás vagy jobb klikk → **Szerkesztés…**
- **Pénztárba** (jobb klikk): megnyitja a Pénztárt ezzel a diákkal.
- **Archiválás…** (jobb klikk): ha a diák végzett vagy év közben elment. Figyelmeztet, ha még van hátraléka, és az app fiókját is letiltja. Az archivált diákok az **Archiváltak mutatása** pipával látszanak, és **Visszaállítás**-sal újra aktívak lesznek.
- **Törlés…**: csak tévedésből felvett diáknál, akinek még nincs app fiókja. Ha a diák elment, archiválni kell, nem törölni.

### Tömeges felvétel: CSV import
**CSV import** → válaszd ki a fájlt (soronként: név; OM-azonosító; osztály). A **Minta letöltése** gomb egy kitöltendő mintát ad. Mentés előtt a program soronként megmutatja, melyik diák vehető fel, és melyik sor hibás, és miért.

### App fiókok a diákoknak
- **Fiókok generálása** (kiválasztott osztálynál): azoknak a diákoknak, akiknek még nincs fiókjuk, meghívókódot készít, érvényességi idővel. **A kódok csak ekkor látszanak**, ezért a **Nyomtatás…** gombbal ki kell nyomtatni, és ki kell osztani a diákoknak.
- A diák a telefonos alkalmazásban a kóddal hozza létre a fiókját.
- Jobb klikk a diákon: **Új jelszó…** (ideiglenes jelszót generál, a régi érvénytelen lesz), **Fiók letiltása** / **Fiók engedélyezése**.

### Tanévváltás
**Tanévváltás…**: kétlépéses varázsló.
1. Minden osztálynál megmutatja, mi lesz belőle az új tanévben (az új név átírható, a végzős osztályok kilépnek). Választható: új 9. évfolyamos osztályok létrehozása, az ofők és a helyettesek átvitele.
2. Összegzés, majd végrehajtás. **A tanévváltás nem vonható vissza.**

---

## 4. Kérelmek

Egy kérelem az, amit a diákoktól kérünk: pénzt, rendelést vagy egy tárgy visszahozását. Bal oldalon a kérelmek kártyái (név, típus, osztályok, határidő, és hogy a pénz hány százaléka folyt be), jobb oldalon a kiválasztott kérelem részletei.

### A kérelmek típusai

| Típus | Mire való | Példa |
|---|---|---|
| **Fizetési** | Mindenki ugyanannyit fizet. | Gólyatábor, 25 000 Ft / fő |
| **Rendelési** | A diák kiválasztja, mit és hány darabot kér, a fizetendő ebből számolódik. | Iskolapóló (S–XXL) és nyakkendő |
| **Kauciós** | A diák kap egy tárgyat, a kauciót visszakapja, ha visszahozza. | Szekrénykulcs, 3 000 Ft kaució |

### Egy kérelem élete

| Állapot | Mit jelent | Mit lehet vele |
|---|---|---|
| **Piszkozat** | Még csak az admin látja. | Minden módosítható, kivéve a típust. |
| **Nyitott** | A diákok látják, fizethetnek, rendelhetnek. | Csak a név, a leírás és a határidő módosítható. |
| **Lezárt** | Új rendelés nem adható le, de a tartozások megmaradnak. | Újranyitható. |
| **Visszavont** | A kérelem megszűnt, senkinek nem kell fizetnie. | Végleges. A befizetett pénzt vissza kell adni. |

A kártyán jobb klikkel érhetők el: **Szerkesztés…**, **Megnyitás…**, **Lezárás…**, **Újranyitás**, **Visszavonás…**, piszkozatnál **Törlés…** (végleges, csak piszkozatot lehet törölni). Dupla kattintás a kártyán: szerkesztés.

### Új kérelem
**+ Új kérelem** → típus, név, határidő, osztályok (vagy **Minden osztály**), leírás, és hogy **az osztályfőnök is beszedheti-e készpénzben**.
- **Fizetési**: az összeg diákonként.
- **Rendelési**: a jobb oldali listában pipáld be, mit rendelhetnek a diákok. Az ár és a **max. darab / diák** átírható. A diák 0 és a max. darab között választ.
- **Kauciós**: egyetlen, visszaadandó tárgy választható, az ára a kaució, és diákonként egy darab jár.

A kérelem piszkozatként mentődik. A **Megnyitás…** után kerül ki a diákokhoz, ekkor jön létre minden kiválasztott osztály minden aktív diákjánál a tétel.

### Diákok fül
A kérelem diákjai: rendelés (rendelési és kauciós kérelemnél), fizetendő, készpénzben és utalással befizetett összeg, állapot.

| Állapot | Jelentése |
|---|---|
| Nyitott | Még nem fizetett. |
| Részben fizetett | Fizetett már, de nem mindent. |
| Ofőnél | A befizetett készpénz egy része még az osztályfőnöknél van. |
| Fizetett | Mindent kifizetett. |
| Elengedve | Nem kell fizetnie. |
| Késésben | Lejárt a határidő, és még tartozik. |
| Nem rendelt / Nem igényelt | Rendelési vagy kauciós kérelemnél még nem kért semmit. |
| Visszajár / Visszaadva | Visszavont kérelemnél: vissza kell adni a pénzét / már visszakapta. |
| Visszahozva / Elveszett | Kauciós kérelemnél: visszahozta a tárgyat / elvesztette. |

Szűrés osztályra és állapotra. Fent az összesítő: hány diák, mennyi folyt be a fizetendőből, és hányan késnek.

Műveletek a diákon (jobb klikk, vagy dupla kattintás):
- **Rendelés rögzítése…**: tárgyanként és méretenként darabszám; az összeg azonnal látszik. Csak nyitott kérelemnél, és csak amíg a diák tárgyai nem érkeztek be.
- **Kedvezmény, elengedés…**: kedvezmény forintban vagy **teljes elengedés**, mindkettőhöz indoklás kell. Az ablak mutatja, mennyi marad fizetendő. Elengedni csak azt lehet, aki még nem fizetett. A kedvezmény törléséhez üresen kell menteni. A táblában a kedvezmény így látszik: `20 000 Ft (−5 000 Ft) ⓘ`, az ⓘ fölött az indoklás.
- **Pénz visszaadva**: visszavont kérelemnél, amikor a diák visszakapta a befizetett pénzt. Ezt az osztályfőnök a saját felületén is rögzítheti.
- **Visszavétel, kaució visszaadva…** / **Elveszett, a kaució marad…**: kauciós kérelemnél, ha a diák visszahozta vagy elvesztette a tárgyat.

### Rendelések fül
Rendelési kérelemnél: osztályonként és méretenként hány darabot rendeltek, alul összesítve. **Ez alapján lehet megrendelni a tárgyakat a beszállítótól.**

### Tárgyak útja fül
Megmutatja, hogy osztályonként hány darab tart hol:

1. **Beérkezett**: a beszállítótól megjött az iskolába. Rögzítés: **Minden tárgy beérkezett**. Ezután a diákok rendelése már nem módosítható.
2. **Átadva ofőnek**: a pénzügyes átadta az osztályfőnöknek. Rögzítés: az osztály sorában **Átadás ofőnek**.
3. **Kiosztva**: az osztályfőnök kiosztotta a diákoknak (ő rögzíti a webes felületen).
4. **Aláírva**: a diák a telefonján megerősítette, hogy átvette.

### Tárgykatalógus
**Tárgykatalógus** gomb: a rendelhető tárgyak listája.
- **+ Új tárgy**: név, kategória, alapár, és ha vissza kell hozni, a kaució összege.
- **Változatok** (például méretek): név és felár (például XXL +500 Ft), sorrend a ▲ ▼ gombokkal. Az **XXS-6XL méretsor** gomb egy kattintással kitölti a szokásos méreteket.
- Tárgyat nem lehet törölni, csak **kivezetni** (jobb klikk). A kivezetett tárgy új kérelemben nem választható, de a régi rendelésekben megmarad. A **Kivezetett tárgyak is** pipával látszik, és **Visszaállítás**-sal újra aktív.
- A katalógus árának módosítása a már kiadott kérelmeket nem érinti.

### Lejárt határidő
A kérelem a határidő után nem zárul le magától, csak jelzés jelenik meg: piros kártya, „(lejárt)” a határidő mellett, és „Késésben” állapot azoknál, akik még tartoznak. A határidő napján még nem számít késésnek. A lezárásról a pénzügyes dönt.

---

## 5. Pénztár

Itt rögzíted a diákok befizetéseit.

- **Diák kiválasztása:** írd be a nevét, a belső kódját vagy az osztályát (pl. `9.a`), és válaszd ki a listából (nyilakkal és Enterrel is megy). A Diákok oldalon jobb klikk → „Pénztárba” is ide hoz, a diák már kiválasztva.
- **Nyitott tételek:** a diák összes fizethető tétele, alapból mind kipipálva a teljes hátralékkal. A „Most fizet” mezőbe kisebb összeget is írhatsz (részfizetés). A lejárt határidő piros.
- **Befizetés:** válaszd a fizetési módot (Készpénz, Utalás vagy Vegyes). Készpénznél írd be a kapott összeget, a program kiszámolja a visszajárót. Vegyesnél add meg, mennyi ment utalással.
- **Rögzítés:** a „Befizetés rögzítése és bizonylat” gomb megerősítés után elmenti a befizetést, bizonylatszámot ad (pl. `2026/000042`), és felajánlja a bizonylat letöltését PDF-ben (két példány egy lapon).
- **Leadások:** ha egy osztályfőnök leadta a beszedett készpénzt, a gomb piros és mutatja a darabszámot. Az ablakban megszámolod, átveszed (eltérésnél indoklással) vagy visszadobod.
- **Napi forgalom és zárás:** a nap bizonylatai és összesítője, a kassza megszámolása és a nap lezárása. Lezárt nap után aznap már nem lehet befizetést rögzíteni.

Bizonylat csak akkor állítható ki, ha az iskola adatai (név, alapítvány neve, cím, adószám) meg vannak adva. Ha valami hiányzik, a gomb alatt pirosan látszik.

## 6. Pénzügyek

Három fül, felül közös dátumszűrővel (alapból a hónap eleje és a mai nap között):

- **Bizonylatok:** az összes bizonylat. Kereshetsz névre, bizonylatszámra vagy diákkódra, és szűrhetsz forrásra (pénztár vagy ofői leadás). A sztornózottak csak a „Sztornózottak is” pipával látszanak, áthúzva. Egy vagy több kijelölt bizonylatot PDF-ben letölthetsz (dupla kattintás: egy bizonylat). A **Sztornó…** gombbal egy bizonylat indoklással visszavonható: nem törlődik, de az összege visszakerül a diák hátralékába. Visszavont kérelemhez tartozó bizonylat nem sztornózható.
- **Leadások:** az ofők leadásai visszamenőleg, a várt és a megszámolt összeggel, az eltérés okával és azzal, hogy ki vette át. Átvenni a Pénztárban lehet.
- **Napi zárások:** a lezárt napok, a várt és a megszámolt készpénzzel, az eltéréssel és a megjegyzéssel.

## 7. További oldalak

A **Statisztika** és az **Adminisztráció** (tanárok meghívása) később készül el.
