import { useState } from 'react'

const legeVelden = { firstName: '', lastName: '', email: '', message: '' }

function Contact() {
  const [velden, setVelden] = useState(legeVelden)
  const [fouten, setFouten] = useState({})
  const [gelukt, setGelukt] = useState(false)

  function wijzigVeld(event) {
    setVelden({ ...velden, [event.target.name]: event.target.value })
    setFouten({ ...fouten, [event.target.name]: '' })
    setGelukt(false)
  }

  function controleer(event) {
    event.preventDefault()
    const nieuweFouten = {}
    if (!velden.firstName.trim()) nieuweFouten.firstName = 'Vul je voornaam in.'
    if (!velden.lastName.trim()) nieuweFouten.lastName = 'Vul je achternaam in.'
    if (!velden.email.trim() || event.currentTarget.elements.email.validity.typeMismatch) {
      nieuweFouten.email = 'Vul een geldig e-mailadres in, bijvoorbeeld naam@voorbeeld.nl.'
    }
    if (velden.message.trim().length < 10) nieuweFouten.message = 'Schrijf een bericht van minimaal 10 tekens.'
    setFouten(nieuweFouten)

    if (Object.keys(nieuweFouten).length > 0) {
      event.currentTarget.elements[Object.keys(nieuweFouten)[0]].focus()
      setGelukt(false)
    } else {
      setGelukt(true)
      console.log('validatie is helemaal oki doki')
    }
  }

  const onderwerp = 'Portfolio: bericht van ' + velden.firstName.trim() + ' ' + velden.lastName.trim()
  const inhoud = velden.message.trim() + '\n\nVan: ' + velden.firstName.trim() + ' ' + velden.lastName.trim() + '\nE-mail: ' + velden.email.trim()
  const mailLink = 'mailto:25149946@student.hhs.nl?subject=' + encodeURIComponent(onderwerp) + '&body=' + encodeURIComponent(inhoud)

  return (
    <section className="pagina contact-pagina" aria-labelledby="contact-titel">
      <div className="pagina-kop"><h2 id="contact-titel">Even contact?</h2></div>
      <p>Een vraag of iets leuks te delen? Vul het formulier in. Na de controle kun je je bericht openen en versturen in je eigen mailprogramma.</p>
      <form className="contact-formulier" noValidate onSubmit={controleer}>
        <div className="contact-namen">
          <div>
            <label htmlFor="contact-firstName">Voornaam</label>
            <input id="contact-firstName" name="firstName" autoComplete="given-name" required maxLength="100" value={velden.firstName} onChange={wijzigVeld} aria-invalid={Boolean(fouten.firstName)} aria-describedby="firstName-fout" />
            <p className="veld-fout" id="firstName-fout" aria-live="polite">{fouten.firstName}</p>
          </div>
          <div>
            <label htmlFor="contact-lastName">Achternaam</label>
            <input id="contact-lastName" name="lastName" autoComplete="family-name" required maxLength="100" value={velden.lastName} onChange={wijzigVeld} aria-invalid={Boolean(fouten.lastName)} aria-describedby="lastName-fout" />
            <p className="veld-fout" id="lastName-fout" aria-live="polite">{fouten.lastName}</p>
          </div>
        </div>
        <label htmlFor="contact-email">E-mailadres</label>
        <input id="contact-email" name="email" type="email" autoComplete="email" required maxLength="254" value={velden.email} onChange={wijzigVeld} aria-invalid={Boolean(fouten.email)} aria-describedby="email-fout" />
        <p className="veld-fout" id="email-fout" aria-live="polite">{fouten.email}</p>
        <label htmlFor="contact-message">Bericht</label>
        <textarea id="contact-message" name="message" required minLength="10" maxLength="2000" rows="8" value={velden.message} onChange={wijzigVeld} aria-invalid={Boolean(fouten.message)} aria-describedby="message-fout" />
        <p className="veld-fout" id="message-fout" aria-live="polite">{fouten.message}</p>
        <button type="submit" className="knop">Bericht controleren</button>
        <p role="status">{gelukt ? 'Gelukt! Je bericht is klaar. Open je mailprogramma om het te versturen.' : 'Alle velden zijn verplicht.'}</p>
        {gelukt && <a className="knop" href={mailLink}>Open mailprogramma →</a>}
      </form>
      <p>Je kunt ook rechtstreeks mailen naar <a className="tekst-link" href="mailto:25149946@student.hhs.nl">25149946@student.hhs.nl</a>.</p>
    </section>
  )
}

export default Contact
