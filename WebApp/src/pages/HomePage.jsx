import { Link } from 'react-router-dom'

export default function HomePage() {
  return (
    <main>
      <section className="hero bg-primary text-white">
        <div className="container">
          <div className="row align-items-center g-4">
            <div className="col-lg-6">
              <h1 className="display-4 fw-bold lh-1">Az iskolai pénzgyűjtés, végre egy helyen</h1>
              <p className="hero-text mt-3">
                Gólyatábor, iskolapóló, szekrénykulcs-kaució: a pénzügyes kiadja a kérelmet, az
                osztályfőnök látja, ki fizetett, a diák pedig a telefonján követi a tartozását és
                átveszi a tárgyát. Excel-táblák és kézi összesítés nélkül.
              </p>
              <div className="d-flex flex-wrap gap-3 mt-4">
                <Link className="btn btn-light" to="/admin">
                  Iskolánk csatlakozna
                </Link>
                <a className="btn btn-outline-light" href="#hogyan">
                  Hogyan működik?
                </a>
              </div>
            </div>

            <div className="col-lg-6">
              <div
                className="flow bg-white text-dark rounded-5 p-4 shadow-lg"
                aria-label="Példa: egy kérelem útja"
              >
                <h3 className="h6 font-inter text-secondary fw-semibold mb-3">
                  Gólyatábor 2027 · 9.A · 25 000 Ft / fő
                </h3>

                <div className="row align-items-center g-2 py-2 py-lg-3 border-top">
                  <div className="col-auto">
                    <span className="avatar rounded-circle fw-bold d-flex align-items-center justify-content-center flex-shrink-0">
                      KA
                    </span>
                  </div>
                  <div className="col">
                    <b className="d-block">Kiss Anna</b>
                    <small className="text-secondary">
                      10 000 Ft készpénz · 5 000 Ft utalás
                    </small>
                  </div>
                  <div className="col-12 col-sm-auto ps-5 ps-sm-0">
                    <span className="badge rounded-pill t-o fw-semibold">Részben fizetett</span>
                  </div>
                </div>

                <div className="row align-items-center g-2 py-2 py-lg-3 border-top">
                  <div className="col-auto">
                    <span className="avatar rounded-circle fw-bold d-flex align-items-center justify-content-center flex-shrink-0">
                      NB
                    </span>
                  </div>
                  <div className="col">
                    <b className="d-block">Nagy Bence</b>
                    <small className="text-secondary">25 000 Ft az ofőnél</small>
                  </div>
                  <div className="col-12 col-sm-auto ps-5 ps-sm-0">
                    <span className="badge rounded-pill t-p fw-semibold">Ofőnél</span>
                  </div>
                </div>

                <div className="row align-items-center g-2 py-2 py-lg-3 border-top">
                  <div className="col-auto">
                    <span className="avatar rounded-circle fw-bold d-flex align-items-center justify-content-center flex-shrink-0">
                      SM
                    </span>
                  </div>
                  <div className="col">
                    <b className="d-block">Szabó Márk</b>
                    <small className="text-secondary">
                      pénztárban fizetve, bizonylat: 2026/000418
                    </small>
                  </div>
                  <div className="col-12 col-sm-auto ps-5 ps-sm-0">
                    <span className="badge rounded-pill t-g fw-semibold">Fizetett</span>
                  </div>
                </div>

                <div className="row align-items-center g-2 py-2 py-lg-3 border-top">
                  <div className="col-auto">
                    <span className="avatar rounded-circle fw-bold d-flex align-items-center justify-content-center flex-shrink-0">
                      TL
                    </span>
                  </div>
                  <div className="col">
                    <b className="d-block">Tóth Lili</b>
                    <small className="text-secondary">határidő: 2027. 02. 15.</small>
                  </div>
                  <div className="col-12 col-sm-auto ps-5 ps-sm-0">
                    <span className="badge rounded-pill t-r fw-semibold">Nyitott</span>
                  </div>
                </div>

                <p className="small text-secondary mt-3 mb-0">Példaadatok</p>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section className="band">
        <div className="container">
          <div className="row">
            <div className="col-lg-10 col-xl-8">
              <h2 className="fs-1">Kinek mit ad?</h2>
              <p className="text-body-secondary mb-4">
                Mindhárom felület ugyanazt az adatot látja, valós időben. Mindenki csak azt, amihez
                joga van.
              </p>
            </div>
          </div>

          <div className="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
            <article className="card h-100 p-4 gap-3">
              <span className="icon-box">
                <svg
                  width="24"
                  height="24"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  aria-hidden="true"
                >
                  <rect x="6" y="2" width="12" height="20" rx="3" />
                  <path d="M11 18h2" />
                </svg>
              </span>
              <h3 className="fs-4 mb-0">Diákoknak</h3>
              <p className="text-body-secondary mb-0">
                Telefonos alkalmazás, telepítés áruház nélkül.
              </p>
              <ul className="mb-0 ps-4">
                <li>mennyit kell fizetni, és meddig</li>
                <li>rendelés (póló, jegyzet, kulcs)</li>
                <li>QR-kód a pénztárhoz</li>
                <li>a tárgyak átvételének aláírása</li>
              </ul>
              <Link className="btn btn-primary mt-auto align-self-start" to="/diak">
                Diák oldal
              </Link>
            </article>

            <article className="card h-100 p-4 gap-3">
              <span className="icon-box">
                <svg
                  width="24"
                  height="24"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  aria-hidden="true"
                >
                  <path d="M3 9l9-5 9 5-9 5-9-5z" />
                  <path d="M7 11v5c3 2 7 2 10 0v-5" />
                </svg>
              </span>
              <h3 className="fs-4 mb-0">Tanároknak</h3>
              <p className="text-body-secondary mb-0">
                Webes felület az osztályfőnököknek, telefonról is.
              </p>
              <ul className="mb-0 ps-4">
                <li>ki fizetett az osztályból</li>
                <li>készpénz átvétele a diákoktól</li>
                <li>tárgyak kiosztása</li>
                <li>visszafizetések követése</li>
              </ul>
              <Link className="btn btn-primary mt-auto align-self-start" to="/tanar">
                Tanár oldal
              </Link>
            </article>

            <article className="card h-100 p-4 gap-3">
              <span className="icon-box">
                <svg
                  width="24"
                  height="24"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  aria-hidden="true"
                >
                  <rect x="3" y="4" width="18" height="13" rx="2" />
                  <path d="M8 21h8M12 17v4" />
                </svg>
              </span>
              <h3 className="fs-4 mb-0">Iskoláknak</h3>
              <p className="text-body-secondary mb-0">
                Windowsos program a pénzügyesnek és a rendszergazdának.
              </p>
              <ul className="mb-0 ps-4">
                <li>diákok, osztályok, tanévváltás</li>
                <li>kérelmek kiadása és követése</li>
                <li>pénztár, bizonylat</li>
                <li>tárgykatalógus, rendelések</li>
              </ul>
              <Link className="btn btn-primary mt-auto align-self-start" to="/admin">
                Letöltés és regisztráció
              </Link>
            </article>
          </div>
        </div>
      </section>

      <section className="band bg-soft" id="hogyan">
        <div className="container">
          <div className="row">
            <div className="col-lg-10 col-xl-8">
              <h2 className="fs-1">Egy kérelem útja</h2>
              <p className="text-body-secondary mb-4">
                A kiadástól a bizonylatig, illetve a tárgy átvételéig végig követhető, kézi
                egyeztetés nélkül.
              </p>
            </div>
          </div>

          <div className="row row-cols-1 row-cols-sm-2 row-cols-lg-4 g-3">
            <div className="border-top border-4 border-primary pt-3">
              <b className="d-block fs-5 mb-1">1. Kiadás</b>
              <p className="text-body-secondary mb-0">
                A pénzügyes létrehozza a kérelmet, kiválasztja az osztályokat, és megnyitja.
              </p>
            </div>
            <div className="border-top border-4 border-primary pt-3">
              <b className="d-block fs-5 mb-1">2. Értesítés</b>
              <p className="text-body-secondary mb-0">
                A diákok és az osztályfőnökök azonnal látják, mennyit kell fizetni és meddig.
              </p>
            </div>
            <div className="border-top border-4 border-primary pt-3">
              <b className="d-block fs-5 mb-1">3. Fizetés</b>
              <p className="text-body-secondary mb-0">
                Készpénz a pénztárban vagy az ofőnél, illetve utalás. Részletekben is lehet.
              </p>
            </div>
            <div className="border-top border-4 border-primary pt-3">
              <b className="d-block fs-5 mb-1">4. Tárgy átadása</b>
              <p className="text-body-secondary mb-0">
                A tárgy beérkezik, az ofő kiosztja, a diák a telefonján aláírja az átvételt.
              </p>
            </div>
          </div>
        </div>
      </section>

      <section className="band">
        <div className="container">
          <div className="row">
            <div className="col-lg-10 col-xl-8">
              <h2 className="fs-1">Háromféle kérelem</h2>
              <p className="text-body-secondary mb-4">
                Minden, amiért az iskola pénzt gyűjt, beleillik valamelyikbe.
              </p>
            </div>
          </div>

          <div className="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">
            <div className="card h-100 p-4">
              <h3 className="fs-5 mb-1">Fizetési</h3>
              <p className="text-body-secondary mb-3">Mindenki ugyanannyit fizet.</p>
              <div className="bg-soft rounded-2 p-3 small">
                Gólyatábor 2027 · 25 000 Ft / fő
              </div>
            </div>
            <div className="card h-100 p-4">
              <h3 className="fs-5 mb-1">Rendelési</h3>
              <p className="text-body-secondary mb-3">
                A diák választja ki, mit és hány darabot kér.
              </p>
              <div className="bg-soft rounded-2 p-3 small">
                Iskolapóló XS–6XL · 4 500 Ft, nyakkendő 2 500 Ft
              </div>
            </div>
            <div className="card h-100 p-4">
              <h3 className="fs-5 mb-1">Kauciós</h3>
              <p className="text-body-secondary mb-3">
                Kaució egy tárgyért, amit vissza kell hozni.
              </p>
              <div className="bg-soft rounded-2 p-3 small">Szekrénykulcs · 3 000 Ft kaució</div>
            </div>
          </div>
        </div>
      </section>

      <section className="band bg-soft">
        <div className="container">
          <div className="row justify-content-center">
            <div className="col-lg-10 col-xl-8">
              <h2 className="fs-1">Gyakori kérdések</h2>
              <details className="border-bottom py-3">
                <summary className="fw-semibold">
                  Kell-e a diáknak alkalmazást letöltenie az áruházból?
                </summary>
                <p className="text-body-secondary mt-2 mb-0">
                  Nem. Az alkalmazás a böngészőből telepíthető a kezdőképernyőre, Androidon és
                  iPhone-on is.
                </p>
              </details>
              <details className="border-bottom py-3">
                <summary className="fw-semibold">Hogyan kap fiókot a diák?</summary>
                <p className="text-body-secondary mt-2 mb-0">
                  Az iskola kinyomtatott meghívókódot ad neki, ezzel regisztrál a diák oldalon.
                </p>
              </details>
              <details className="border-bottom py-3">
                <summary className="fw-semibold">Ki láthatja a diákok adatait?</summary>
                <p className="text-body-secondary mt-2 mb-0">
                  A diák csak a sajátját, az osztályfőnök csak a saját osztályáét, a pénzügyes az
                  egész iskoláét. Minden iskola adatai el vannak különítve.
                </p>
              </details>
              <details className="border-bottom py-3">
                <summary className="fw-semibold">Lehet részletekben fizetni?</summary>
                <p className="text-body-secondary mt-2 mb-0">
                  Igen, a határidőig akár több részletben, készpénzzel és utalással vegyesen is.
                </p>
              </details>
            </div>
          </div>
        </div>
      </section>
    </main>
  )
}
