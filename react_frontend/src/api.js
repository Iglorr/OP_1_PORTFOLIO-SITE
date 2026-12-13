export async function apiRequest(path, method = 'GET', data) {
  let response

  try {
    response = await fetch('/api' + path, {
      method,
      credentials: 'same-origin',
      signal: AbortSignal.timeout(15000),
      headers: data ? { 'Content-Type': 'application/json' } : {},
      body: data ? JSON.stringify(data) : undefined,
    })
  } catch (error) {
    if (error.name === 'TimeoutError') throw new Error('De API reageert niet op tijd. Probeer het opnieuw.', { cause: error })
    throw new Error('De API is niet bereikbaar. Controleer of de backend draait.', { cause: error })
  }

  if (!response.ok) {
    let message = 'De aanvraag is mislukt. Probeer het opnieuw.'

    if (response.status === 401) message = 'Log opnieuw in om verder te gaan.'
    if (response.status === 403) message = 'Je hebt geen toestemming voor deze actie.'
    if (response.status === 404) message = 'Dit item bestaat niet meer. Vernieuw de lijst.'
    if (response.status >= 500) message = 'Er gaat iets mis bij de API. Probeer het later opnieuw.'

    if (response.status === 400) {
      const problem = await response.json().catch(() => null)
      message = problem?.errors
        ? Object.values(problem.errors).flat().join(' ')
        : 'Controleer de ingevulde velden.'
    }

    const error = new Error(message)
    error.status = response.status
    throw error
  }

  if (response.status === 204) return null
  if (!response.headers.get('content-type')?.includes('application/json')) {
    throw new Error('De API geeft geen gegevens terug. Controleer of de backend en de proxy goed zijn ingesteld.')
  }
  return response.json()
}
