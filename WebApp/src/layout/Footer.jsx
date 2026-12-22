import { Link } from 'react-router-dom'

export default function Footer() {
  return (
    <footer className="footer">
      <div className="container">
        <div className="row g-4 py-5">
          <div className="col-12 col-sm-6 col-lg-3">
            <b className="d-block text-white mb-2">Oktatási Pénzügykezelő</b>
            Iskolai pénz- és tárgykezelő rendszer.
          </div>
          <div className="col-12 col-sm-6 col-lg-3">
            <b className="d-block text-white mb-2">Felületek</b>
            <Link className="d-block py-1" to="/diak">
              Diákoknak
            </Link>
            <Link className="d-block py-1" to="/tanar">
              Tanároknak
            </Link>
            <Link className="d-block py-1" to="/admin">
              Iskoláknak
            </Link>
          </div>
          <div className="col-12 col-sm-6 col-lg-3">
            <b className="d-block text-white mb-2">Jogi</b>
            <Link className="d-block py-1" to="/adatvedelem">
              Adatvédelmi tájékoztató
            </Link>
            <Link className="d-block py-1" to="/feltetelek">
              Felhasználási feltételek
            </Link>
            <Link className="d-block py-1" to="/bizonylat">
              Bizonylat ellenőrzése
            </Link>
          </div>
          <div className="col-12 col-sm-6 col-lg-3">
            <b className="d-block text-white mb-2">Kapcsolat</b>
            <a href="mailto:info@oktatasipenzugykezelo.hu">info@oktatasipenzugykezelo.hu</a>
          </div>
          <div className="col-12">
            <small className="footer-note d-block border-top pt-3">
              Vizsgaremek · Podiashvili Luka, Molnár Patrik · 2026
            </small>
          </div>
        </div>
      </div>
    </footer>
  )
}
