import { useState } from 'react'
import NaamKaartje from './NaamKaartje.jsx'
import StudentKaartje from './StudentKaartje.jsx'
import BoulderKaartje from './BoulderKaartje.jsx'
import './intro_kaartje.css'

function Intro_kaartje() {
  const [kaartIndex, setKaartIndex] = useState(0)

  const kaartjes = [
    <NaamKaartje key="naam" />,
    <StudentKaartje key="student" />,
    <BoulderKaartje key="boulder" />,
  ]

  function volgendKaartje() {
    if (kaartIndex < kaartjes.length - 1) {
      setKaartIndex(kaartIndex + 1)
    } else {
      setKaartIndex(0)
    }
  }

  return (
    <div className="intro-container">
      <div id="intro-inhoud" aria-live="polite" aria-atomic="true">
        {kaartjes[kaartIndex]}
      </div>

      <button
        className="intro-next"
        type="button"
        onClick={volgendKaartje}
        aria-controls="intro-inhoud"
      >
        Volgende kaart →
      </button>
    </div>
  )
}

export default Intro_kaartje
