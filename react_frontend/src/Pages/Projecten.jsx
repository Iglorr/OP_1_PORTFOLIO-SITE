import { useState } from 'react'
import { Link } from 'react-router'
import { useApiData } from '../hooks/useApiData.js'
import LaadStatus from '../components/LaadStatus.jsx'
import ProjectAfbeelding from '../components/ProjectAfbeelding.jsx'
import './Projecten.css'

function Projecten() {
  const { data: projecten, loading, error, reload } = useApiData('/projects')
  const [categorie, setCategorie] = useState('')

  function filterProjecten(value) {
    setCategorie(categorie === value ? '' : value)
  }

  const zichtbaar = (projecten || []).filter(project =>
    categorie === '' || project.category.toLowerCase().trim() === categorie
  )

  return (
    <section className="projecten-pagina" aria-labelledby="projecten-titel">
      <div className="pagina-kop">
        <h2 id="projecten-titel">Mijn projecten</h2>
        <div className="filter-knoppen" aria-label="Filter op categorie">
          <button type="button" aria-pressed={categorie === 'personal'} onClick={() => filterProjecten('personal')}>Personal</button>
          <button type="button" aria-pressed={categorie === 'school'} onClick={() => filterProjecten('school')}>School</button>
        </div>
      </div>
      <p>Wat ik maak voor school en in mijn eigen tijd. Klik nogmaals op een actief filter om alles te tonen.</p>
      <LaadStatus loading={loading} error={error} reload={reload} />
      {!loading && !error && (
        <>
          <p role="status">{zichtbaar.length} projecten · {categorie || 'alle categorieën'}</p>
          {zichtbaar.length === 0 && <p>Er staan nog geen projecten in deze selectie.</p>}
          <ul className="projecten-lijst">
            {zichtbaar.map(project => (
              <li key={project.id}>
                <article className="project-kaart">
                  <ProjectAfbeelding image={project.image} altText={project.altText} />
                  <p className="project-categorie">{project.category}</p>
                  <h3><Link to={'/projecten/' + project.id}>{project.name}</Link></h3>
                  <p className="kaart-samenvatting">{project.description}</p>
                  <Link className="tekst-link" to={'/projecten/' + project.id}>Bekijk project →</Link>
                </article>
              </li>
            ))}
          </ul>
        </>
      )}
    </section>
  )
}

export default Projecten
