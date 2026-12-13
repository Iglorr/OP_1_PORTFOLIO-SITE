import { Link, useParams } from 'react-router'
import { useApiData } from '../hooks/useApiData.js'
import { formatDate, webLink } from '../format.js'
import LaadStatus from '../components/LaadStatus.jsx'
import ProjectAfbeelding from '../components/ProjectAfbeelding.jsx'

function ProjectDetail() {
  const { id } = useParams()
  const { data: project, loading, error, reload } = useApiData('/projects/' + id)
  return (
    <section className="pagina detail-pagina">
      <Link className="tekst-link" to="/projecten">← Alle projecten</Link>
      <LaadStatus loading={loading} error={error} reload={reload} />
      {project && (
        <article>
          <p className="bovenregel">{project.category} · <time dateTime={project.date}>{formatDate(project.date)}</time></p>
          <h2>{project.name}</h2>
          <ProjectAfbeelding image={project.image} altText={project.altText} />
          <p className="lange-tekst">{project.description}</p>
          {webLink(project.gitHubUrl) && <a className="knop" href={webLink(project.gitHubUrl)} target="_blank" rel="noreferrer">Bekijk op GitHub ↗</a>}
        </article>
      )}
    </section>
  )
}

export default ProjectDetail
