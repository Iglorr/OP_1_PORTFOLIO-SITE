import { NavLink } from 'react-router'
import './Header.css'

function Header({ user }) {
  return (
    <header className="site-header">
      <h1 className="site-name">LIOR.</h1>

      <nav aria-label="Hoofdnavigatie">
        <ul>
          <li>
            <NavLink to="/" end>Home</NavLink>
          </li>
          <li>
            <NavLink to="/projecten">Projecten</NavLink>
          </li>
          <li>
            <NavLink to="/blog">Blog</NavLink>
          </li>
          <li>
            <NavLink to={user ? '/beheer' : '/login'}>
              {user ? 'Mijn account' : 'Inloggen'}
            </NavLink>
          </li>
          <li>
            <NavLink className="contact-link" to="/contact">
              CONTACT
            </NavLink>
          </li>
        </ul>
      </nav>
    </header>
  )
}

export default Header
