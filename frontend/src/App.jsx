import { useEffect, useState } from 'react'

export default function App() {
  const [catalog, setCatalog] = useState(null)
  const [error, setError] = useState(false)

  useEffect(() => {
    fetch('/api/catalog')
      .then(response => {
        if (!response.ok) throw new Error('Catalog unavailable')
        return response.json()
      })
      .then(setCatalog)
      .catch(() => setError(true))
  }, [])

  if (error) return <p>Could not load services. Please refresh the page.</p>
  if (!catalog) return <p>Loading services…</p>

  return (
    <main>
      <h1>{catalog.shopName}</h1>
      <h2>Services</h2>
      <ul>
        {catalog.services.map(service => <li key={service}>{service}</li>)}
      </ul>
    </main>
  )
}
