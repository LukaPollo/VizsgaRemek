# Oktatási Pénzügykezelő (OP)

**Trello**: https://trello.com/b/elf2HtpA

### Trello Labels
* 🟢 `WebApp` (UI / Styling)
* 🟡 `WebApp` (Logic / API / Auth)
* 🔵 `DesktopApp`
* 🟣 `MobileApp`
* 🟠 `Server` & `Database`
* 🔴 `Testing / Bug`
* ⚪ `Docs / Assets`

## Fejlesztők

- **Luka Podiashvili** – web alkalmazás (frontend, backend) és PWA mobilalkalmazás (frontend, backend)
- **Molnár Patrik** – desktop alkalmazás (frontend, backend) és PWA mobilalkalmazás (frontend, backend)

A három kliens ugyanazt a szervert és adatbázist használja, ezért a backend nagy részét és a mobil PWA-t is közösen csináljuk.

## Mi ez és miért készül

Az iskolákban a pénzgyűjtés (gólyatábor, pólók, osztálykirándulás, osztálypénz) általában Excel-táblákban és kézi összesítésben történik. Ebből az lesz, hogy senki nem látja pontosan, ki fizetett, mi jár kinek, és kinél van épp a pénz. Az osztályfőnök, a pénzügyes és a diákok külön-külön vezetik ugyanazt az adatot.

Az OP ezt akarja egy helyre tenni. Egy kérelem a kiadástól a befizetésig, illetve a tárgy átvételéig végig követhető, és mindhárom felület ugyanazt az adatot mutatja. A cél, hogy ne kelljen kézzel egyeztetni a táblákat.

## Felépítés

Van egy központi szerver, és három kliens beszél vele:

- **Desktop (C#, Windows)** – a pénzügyes és a rendszergazda programja
- **Web (böngésző)** – az osztályfőnökök felülete
- **PWA (telefon)** – a diákok felülete

Minden kliens a REST API-n keresztül éri el az adatot, közvetlen adatbázis-kapcsolat nincs egyikben sem. A szerver minden kérésnél ellenőrzi a bejelentkezett felhasználót és a jogosultságát. Az osztályfőnök csak a saját osztályát éri el, a diák csak a saját adatait.

## Technológiák

### Szerver és adatbázis

Node.js + Express 5, MySQL (`mysql2`), Railway-en hosztolva. A táblák és jelenleg tesztadatok SQL fájlokban vannak a `Database` mappában. Hitelesítés JWT tokennel, jelszó hash-elés `bcryptjs`-szel, kérés-limitálás `express-rate-limit`-tel, CORS és `dotenv`. Az e-maileket (jelszó-visszaállítás, iskolaregisztráció) a Resend API-n keresztül küldi a `mailer.js`.

### WebApp (osztályfőnök)

React 19 + Vite 8, Bootstrap 5.3 és Bootstrap Icons, React Router. A saját stílusok sima CSS-ben vannak, világos és sötét témával. Jelenleg a főoldal, a tanári belépés, az elfelejtett jelszó és a tanári felület váza működik, a többi oldal még placeholder. Részletek a `WebApp/README.md`-ben.

### DesktopApp (pénzügyes, admin)

C# WinForms, .NET Framework 4.8, Newtonsoft.Json. A program `HttpClient`-tel hívja a szerver API-ját, és a Windows beépített PDF nyomtatójával készít bizonylatokat. Itt kezelik a diákokat, osztályokat, kérelmeket, a pénztárat és a tanévváltást.

### MobileApp (diák)

PWA, egyelőre még készül. A WebApp-pal azonos stackre épül: React 19 + Vite 8, React Router, Bootstrap 5.3 + Bootstrap Icons, sima JavaScript. A PWA részt a `vite-plugin-pwa` adja (manifest, service worker, offline app shell, telepíthetőség). Az API-t ugyanúgy `fetch`-csel és JWT tokennel éri el, a QR-kódot `react-qr-code` rajzolja ki. Web Push és aláírás később, ha kell.

### API

A szerver a `/api/v1` alatt ad REST végpontokat (auth, institutions, registrations, students, teachers, classes, school-years, requests, obligations, products, cashdesk, dashboard, health). A válaszok JSON-ben jönnek, a védett végpontok Bearer tokenes JWT-t várnak.

## Felületek és szerepkörök

| Felület | Kinek | Mit csinál |
|---|---|---|
| Desktop | Pénzügyes, rendszergazda | Kérelmek kiadása, befizetések és bizonylatok, készpénz leadás/zárás, diákok és osztályok, tanévváltás |
| Web | Osztályfőnök | Beszedés rögzítése, leadás, tárgyak kiosztása, osztálystatisztika |
| PWA | Diák | Mit kell fizetnie vagy rendelnie, befizetései, átvétel aláírása |

## A kérelem

Minden, amiért a diáktól pénzt vagy választ várunk, egy kérelem. Három típusa van:

| Típus | Példa | Mit csinál a diák |
|---|---|---|
| Fizetési | Gólyatábor, osztálypénz | Fizet |
| Rendelési | Póló, nyakkendő | Kiválasztja a tárgyat és a méretet, fizet, aláírja az átvételt |
| Kauciós | Szekrénykulcs, laptop | Kauciót fizet, aláír, tanév végén visszaadja a tárgyat |

<sub>README verzió: 1.2</sub>
