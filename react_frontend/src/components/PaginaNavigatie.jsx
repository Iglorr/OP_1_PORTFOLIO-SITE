import { useEffect } from 'react'
import { useLocation } from 'react-router'

function PaginaNavigatie() {
  const { pathname } = useLocation()

  useEffect(() => {
    const titels = {
      '/': 'Home', '/projecten': 'Projecten', '/blog': 'Blog', '/contact': 'Contact',
      '/login': 'Inloggen', '/registreren': 'Registreren', '/beheer': 'Beheer',
      '/woord-van-de-dag': 'Woord van de dag',
    }
    document.title = (titels[pathname] || 'Portfolio') + ' | Lior Resida'
    window.scrollTo(0, 0)
    document.getElementById('inhoud')?.focus({ preventScroll: true })
  }, [pathname])

  return null
}

export default PaginaNavigatie
