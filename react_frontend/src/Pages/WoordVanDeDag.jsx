import { useEffect, useState } from 'react'
import { formatDate, webLink } from '../format.js'

function WoordVanDeDag() {
  const [woord, setWoord] = useState(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    let active = true
    const controller = new AbortController()
    const timeout = setTimeout(() => controller.abort(), 12000)

    fetch('https://wordoftheday.freeapi.me/', { signal: controller.signal })
      .then(response => {
        if (!response.ok) throw new Error('Je API-aanvraagje is mislukt maatje.')
        return response.json()
      })
      .then(data => {
        if (typeof data.word !== 'string' || typeof data.definition !== 'string') {
          throw new Error('De definitie kan niet opgehaald worden.')
        }
        if (active) setWoord(data)
      })
      .catch(error => {
        if (active) setError(error.name === 'AbortError' ? 'Het ophalen duurde te lang. Probeer het nog een keer.' : error.message)
      })
      .finally(() => {
        clearTimeout(timeout)
        if (active) setLoading(false)
      })

    return () => {
      active = false
      clearTimeout(timeout)
      controller.abort()
    }
  }, [attempt])

  useEffect(() => {
    const interval = setInterval(() => {
      setLoading(true)
      setError('')
      setWoord(null)
      setAttempt(value => value + 1)
    }, 60 * 60 * 1000)
    return () => clearInterval(interval)
  }, [])

  function opnieuwLaden() {
    setLoading(true)
    setError('')
    setWoord(null)
    setAttempt(attempt + 1)
  }

  return (
    <section className="pagina woord-pagina" aria-labelledby="woord-titel">
      <p className="bovenregel">Even iets nieuws leren</p>
      <h2 id="woord-titel">Woord van de dag</h2>
      <p>Iedere dag een Engels woord met de betekenis in het Engels.</p>
      <article className="woord-kaart" aria-live="polite" aria-busy={loading}>
        {loading && <p role="status">Woord van de dag laden...</p>}
        {error && <p className="veld-fout" role="alert">{error}<br />Je kan refreshen.. gaat niet helpen denk ik man.</p>}
        {woord && (
          <>
            <p className="bovenregel">{formatDate(woord.date)} · {woord.partOfSpeech}</p>
            <h3 lang="en">{woord.word}</h3>
            <p lang="en">{woord.definition}</p>
            {woord.example && <blockquote lang="en">{woord.example}</blockquote>}
            {webLink(woord.sourceUrl) && <a className="tekst-link" href={webLink(woord.sourceUrl)} target="_blank" rel="noreferrer">Lees bij de bron ↗</a>}
          </>
        )}
      </article>
      <button type="button" disabled={loading} onClick={opnieuwLaden}>Opnieuw ophalen</button>
    </section>
  )
}

export default WoordVanDeDag
