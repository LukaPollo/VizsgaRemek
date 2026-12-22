export default function PagePlaceholder({ title, description }) {
  let text = description
  if (!text) {
    text = 'Ez az oldal még készül.'
  }

  return (
    <section className="page-placeholder">
      <h1 className="fs-1">{title}</h1>
      <p className="fs-5 text-body-secondary mb-0">{text}</p>
    </section>
  )
}
