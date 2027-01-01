import { useEffect, useState } from 'react'
import './App.css'
import HomeSection from './HomeSection'

function Header({ servicesLink }) {
  return (
    <header id="home">
      <nav aria-label="Main navigation">
        <a className="brand" href="#home" aria-label="Animal Cuts 2000 home">
          <img width="36" height="36" src="/barber.svg" alt="" />
          Animal Cuts 2000
        </a>
        <div className="nav-links">
          <a href="#home" aria-current="page">Home</a>
          <a href={servicesLink}>Services</a>
          <button type="button" disabled title="Contact form coming soon">Contact</button>
        </div>
        <button type="button" className="button" disabled title="Accounts coming soon">Log in</button>
      </nav>
    </header>
  )
}

function formatPrice(service) {
  const minimum = (service.priceMinCents / 100).toFixed(2)
  const maximum = (service.priceMaxCents / 100).toFixed(2)
  return minimum === maximum ? `€${minimum}` : `€${minimum} – €${maximum}`
}

function ServiceList({ title, services }) {
  return (
    <section>
      <h2>{title}</h2>
      <ul className="service-list" aria-label={title}>
        {services.map(service => (
          <li key={service.id}>
            <span><span>{service.name}</span><small>{service.durationMinutes} min</small></span>
            <strong>{formatPrice(service)}</strong>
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

  const servicesLink = catalog ? '#services' : '#catalog-status'
  const catalogStatus = error ? (
    <div className="catalog-status">
      <p role="alert">Could not load the catalog.</p>
      <button type="button" className="button primary" onClick={retry}>Try again</button>
    </div>
  ) : (
    <p className="catalog-status" role="status">Loading catalog…</p>
  )

  return (
    <>
      <Header servicesLink={servicesLink} />
      <main>
        <HomeSection catalog={catalog} catalogStatus={catalogStatus} servicesLink={servicesLink} />
        {catalog && (
          <div className="split" id="services" tabIndex={-1}>
            <ServiceList title="Main services" services={catalog.services.main} />
            <ServiceList title="Extras" services={catalog.services.extra} />
          </div>
        )}
      </main>
      <footer>
        <img src="/barber.svg" alt="" width="24" height="24" />
        Animal Cuts 2000 · Athens, Greece · © {new Date().getFullYear()}
      </footer>
    </>
  )
}
