import { useEffect, useState } from 'react'
import { apiRequest } from '../api.js'

export function useApiData(path) {
  const [result, setResult] = useState(null)
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    let active = true
    apiRequest(path)
      .then(data => { if (active) setResult({ path, data, error: null }) })
      .catch(error => { if (active) setResult({ path, data: null, error }) })
    return () => { active = false }
  }, [path, attempt])

  function reload() {
    setResult(null)
    setAttempt(attempt + 1)
  }

  const loading = result === null || result.path !== path
  return {
    data: loading ? null : result.data,
    error: loading ? null : result.error,
    loading,
    reload,
  }
}
