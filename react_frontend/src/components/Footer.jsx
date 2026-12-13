import './Footer.css'
import { Link } from 'react-router'

function Footer() {
  return (
    <footer className="site-footer">
      <p>© 2026 Lior Resida. Met veel zin gemaakt.</p>
      <Link className="tekst-link" to="/woord-van-de-dag">Woord van de dag</Link>
      <a href="mailto:25149946@student.hhs.nl">25149946@student.hhs.nl</a>
    </footer>
  )
}

export default Footer
