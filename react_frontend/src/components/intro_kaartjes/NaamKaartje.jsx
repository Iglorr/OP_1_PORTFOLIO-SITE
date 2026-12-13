function NaamKaartje() {
  return (
    <section className="intro_kaartje" aria-labelledby="naam-title">
      <div className="intro-text">
        <p className="intro-label">— Mijn naam is..</p>
        <h2 id="naam-title">Lior<br />Resida</h2>
        <p className="intro-description">en dit is mijn portfolio site.</p>
      </div>

      <div className="intro-photo">
        <img src={import.meta.env.BASE_URL + 'images/FotoLIOR.jpeg'} alt="Lior Resida" />
      </div>
    </section>
  )
}

export default NaamKaartje
