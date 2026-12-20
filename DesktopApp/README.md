# OP Desktop – a pénzügyes és az admin alkalmazása

A desktop alkalmazás az iskola gazdasági ügyintézőjének (pénzügyes) és a rendszergazdának (admin) a munkahelye. Itt kezelik a diákokat és az osztályokat, itt adják ki a kérelmeket (fizetés, rendelés, kaució), és itt rögzítik a befizetéseket. Az adatokat a közös szervertől kapja, saját adatbázisa nincs.

Fejlesztő: **Molnár Patrik**

---

## Technológia

| | |
|---|---|
| Nyelv, keretrendszer | C#, **WinForms, .NET Framework 4.8** |
| Vezérlők | csak beépített WinForms vezérlők, külső UI-könyvtár nélkül |
| Csomag | `Newtonsoft.Json` (JSON feldolgozás) |
| Kapcsolat | HTTPS REST a szerverrel (`HttpClient`), JWT tokennel |

A WinForms és a beépített vezérlők azért, mert egyszerűek, és a vizsgán minden sor megvédhető. A modern kinézet a `Segedek` osztály metódusaiból jön (lekerekítés, keretes mezők, helyőrző szöveg), nem külső könyvtárból.

---

## Futtatás

1. Nyisd meg a `DesktopApp.sln`-t Visual Studio 2022-ben.
2. A NuGet-csomagok (Newtonsoft.Json) első fordításkor maguktól letöltődnek.
3. **Build → Rebuild Solution**, majd **Start**.

A szerver címe az `App.config`-ban van:

```xml
<add key="ApiUrl" value="https://api.oktatasipenzugykezelo.hu/api/v1" />
```

Helyi szerverrel való fejlesztéshez írd át például `http://localhost:3000/api/v1`-re.

---

## Mappaszerkezet

```
DesktopApp/
  Program.cs            belépési pont, a LoginForm indítása, globális hibakezelés
  App.config            a szerver címe (ApiUrl)
  Assets/               ikon
  DTO/                  a szerver válaszainak osztályai
    Kozos/              BelepesValasz, Felhasznalo, Intezmeny, SzerverValasz
    Diakok/             Diak, Osztaly, Tanar, CsvSor, MeghivoSor, OsztalyLeptetes
    Kerelmek/           Kerelem, Kotelezettseg, KerelemTetel, Termek, Valtozat,
                        RendelesSor, RendelesOsszesito, TargyHaladas
  Forms/                ablakok
    MainForm            főablak: oldalsáv + az aktuális oldal
    Belepes/            LoginForm, RegisztracioForm, JelszoForm, MeghivoForm
    Diakok/             DiakForm, OsztalyForm, ArchivalasForm, CsvImportForm,
                        FiokGeneralasForm, UjJelszoForm, TanevvaltasForm
    Kerelmek/           KerelemForm, KedvezmenyForm, RendelesForm,
                        KatalogusForm, TargyForm
  Pages/                a főablak oldalai (UserControl)
                        IranyitopultPage, DiakokPage, KerelmekPage, PenztarPage
  Services/
    ApiKliens.cs        minden szerverhívás egy helyen
    Munkamenet.cs       a bejelentkezett felhasználó, az iskola, a tanév, a token
    Segedek.cs          közös megjelenítési segédmetódusok
```

A névterek nem követik az almappákat: minden DTO a `DesktopApp.DTO`, minden ablak a `DesktopApp.Forms` névtérben van. Így egy fájl áthelyezése nem igényel kódmódosítást.

---

## Hogyan épül fel

### Ablakok és oldalak

- **LoginForm**: bejelentkezés (iskola, e-mail, jelszó), innen nyílik az iskola regisztrációja, a meghívókód beváltása és az elfelejtett jelszó.
- **MainForm**: bal oldalon a menü, jobbra a kiválasztott oldal. Az oldalak `UserControl`-ok a `Pages` mappában; a MainForm mindig csak egyet mutat.
- A felugró ablakok (`Forms/…`) modálisak (`ShowDialog`). Ha `DialogResult.OK`-val zárulnak, a hívó oldal újratölti az adatait a szerverről.

### Kommunikáció a szerverrel

Minden hívás az `ApiKliens` osztályon keresztül megy, a többi fájl nem használ `HttpClient`-et.

- Négy alap metódus: `Get`, `Post`, `Put`, `Delete`. A küldött adatot camelCase JSON-ná alakítja, a választ a `ValaszFeldolgozasa` ellenőrzi.
- Hibánál a szerver `{ "error": "…" }` szövegét dobja tovább kivételként, ezt az ablakok `MessageBox`-ban vagy piros feliratban mutatják.
- **401** esetén (lejárt token) kijelentkeztet, és visszadob a bejelentkezéshez.
- A token a `Munkamenet`-ben van, és minden kérés `Authorization: Bearer …` fejlécet kap.
- Az aszinkron hívások `async` / `await`-tel futnak, így a felület betöltés közben sem fagy le. Egy oldalon a kérések egymás után mennek ki, nem párhuzamosan (lásd: Ismert korlátok).

### Közös megjelenés (`Segedek`)

| Metódus | Mire való |
|---|---|
| `Mezo(txt, magassag)` | a `TextBox`-ot keretes panelbe teszi (a mező a panelbe kerül, ezért `txt.Parent` a keret) |
| `Helyorzo(txt, szoveg)` | szürke helyőrző szöveg üres mezőben |
| `Lekerekit(control, sugar)` | lekerekített sarkú panel, gomb |
| `Lista(comboBox)` | egységes kinézetű lenyíló lista |
| `LetiltottSzin(gomb, szin)` | letiltott gomb színe |
| `Monogram(nev)`, `Kor(control)` | a jobb felső kör a felhasználó monogramjával |

---

## Funkciók

| Oldal | Állapot | Mit tud |
|---|---|---|
| **Diákok és osztályok** | kész | osztályfa évfolyamokkal, diákok keresése, új diák, szerkesztés, archiválás, törlés, CSV import, app fiókok generálása (meghívókóddal), új jelszó, tanévváltás, hátralék diákonként |
| **Kérelmek** | kész | fizetési, rendelési és kauciós kérelmek; piszkozat → nyitott → lezárt / visszavont; tárgykatalógus változatokkal; kedvezmény és elengedés; rendelés rögzítése; rendelések összesítése osztályonként; tárgyak útja (beérkezés, átadás ofőnek); kaució visszavétele, elveszett tárgy; visszafizetés visszavont kérelemnél; lejárt határidő és késés jelzése |
| **Pénztár** | csak kinézet | következő feladat: befizetés rögzítése készpénzzel és utalással, bizonylat |
| **Irányítópult** | csak kinézet | később: összesítők |
| Adminisztráció, Pénzügyek, Statisztika | még nincs | |

A részletes működés, az állapotok és a döntések indoklása: [`Documents/OP_dontesek_es_elteresek.md`](../Documents/OP_dontesek_es_elteresek.md).

---

## Kódolási szabályok

- Magyar elnevezések (`KerelmekBetoltese`, `lblDiakDarab`), a vezérlők előtagja a típusuk: `btn`, `lbl`, `txt`, `cmb`, `chk`, `rdo`, `dgv`, `pnl`, `flp`, `tsmi`, `cms`.
- Egyszerű, olvasható kód: lambda és `?:` megengedett, kommentek nincsenek, a neveknek kell beszélniük.
- Az ablakok kinézete a Designerben készül; kódból csak az állítódik, ami adattól függ (láthatóság, szöveg, szín).
- A pénzösszegek mindig `int` forintban, magyar formázással: `osszeg.ToString("N0", magyar) + " Ft"`.
- A szerver dönt mindenről, ami szabály (például a maximális kedvezmény); a desktop csak megjeleníti és előre jelzi.

---

## Ismert korlátok

- A szerver a **Railway**-en fut, amelynek proxyja néha elejt egy választ („400 upstream error”), ha egyszerre több kérés megy ki. Ezért a Kérelmek oldal egymás után tölti be az adatait, és csak akkor, ha másik kérelmet választanak.
- A lejárt határidőt és a késést a desktop a gép dátumából számolja; az adatbázisban ez nem tárolódik.
- Tesztadatok: `Database/teszt/` (új vagy meglévő iskolához, és a törlésük). Éles használat előtt törölni kell őket.
