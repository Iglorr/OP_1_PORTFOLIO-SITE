import { useState } from 'react'
import { imageLink } from '../format.js'

function ProjectAfbeelding({ image, altText }) {
  const [failedImage, setFailedImage] = useState(null)
  const source = imageLink(image)
  if (!source || failedImage === source) {
    return <div className="afbeelding-leeg">{source ? 'Deze afbeelding kon niet worden geladen.' : 'Nog geen afbeelding bij dit project.'}</div>
  }
  return <img className="project-afbeelding" src={source} alt={altText || ''} loading="lazy" onError={() => setFailedImage(source)} />
}

export default ProjectAfbeelding
