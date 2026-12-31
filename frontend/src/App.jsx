import { useEffect, useState } from 'react'

function formatPrice(service) {
  const minimum = (service.priceMinCents / 100).toFixed(2)
  const maximum = (service.priceMaxCents / 100).toFixed(2)
  return minimum === maximum ? `€${minimum}` : `€${minimum} – €${maximum}`
}

function ServiceList({ title, services }) {
  return (
    <section>
      <h2>{title}</h2>
      <ul aria-label={title}>
        {services.map(service => (
          <li key={service.id}>
            {service.name} — {formatPrice(service)} — {service.durationMinutes} min
          </li>
        ))}
      </ul>
    </section>
  )
}

export default function App() {
  const [catalog, setCatalog] = useState(null)
  const [error, setError] = useState(false)
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    fetch('/api/catalog', { signal: controller.signal })
      .then(response => {
        if (!response.ok) throw new Error('Catalog unavailable')
        return response.json()
      })
      .then(data => {
        if (!controller.signal.aborted) setCatalog(data)
      })
      .catch(() => {
        if (!controller.signal.aborted) setError(true)
      })
    return () => controller.abort()
  }, [attempt])

  function retry() {
    setError(false)
    setAttempt(current => current + 1)
  }

  return (
    <main>
      <h1>Animal Cuts 2000</h1>
      {error && (
        <div>
          <p role="alert">Could not load the catalog.</p>
          <button type="button" onClick={retry}>Try again</button>
        </div>
      )}
      {!catalog && !error && <p role="status">Loading catalog…</p>}
      {catalog && (
        <>
          <section>
            <h2>Barbers</h2>
            <ul aria-label="Barbers">
              {catalog.barbers.filter(barber => barber.id !== 'any').map(barber => (
                <li key={barber.id}>{barber.name} — {barber.role}</li>
              ))}
            </ul>
          </section>
          <ServiceList title="Main services" services={catalog.services.main} />
          <ServiceList title="Extras" services={catalog.services.extra} />
          <section>
            <h2>Opening hours</h2>
            <ul aria-label="Opening hours">
              {catalog.openingHours.map(day => (
                <li key={day.day}>
                  {day.day} — {day.opensAt ? `${day.opensAt} – ${day.closesAt}` : 'Closed'}
                </li>
              ))}
            </ul>
          </section>
        </>
      )}
    </main>
  )
}
