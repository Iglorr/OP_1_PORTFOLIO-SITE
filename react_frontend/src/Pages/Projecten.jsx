import { useState } from 'react'
import { Link } from 'react-router'
import { useApiData } from '../hooks/useApiData.js'
import LaadStatus from '../components/LaadStatus.jsx'
import ProjectAfbeelding from '../components/ProjectAfbeelding.jsx'
import './Projecten.css'

function Projecten() {
  const { data: projecten, loading, error, reload } = useApiData('/projects')
  const [categorie, setCategorie] = useState('school')

  const gefilterdeProjecten = (projecten || []).filter(project => {
    return project.category === categorie
  })

  return (
    <section className="projecten-pagina" aria-labelledby="projecten-titel">
      <div className="pagina-kop">
        <h2 id="projecten-titel">Mijn projecten</h2>
        <div className="filter-knoppen" aria-label="Filter op categorie">
          <button type="button" aria-pressed={categorie === 'personal'} onClick={() => setCategorie('personal')}>Personal</button>
          <button type="button" aria-pressed={categorie === 'school'} onClick={() => setCategorie('school')}>School</button>
        </div>
      </div>
      <p>Wat ik maak voor school en in mijn eigen tijd. Kies Personal of School.</p>
      <LaadStatus loading={loading} error={error} reload={reload} />
      {!loading && !error && (

        <>
          <p role="status">{gefilterdeProjecten.length} projecten · {categorie}</p>
          {gefilterdeProjecten.length === 0 && <p>Er staan nog niks man..</p>}
          <ul className="projecten-lijst">
            {gefilterdeProjecten.map(project => (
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
