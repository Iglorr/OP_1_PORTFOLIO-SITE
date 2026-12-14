import { Link } from 'react-router'
import { useApiData } from '../hooks/useApiData.js'
import { formatDate } from '../format.js'
import LaadStatus from '../components/LaadStatus.jsx'

function Blog() {
  const { data: blogs, loading, error, reload } = useApiData('/blogposts')
  const blogLijst = blogs || []
  
  return (
    <section className="pagina" aria-labelledby="blog-titel">
      <div className="pagina-kop"><h2 id="blog-titel">Mijn blog</h2></div>
      <p>Over wat ik bouw, leer en uitprobeer.</p>
      <LaadStatus loading={loading} error={error} reload={reload} />
      {!loading && !error && blogLijst.length === 0 && <p>Er zijn nog geen blogs gepubliceerd.</p>}
      <ul className="blog-lijst">
        {blogLijst.map(blog => (
          <li key={blog.id}>
            <article>
              <time className="bovenregel" dateTime={blog.date}>{formatDate(blog.date)}</time>
              <h3><Link to={'/blog/' + blog.id}>{blog.title}</Link></h3>
              <p className="kaart-samenvatting">{blog.text}</p>
              <Link className="tekst-link" to={'/blog/' + blog.id}>Lees verder →</Link>
            </article>
          </li>
        ))}
      </ul>
    </section>
  )
}

export default Blog
