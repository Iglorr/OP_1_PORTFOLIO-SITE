import { useState } from 'react'
import { Navigate } from 'react-router'
import { apiRequest } from '../api.js'
import ProjectBeheer from '../components/beheer/ProjectBeheer.jsx'
import BlogBeheer from '../components/beheer/BlogBeheer.jsx'
import './Beheer.css'

function Beheer({ user, setUser, checkingLogin }) {
  const [onderdeel, setOnderdeel] = useState('projecten')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function logout() {
    setBusy(true)
    setError('')
    try {
      await apiRequest('/auth/logout', 'POST')
      setUser(null)
    } catch (error) {
      if (error.status === 401) setUser(null)
      else setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  if (checkingLogin) return <p role="status">Je aanmelding wordt gecontroleerd...</p>
  if (!user) return <Navigate to="/login" replace />

  const canWrite = user.roles.includes('Admin') || user.roles.includes('Editor')

  return (
    <section className="beheer-pagina">
      <h2>Beheer</h2>
      <div className="beheer-acties">
        <p>Ingelogd als {user.email} ({user.roles.join(', ')})</p>
        <button type="button" disabled={busy} onClick={logout}>Uitloggen</button>
      </div>
      {error && <p className="foutmelding" role="alert">{error}</p>}
      {!canWrite ? <p>Je account heeft geen beheerrechten. Alleen Admin en Editor mogen hier wijzigingen doen.</p> : (
        <>
          <div className="beheer-acties" aria-label="Kies wat je wilt beheren">
            <button type="button" aria-pressed={onderdeel === 'projecten'} onClick={() => setOnderdeel('projecten')}>Projecten</button>
            <button type="button" aria-pressed={onderdeel === 'blogs'} onClick={() => setOnderdeel('blogs')}>Blogs</button>
          </div>
          <div hidden={onderdeel !== 'projecten'}><ProjectBeheer /></div>
          <div hidden={onderdeel !== 'blogs'}><BlogBeheer /></div>
        </>
      )}
    </section>
  )
}

export default Beheer
