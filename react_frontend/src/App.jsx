import Header from './components/Header.jsx'
import Footer from './components/Footer.jsx'
import Home from './Pages/Home.jsx'
import Projecten from './Pages/Projecten.jsx'
import { Link, Routes, Route } from 'react-router'
import { useEffect, useState } from 'react'
import Login from './Pages/Login.jsx'
import Beheer from './Pages/Beheer.jsx'
import ProjectDetail from './Pages/ProjectDetail.jsx'
import Blog from './Pages/Blog.jsx'
import BlogDetail from './Pages/BlogDetail.jsx'
import Contact from './Pages/Contact.jsx'
import WoordVanDeDag from './Pages/WoordVanDeDag.jsx'
import Registreren from './Pages/Registreren.jsx'
import PaginaNavigatie from './components/PaginaNavigatie.jsx'
import { apiRequest } from './api.js'
import './App.css'
function App() {
  const [user, setUser] = useState(null)
  const [checkingLogin, setCheckingLogin] = useState(true)
  const [loginError, setLoginError] = useState('')

  useEffect(() => {
    let active = true

  apiRequest('/auth/me')
    .then(data => {
      if (active) {
        setUser(data)
      }
    })
    .catch(error => {
      if (active && error.status !== 401) {
        setLoginError(error.message)
      }
    })
    .finally(() => {
      if (active) {
        setCheckingLogin(false)
      }
    })

  return () => {
    active = false
  }
}, [])

  return (
    <>
      <a className="skip-link" href="#inhoud" onClick={event => { event.preventDefault(); document.getElementById('inhoud').focus() }}>Direct naar inhoud</a>
      <Header user={user} />

      <main id="inhoud" tabIndex="-1">
        <PaginaNavigatie />
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/projecten" element={<Projecten />} />
          <Route path="/projecten/:id" element={<ProjectDetail />} />
          <Route path="/login" element={
            <Login user={user} setUser={setUser} checkingLogin={checkingLogin} loginError={loginError} />
          } />
          <Route path="/beheer" element={
            <Beheer user={user} setUser={setUser} checkingLogin={checkingLogin} />
          } />
          <Route path="/registreren" element={<Registreren user={user} />} />
          <Route path="/blog" element={<Blog />} />
          <Route path="/blog/:id" element={<BlogDetail />} />
          <Route path="/contact" element={<Contact />} />
          <Route path="/woord-van-de-dag" element={<WoordVanDeDag />} />
          <Route path="*" element={<section className="pagina"><h2>Deze pagina bestaat niet.</h2><Link className="tekst-link" to="/">Terug naar Home →</Link></section>} />
        </Routes>
      </main>

      <Footer />
    </>
  )
}

export default App
