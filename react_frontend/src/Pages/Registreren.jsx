import { useState } from 'react'
import { Link, Navigate } from 'react-router'
import { apiRequest } from '../api.js'
import './Beheer.css'

function Registreren({ user }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [herhaling, setHerhaling] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [gelukt, setGelukt] = useState(false)

  async function registreren(event) {
    event.preventDefault()
    setError('')
    if (password !== herhaling) {
      setError('De wachtwoorden zijn niet hetzelfde.')
      return
    }
    setBusy(true)
    try {
      await apiRequest('/auth/register', 'POST', { email, password })
      setPassword('')
      setHerhaling('')
      setGelukt(true)
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  if (user) return <Navigate to="/beheer" replace />

  return (
    <section className="beheer-pagina login-pagina">
      <h2>Account maken</h2>
      <p>Een nieuw account krijgt de rol Gast. Beheerrechten worden apart toegekend.</p>
      {error && <p role="alert" className="foutmelding">{error}</p>}
      {gelukt ? <p role="status">Je account is aangemaakt. <Link className="tekst-link" to="/login">Je kunt nu inloggen →</Link></p> : (
        <form onSubmit={registreren}>
          <fieldset disabled={busy}>
            <legend>Je gegevens</legend>
            <label htmlFor="register-email">E-mailadres</label>
            <input id="register-email" type="email" autoComplete="username" required value={email} onChange={event => setEmail(event.target.value)} />
            <label htmlFor="register-password">Wachtwoord</label>
            <p id="password-help">Minimaal 6 tekens, met een hoofdletter, kleine letter, cijfer en speciaal teken.</p>
            <input id="register-password" type="password" autoComplete="new-password" required minLength="6" aria-describedby="password-help" value={password} onChange={event => setPassword(event.target.value)} />
            <label htmlFor="register-repeat">Herhaal wachtwoord</label>
            <input id="register-repeat" type="password" autoComplete="new-password" required value={herhaling} onChange={event => setHerhaling(event.target.value)} />
            <button type="submit">{busy ? 'Account aanmaken...' : 'Registreren'}</button>
          </fieldset>
        </form>
      )}
      <Link className="tekst-link" to="/login">Terug naar inloggen</Link>
    </section>
  )
}

export default Registreren
