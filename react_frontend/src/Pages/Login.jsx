import { useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router'
import { apiRequest } from '../api.js'
import './Beheer.css'

function Login({ user, setUser, checkingLogin, loginError }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const navigate = useNavigate()

  async function login(event) {
    event.preventDefault()
    setError('')
    setBusy(true)

    try {
      await apiRequest('/auth/login', 'POST', { email, password })
      const account = await apiRequest('/auth/me')
      setUser(account)
      navigate('/beheer')
    } catch (error) {
      setError(error.status === 401 ? 'Je e-mailadres of wachtwoord klopt niet.' : error.message)
    } finally {
      setBusy(false)
    }
  }

  if (checkingLogin) return <p role="status">Je aanmelding wordt gecontroleerd...</p>
  if (user) return <Navigate to="/beheer" replace />

  return (
    <section className="beheer-pagina login-pagina">
      <h2>Inloggen</h2>
      <p>Log in met je bestaande account. Een Admin of Editor kan projecten en blogs beheren.</p>
      {loginError && <p>{loginError}</p>}
      {error && <p className="foutmelding" role="alert">{error}</p>}
      <form onSubmit={login}>
        <fieldset disabled={busy}>
          <legend>Je account</legend>
          <label htmlFor="login-email">E-mailadres</label>
          <input id="login-email" type="email" autoComplete="username" required
            value={email} onChange={event => setEmail(event.target.value)} />
          <label htmlFor="login-password">Wachtwoord</label>
          <input id="login-password" type="password" autoComplete="current-password" required
            value={password} onChange={event => setPassword(event.target.value)} />
          <button type="submit">{busy ? 'Bezig met inloggen...' : 'Inloggen'}</button>
        </fieldset>
      </form>
      <p>Nog geen account? <Link className="tekst-link" to="/registreren">Registreren</Link></p>
    </section>
  )
}

export default Login
