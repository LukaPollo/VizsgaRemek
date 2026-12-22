import { Link } from 'react-router-dom'

export default function NotFoundPage() {
  return (
    <section className="band text-center">
      <div className="container">
        <div className="big404">404</div>
        <h1 className="fs-2 my-2">Ez az oldal nem létezik</h1>
        <p className="text-body-secondary">
          Lehet, hogy elírtad a címet, vagy a link már nem érvényes.
        </p>
        <div className="d-flex gap-3 justify-content-center flex-wrap mt-4">
          <Link className="btn btn-primary" to="/">
            Főoldal
          </Link>
          <Link className="btn" to="/tanar/belepes">
            Tanári belépés
          </Link>
        </div>
      </div>
    </section>
  )
}