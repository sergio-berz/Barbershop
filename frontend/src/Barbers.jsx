import { useLayoutEffect, useRef, useState } from 'react'
import { ArrowUpRight, X } from 'lucide-react'
import { team } from './shopDetails'

function Portrait({ barber }) {
  return <span className={'portrait ' + barber.id} aria-hidden="true" />
}

function Profile({ barber, onClose }) {
  const dialog = useRef(null)
  const info = team[barber.id]

  useLayoutEffect(() => {
    const element = dialog.current
    element.showModal()
    return () => element.close()
  }, [])

  return (
    <dialog ref={dialog} aria-labelledby="profile-name" onCancel={onClose}>
      <button type="button" className="close" aria-label="Close dialog" onClick={onClose}>
        <X size={21} />
      </button>
      <div className="identity">
        <Portrait barber={barber} />
        <div>
          <h2 id="profile-name">{barber.name}</h2>
          <p>{barber.role}{info && ' · ' + info.species}</p>
        </div>
      </div>
      {info && (
        <>
          <strong>{info.specialty}</strong>
          <p>{info.bio}</p>
          <p><b>2000s favorite</b> · {info.favorite}</p>
          <a className="social" href={'https://www.instagram.com/' + info.instagram + '/'}
            target="_blank" rel="noopener noreferrer">
            @{info.instagram} <ArrowUpRight size={16} aria-hidden="true" />
          </a>
        </>
      )}
      <button type="button" className="button" disabled title="Booking coming soon">Book with {barber.name}</button>
    </dialog>
  )
}

export default function Barbers({ barbers }) {
  const [selected, setSelected] = useState(null)
  return (
    <section className="team" aria-labelledby="team-heading">
      <h2 id="team-heading">Meet the barbers</h2>
      <div className="cards">
        {barbers.filter(barber => barber.id !== 'any').map(barber => (
          <button type="button" key={barber.id} className="staff" aria-haspopup="dialog"
            onClick={() => setSelected(barber)}>
            <Portrait barber={barber} />
            <span>
              <strong>{barber.name}</strong>
              <span className="muted">{barber.role}</span>
              <span className="more">View profile <ArrowUpRight size={15} aria-hidden="true" /></span>
            </span>
          </button>
        ))}
      </div>
      {selected && <Profile barber={selected} onClose={() => setSelected(null)} />}
    </section>
  )
}
