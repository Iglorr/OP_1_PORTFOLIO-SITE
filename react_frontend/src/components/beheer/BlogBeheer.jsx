import { useEffect, useState } from 'react'
import { apiRequest } from '../../api.js'

const legeBlog = { title: '', text: '', sources: [] }

function BlogBeheer() {
  const [blogs, setBlogs] = useState([])
  const [formulier, setFormulier] = useState(legeBlog)
  const [editId, setEditId] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [melding, setMelding] = useState('')

  useEffect(() => {
    let active = true
    apiRequest('/blogposts')
      .then(data => { if (active) setBlogs(data) })
      .catch(error => { if (active) setError(error.message) })
      .finally(() => { if (active) setLoading(false) })
    return () => { active = false }
  }, [])

  async function vernieuwLijst() {
    setLoading(true)
    setError('')
    try {
      setBlogs(await apiRequest('/blogposts'))
    } catch (error) {
      setError(error.message)
    } finally {
      setLoading(false)
    }
  }

  function wijzigVeld(event) {
    setFormulier({ ...formulier, [event.target.name]: event.target.value })
  }

  function wijzigBron(index, veld, waarde) {
    const sources = formulier.sources.map((bron, bronIndex) => {
      if (bronIndex === index) return { ...bron, [veld]: waarde }
      return bron
    })
    setFormulier({ ...formulier, sources })
  }

  function voegBronToe() {
    setFormulier({ ...formulier, sources: [...formulier.sources, { title: '', url: '' }] })
  }

  function verwijderBron(index) {
    setFormulier({ ...formulier, sources: formulier.sources.filter((bron, bronIndex) => bronIndex !== index) })
  }

  function nieuweBlog() {
    setEditId(null)
    setFormulier(legeBlog)
  }

  function bewerkBlog(blog) {
    setEditId(blog.id)
    setFormulier({ title: blog.title, text: blog.text, sources: blog.sources })
    setError('')
    setMelding('')
    document.getElementById('blog-title').focus()
  }

  async function opslaan(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    setMelding('')
    try {
      if (editId === null) await apiRequest('/blogposts', 'POST', formulier)
      else await apiRequest('/blogposts/' + editId, 'PUT', formulier)
      setMelding(editId === null ? 'Blog toegevoegd!' : 'Blog bijgewerkt!')
      nieuweBlog()
      await vernieuwLijst()
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  async function verwijderen(blog) {
    if (!window.confirm('Wil je "' + blog.title + '" verwijderen?')) return
    setBusy(true)
    setError('')
    setMelding('')
    try {
      await apiRequest('/blogposts/' + blog.id, 'DELETE')
      if (editId === blog.id) nieuweBlog()
      setMelding('Blog verwijderd!')
      await vernieuwLijst()
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <section aria-labelledby="blogbeheer-titel">
      <h3 id="blogbeheer-titel">Blogs beheren</h3>
      {error && <p className="foutmelding" role="alert">{error}</p>}
      <p role="status">{melding}</p>
      <div className="beheer-kolommen">
        <form onSubmit={opslaan}>
          <fieldset disabled={busy || loading}>
            <legend>{editId === null ? 'Nieuwe blog' : 'Blog wijzigen'}</legend>
            <label htmlFor="blog-title">Titel</label>
            <input id="blog-title" name="title" required value={formulier.title} onChange={wijzigVeld} />
            <label htmlFor="blog-text">Tekst</label>
            <textarea id="blog-text" name="text" required rows="10" value={formulier.text} onChange={wijzigVeld} />
            <h4>Bronnen (optioneel)</h4>
            {formulier.sources.map((bron, index) => (
              <fieldset key={index} className="beheer-bron">
                <legend>Bron {index + 1}</legend>
                <label htmlFor={'bron-title-' + index}>Titel</label>
                <input id={'bron-title-' + index} required value={bron.title} onChange={event => wijzigBron(index, 'title', event.target.value)} />
                <label htmlFor={'bron-url-' + index}>Webadres</label>
                <input id={'bron-url-' + index} type="url" required value={bron.url} onChange={event => wijzigBron(index, 'url', event.target.value)} />
                <button type="button" onClick={() => verwijderBron(index)}>Bron {index + 1} verwijderen</button>
              </fieldset>
            ))}
            <button type="button" onClick={voegBronToe}>Bron toevoegen</button>
            <div className="beheer-acties">
              <button type="submit">{busy ? 'Bezig...' : 'Opslaan'}</button>
              <button type="button" onClick={nieuweBlog}>Nieuw / annuleren</button>
            </div>
          </fieldset>
        </form>
        <div>
          <h4>Bestaande blogs</h4>
          <button type="button" disabled={busy || loading} onClick={vernieuwLijst}>Lijst vernieuwen</button>
          {loading && <p role="status">Blogs laden...</p>}
          {!loading && !error && blogs.length === 0 && <p>Er zijn nog geen blogs.</p>}
          <ul className="beheer-lijst">
            {blogs.map(blog => (
              <li key={blog.id}>
                <strong>{blog.title}</strong>
                <div className="beheer-acties">
                  <button type="button" disabled={busy || loading} onClick={() => bewerkBlog(blog)} aria-label={'Bewerk ' + blog.title}>Bewerken</button>
                  <button type="button" disabled={busy || loading} onClick={() => verwijderen(blog)} aria-label={'Verwijder ' + blog.title}>Verwijderen</button>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </div>
    </section>
  )
}

export default BlogBeheer
