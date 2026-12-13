function BoulderKaartje() {
  return (
    <section className="intro_kaartje" aria-labelledby="boulder-title">
      <div className="intro-text">
        <p className="intro-label">— Ik hou van..</p>
        <h2 id="boulder-title">Boulderen</h2>
        <p className="intro-description">De beste sport ooit.. beetje op een muur klimmen.</p>
      </div>

      <div className="boulder-vlak" aria-hidden="true">
        <span className="greep greep-een" />
        <span className="greep greep-twee" />
        <span className="greep greep-drie" />
        <span className="greep greep-vier" />
        <span className="greep greep-vijf" />
      </div>
    </section>
  )
}

export default BoulderKaartje
