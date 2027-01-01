import { CalendarDays, MapPin, Phone } from 'lucide-react'
import Barbers from './Barbers'
import { groupHours } from './groupHours'

export default function HomeSection({ catalog, catalogStatus, servicesLink }) {
  const schedule = groupHours(catalog?.openingHours)

  return (
    <>
      <section className="hero">
        <div>
          <p className="eyebrow">Barbershop · Athens, Greece</p>
          <h1>Animal Cuts <em>2000</em></h1>
          <p className="intro">Fresh cuts and smooth shaves in the heart of Athens.</p>
          <div className="actions">
            <a className="button primary" href={servicesLink}>Our services</a>
            <button type="button" className="button" disabled title="Booking coming soon">
              <CalendarDays size={17} />Book now
            </button>
          </div>
        </div>
        <img className="hero-art" src="/art/hero.webp" alt="" width="1619" height="620" />
      </section>

      {catalog ? <Barbers barbers={catalog.barbers} /> : <div id="catalog-status">{catalogStatus}</div>}

      <div className="split shop">
        <section>
          <h2>About us</h2>
          <p>It started in Athens with one secondhand barber chair, a stack of burned CDs and an otter who took his hair very seriously.</p>
          <p>These days Alex, Nick and John share the mirrors, take turns on the playlist and cut human hair. Bring a photo, a half-formed idea or a very specific opinion about your sideburns.</p>
          <address>
            <span><MapPin size={17} />12 Ermou Street, Athens</span>
            <a href="tel:+302100000000"><Phone size={16} />+30 210 000 0000</a>
          </address>
        </section>
        {catalog && (
          <section>
            <h2>Opening hours</h2>
            <ul aria-label="Opening hours">
              {schedule.map(({ day, hours, closed }) => (
                <li key={day}>
                  <span>{day}</span>
                  <span className={closed ? 'muted' : 'hours'}>{hours}</span>
                </li>
              ))}
            </ul>
          </section>
        )}
      </div>
    </>
  )
}
