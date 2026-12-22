export default function PagePlaceholder({title, description}){
    return (
        <section className="page-placeholder">
            <h1 className="fs-1">
                {title}
            </h1>
            <p className="fs-5 text-body-secondary mb-0">
                {description || 'Ez az oldal még készül.'}
            </p>
        </section>
    )
}