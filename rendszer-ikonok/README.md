# LAPÉP 2.0 – alkalmazásikonok

Közös jel: pénzeszsák (a régi LAPÉP ikonból) pipával. A háttérszín jelöli, melyik alkalmazásról van szó.

| Alkalmazás | Szín | Mappa |
| --- | --- | --- |
| Desktop (pénzügyes) | zöld `#15803D` | `desktop/` |
| Web (osztályfőnök) | kék `#1D4ED8` | `web/` |
| Diák app (PWA) | narancs `#EA580C` | `app/` |

Minden mappában van egy `*.svg` mesterfájl. Ha változtatni kell az ikonon, ezt szerkesszétek, és ebből generáljátok újra a PNG-ket.

## Desktop (WPF)

- `lapep-desktop.ico` – 16, 20, 24, 32, 40, 48, 64, 128, 256 px
- A `.csproj`-ba:

```xml
<PropertyGroup>
  <ApplicationIcon>Assets\lapep-desktop.ico</ApplicationIcon>
</PropertyGroup>
```

- Ablakikonnak: `<Window Icon="Assets/lapep-desktop.ico" ...>`
- A telepítőhöz (MSIX/Inno Setup) a `png/` mappa méretei használhatók.

## Web és diák app (PWA)

A `web/` és az `app/` mappa tartalmát a `public/` mappába kell tenni.

`index.html` `<head>`:

```html
<link rel="icon" href="/favicon.svg" type="image/svg+xml">
<link rel="icon" href="/favicon.ico" sizes="32x32">
<link rel="apple-touch-icon" href="/apple-touch-icon.png">
<meta name="theme-color" content="#EA580C"> <!-- web: #1D4ED8 -->
```

`manifest.webmanifest`:

```json
{
  "name": "LAPÉP Diák",
  "short_name": "LAPÉP",
  "theme_color": "#EA580C",
  "background_color": "#FFFFFF",
  "display": "standalone",
  "icons": [
    { "src": "/icon-192.png", "sizes": "192x192", "type": "image/png" },
    { "src": "/icon-512.png", "sizes": "512x512", "type": "image/png" },
    { "src": "/icon-maskable-192.png", "sizes": "192x192", "type": "image/png", "purpose": "maskable" },
    { "src": "/icon-maskable-512.png", "sizes": "512x512", "type": "image/png", "purpose": "maskable" }
  ]
}
```

A webnél a név legyen „LAPÉP Osztályfőnök”, a szín `#1D4ED8`.

A `maskable` változat teljes négyzet, a jel a középső 80%-on belül van, így az Android bármilyen formára vághatja.
