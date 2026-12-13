import { useEffect, useState } from 'react'
import { apiRequest } from '../../api.js'

const leegProject = { name: '', description: '', category: 'school', gitHubUrl: '', image: '', altText: '' }

function ProjectBeheer() {
  const [projecten, setProjecten] = useState([])
  const [formulier, setFormulier] = useState(leegProject)
  const [editId, setEditId] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [melding, setMelding] = useState('')

  useEffect(() => {
    let active = true
    apiRequest('/projects')
      .then(data => { if (active) setProjecten(data) })
      .catch(error => { if (active) setError(error.message) })
      .finally(() => { if (active) setLoading(false) })
    return () => { active = false }
  }, [])

  async function vernieuwLijst() {
    setLoading(true)
    setError('')
    try {
      setProjecten(await apiRequest('/projects'))
    } catch (error) {
      setError(error.message)
    } finally {
      setLoading(false)
    }
  }

  function wijzigVeld(event) {
    setFormulier({ ...formulier, [event.target.name]: event.target.value })
  }

  function nieuwProject() {
    setEditId(null)
    setFormulier(leegProject)
  }

  function bewerkProject(project) {
    setEditId(project.id)
    setFormulier({
      name: project.name, description: project.description, category: project.category,
      gitHubUrl: project.gitHubUrl, image: project.image, altText: project.altText,
    })
    setMelding('')
    setError('')
    document.getElementById('project-name').focus()
  }

  async function opslaan(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    setMelding('')
    try {
      if (editId === null) await apiRequest('/projects', 'POST', formulier)
      else await apiRequest('/projects/' + editId, 'PUT', formulier)
      setMelding(editId === null ? 'Project toegevoegd!' : 'Project bijgewerkt!')
      nieuwProject()
      await vernieuwLijst()
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  async function verwijderen(project) {
    if (!window.confirm('Wil je "' + project.name + '" verwijderen?')) return
    setBusy(true)
    setError('')
    setMelding('')
    try {
      await apiRequest('/projects/' + project.id, 'DELETE')
      if (editId === project.id) nieuwProject()
      setMelding('Project verwijderd!')
      await vernieuwLijst()
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <section aria-labelledby="projectbeheer-titel">
      <h3 id="projectbeheer-titel">Projecten beheren</h3>
      {error && <p className="foutmelding" role="alert">{error}</p>}
      <p role="status">{melding}</p>
      <div className="beheer-kolommen">
        <form onSubmit={opslaan}>
          <fieldset disabled={busy || loading}>
            <legend>{editId === null ? 'Nieuw project' : 'Project wijzigen'}</legend>
            <label htmlFor="project-name">Naam</label>
            <input id="project-name" name="name" required value={formulier.name} onChange={wijzigVeld} />
            <label htmlFor="project-description">Beschrijving</label>
            <textarea id="project-description" name="description" required rows="5" value={formulier.description} onChange={wijzigVeld} />
            <label htmlFor="project-category">Categorie</label>
            <input id="project-category" name="category" required list="project-categorieen" value={formulier.category} onChange={wijzigVeld} />
            <datalist id="project-categorieen"><option value="school" /><option value="personal" /></datalist>
            <label htmlFor="project-github">GitHub-adres</label>
            <input id="project-github" name="gitHubUrl" type="url" required value={formulier.gitHubUrl} onChange={wijzigVeld} />
            <label htmlFor="project-image">Afbeeldingsadres of pad (optioneel)</label>
            <input id="project-image" name="image" value={formulier.image} onChange={wijzigVeld} />
            <label htmlFor="project-alt">Beschrijving van de afbeelding (optioneel)</label>
            <input id="project-alt" name="altText" value={formulier.altText} onChange={wijzigVeld} />
            <div className="beheer-acties">
              <button type="submit">{busy ? 'Bezig...' : 'Opslaan'}</button>
              <button type="button" onClick={nieuwProject}>Nieuw / annuleren</button>
            </div>
          </fieldset>
        </form>
        <div>
          <h4>Bestaande projecten</h4>
          <button type="button" disabled={busy || loading} onClick={vernieuwLijst}>Lijst vernieuwen</button>
          {loading && <p role="status">Projecten laden...</p>}
          {!loading && !error && projecten.length === 0 && <p>Er zijn nog geen projecten.</p>}
          <ul className="beheer-lijst">
            {projecten.map(project => (
              <li key={project.id}>
                <strong>{project.name}</strong>
                <p>{project.category}</p>
                <div className="beheer-acties">
                  <button type="button" disabled={busy || loading} onClick={() => bewerkProject(project)} aria-label={'Bewerk ' + project.name}>Bewerken</button>
                  <button type="button" disabled={busy || loading} onClick={() => verwijderen(project)} aria-label={'Verwijder ' + project.name}>Verwijderen</button>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </div>
    </section>
  )
}

export default ProjectBeheer
