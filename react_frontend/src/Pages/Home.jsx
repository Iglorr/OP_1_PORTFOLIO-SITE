import { Link } from 'react-router'
import Intro_kaartje from '../components/intro_kaartjes/intro_kaartje.jsx'

function Home() {
  return (
    <>
      <Intro_kaartje />
      <section className="home-links pagina" aria-labelledby="ontdek-titel">
        <h2 id="ontdek-titel">Kijk gerust even rond.</h2>
        <div className="home-link-kaarten">
          <Link to="/projecten"><h3>Mijn projecten →</h3><p>Van schoolopdracht tot eigen idee.</p></Link>
          <Link to="/blog"><h3>Wat ik leer →</h3><p>Verhalen over mijn werk en keuzes.</p></Link>
          <Link to="/woord-van-de-dag"><h3>Een nieuw woord →</h3><p>Een kleine dagelijkse ontdekking.</p></Link>
        </div>
      </section>
    </>
  )
}

export default Home
