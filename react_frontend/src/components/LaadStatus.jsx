function LaadStatus({ loading, error, reload }) {
  if (loading) return <p role="status">Even laden...</p>
  if (!error) return null
  return (
    <div className="foutblok">
      <p role="alert">{error.message}</p>
      <button type="button" onClick={reload}>Opnieuw proberen</button>
    </div>
  )
}

export default LaadStatus
