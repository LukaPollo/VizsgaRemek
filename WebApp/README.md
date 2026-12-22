# WebApp

A tanári felület React + Vite alapon, Bootstrap stílusokkal.

## Indítás

```bash
npm install
npm run dev
```

Az oldal a http://localhost:5173 cimen fut.

A backend alapbol a `http://localhost:3000/api/v1` cimen van. Ha mashol fut, `.env` fajlba kell írni:

```
VITE_API_URL=http://localhost:3000/api/v1
```

Egyeb parancsok: `npm run build`, `npm run lint`.

## Mi van kész

Működik a főoldal, a tanári belépés, az elfelejtett jelszó és a tanári felület váza. A többi oldal egyelőre placeholder.
