import { Link, useParams } from 'react-router'
import { useApiData } from '../hooks/useApiData.js'
import { formatDate, webLink } from '../format.js'
import LaadStatus from '../components/LaadStatus.jsx'

function BlogDetail() {
  const { id } = useParams()
  const { data: blog, loading, error, reload } = useApiData('/blogposts/' + id)
  return (
    <section className="pagina detail-pagina">
      <Link className="tekst-link" to="/blog">← Alle blogs</Link>
      <LaadStatus loading={loading} error={error} reload={reload} />
      {blog && (
        <article>
          <p className="bovenregel"><time dateTime={blog.date}>{formatDate(blog.date)}</time></p>
          <h2>{blog.title}</h2>
          <div className="lange-tekst">{blog.text}</div>
          {blog.sources.length > 0 && (
            <details className="blog-bronnen">
              <summary>Bronnen bekijken ({blog.sources.length})</summary>
              <ul>
                {blog.sources.map((bron, index) => (
                  <li key={index}>
                    {webLink(bron.url) ? <a href={webLink(bron.url)} target="_blank" rel="noreferrer">{bron.title} ↗</a> : <span>{bron.title}</span>}
                  </li>
                ))}
              </ul>
            </details>
          )}
        </article>
      )}
    </section>
  )
}

export default BlogDetail
