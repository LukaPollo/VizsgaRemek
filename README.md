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

A három kliens egy közös szervert és egy közös adatbázist használ, ezért a backend jelentős része, valamint a mobil PWA fejlesztése is közös munka a két fejlesztő között.

## A projekt

### Miért készül

Az iskolai pénzgyűjtés (gólyatábor, pólók, osztálykirándulás, osztálypénz) jellemzően osztályonkénti Excel-táblákban és kézi összesítésben zajlik. Nincs egységes rálátás arra, ki fizetett, kinél van még pénz, és mi jár kinek – az osztályfőnök, a gazdasági ügyintéző és a diákok sosem látják ugyanazt az adatot ugyanabban a pillanatban.

### Célja

Az OP egy olyan iskolai pénzügy- és tárgykezelő rendszer, amely a diákoktól beszedett pénzt és a számukra kiosztott tárgyakat egyetlen, valós időben frissülő adatbázisban tartja, három felületen keresztül. A cél, hogy egy kérelem (fizetés, rendelés vagy kaució) a kiadásától a bizonylatig, illetve a tárgy átvételéig és aláírásáig végig, kézi egyeztetés nélkül követhető legyen.

## Architektúra

Egy központi szerver és három kliens épül rá, mindegyik ugyanazt az adatot éri el HTTPS-en (REST) és WebSocketen keresztül:

- **Desktop (C#, Windows)** – a gazdasági ügyintéző és a rendszergazda munkahelye
- **Web (böngésző, mobilbarát)** – az osztályfőnökök felülete
- **PWA (telefonos app)** – a diákok (és opcionálisan a szülők) felülete

Mivel a szerver az internetről is elérhető, minden kérést jogosultság szerint szűr: az osztályfőnök csak a saját osztálya, a diák csak a saját adatait kapja meg.

## Technológiák

**Szerver**
Node.js, Express, TypeScript, Prisma, Zod, Socket.IO – típusos adatséma, amelyből az API-leírás generálható, és valós idejű eseménykezelés. MySQL – több kliens egyidejű írásához és tranzakciókhoz.

**Web (osztályfőnök)**
Vue 3 / React + Vite, TypeScript, Tailwind CSS – gyors, mobilbarát felület, amely PWA-ként is telepíthető.

**Desktop (pénzügyes, admin)**
C# (.NET Framework), WinForms + Guna.UI2, SocketIOClient, QuestPDF, ClosedXML – modern megjelenés kész vezérlőkkel, egyszerű bizonylat- (PDF) és Excel-export.

**PWA (diák)**
Vue 3 / React + Vite, Service Worker, Web Push – egy kódbázis telefonra és gépre is, telepíthető és offline is használható.

**Közös**
OpenAPI 3.1, Docker Compose, GitHub Actions – egy szerződés mindhárom kliensnek, egy paranccsal induló szerver, automatikus build és teszt.

## Adatbázis és API

A MySQL adatbázist Railway-n hosztoljuk: a szerver innen érhető el felhőből, így sem a fejlesztés, sem a vizsgai bemutató nem függ egy helyi gép futásától.

A szerver egyetlen verziózott REST API-t ad ki (`/api/v1`), ezt hívja mindhárom kliens – nincs külön adatbázis-kapcsolat egyik oldalon sem. A hitelesítés JWT tokennel történik, a listázó végpontok közös szűrő- és lapozási paramétereket (osztály, kérelem, fizetési mód, állapot) fogadnak, a pénzt vagy tárgyat mozgató műveletek pedig Idempotency-Key fejléccel védettek, hogy egy hálózati hiba utáni ismételt kérés ne hozzon létre duplikációt. A valós idejű frissítést a REST mellett egy WebSocket-csatorna adja: a szerver szerepkör szerinti szobákba küldi az eseményeket, így a desktop, a web és a PWA néhány másodpercen belül ugyanazt az állapotot látja.

## Felületek és szerepkörök

| Felület | Kinek | Fő feladat |
|---|---|---|
| Desktop | Pénzügyes, rendszergazda | Kérelmek kiadása, befizetések és bizonylatok, statisztika, adminisztráció |
| Web | Osztályfőnök | Beszedés rögzítése, leadás, kiosztás, emlékeztetés, osztálystatisztika |
| PWA | Diák (és szülő) | Mit kell fizetnie vagy rendelnie, befizetései, átvétel aláírása |

## A kérelem – a rendszer központi fogalma

Minden, amit a diáktól pénzben vagy válaszban várunk, egy kérelem, amelynek három típusa van:

| Típus | Példa | Mit csinál a diák |
|---|---|---|
| Fizetési | Gólyatábor, osztálypénz | Fizet; ha szükséges, előbb jelentkezik |
| Rendelési | Póló, nyakkendő | Kiválasztja a tárgyat és méretet, fizet, aláírja az átvételt |
| Kauciós | Szekrénykulcs, laptop | Kauciót fizet, aláír, tanév végén visszaadja |

<sub>README verzió: 1.0</sub>
