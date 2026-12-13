function StudentKaartje() {
  return (
    <section className="intro_kaartje" aria-labelledby="student-title">
      <div className="intro-text">
        <p className="intro-label">— Ik ben..</p>
        <h2 id="student-title">Student<br />HBO-ICT</h2>
        <p className="intro-description">En ik probeer m'n tweede jaar door te komen.</p>
      </div>

      <div className="intro-photo">
        <img
          src={import.meta.env.BASE_URL + 'images/student.jpeg'}
          alt="Foto van Lior, de owner van deze website tijdens een uitje toen die kaal was."
        />
      </div>
    </section>
  )
}

export default StudentKaartje
