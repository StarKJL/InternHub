import { useEffect, useState } from 'react'
import './App.css'
import SuiviStage from './SuiviStage'

const API = import.meta.env.VITE_API_URL ?? 'http://localhost:5000'

const STATUTS = ['APostuler', 'Envoyee', 'RelanceAFaire', 'Entrevue', 'Offre', 'Refus'] as const
type Statut = (typeof STATUTS)[number]

const LIBELLES: Record<Statut, string> = {
  APostuler: 'À postuler',
  Envoyee: 'Envoyée',
  RelanceAFaire: 'Relance à faire',
  Entrevue: 'Entrevue',
  Offre: 'Offre',
  Refus: 'Refus',
}

interface Candidature {
  id: number
  entreprise: string
  poste: string
  lienOffre: string | null
  dateLimite: string | null
  dateEnvoi: string | null
  statut: Statut
  notes: string | null
}

interface Rappels {
  relancesDues: Candidature[]
  datesLimitesProches: Candidature[]
}

export default function App() {
  const [candidatures, setCandidatures] = useState<Candidature[]>([])
  const [rappels, setRappels] = useState<Rappels>({ relancesDues: [], datesLimitesProches: [] })
  const [entreprise, setEntreprise] = useState('')
  const [poste, setPoste] = useState('')
  const [dateLimite, setDateLimite] = useState('')
  const [erreur, setErreur] = useState('')

  async function charger() {
    try {
      const [resC, resR] = await Promise.all([
        fetch(`${API}/candidatures`),
        fetch(`${API}/rappels`),
      ])
      if (!resC.ok || !resR.ok) throw new Error()
      setCandidatures(await resC.json())
      setRappels(await resR.json())
      setErreur('')
    } catch {
      setErreur(`API injoignable à ${API}. Lance d'abord le back-end avec dotnet run.`)
    }
  }

  useEffect(() => { void charger() }, [])

  async function ajouter(e: React.FormEvent) {
    e.preventDefault()
    const res = await fetch(`${API}/candidatures`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        entreprise, poste, lienOffre: null,
        dateLimite: dateLimite ? new Date(dateLimite).toISOString() : null,
        dateEnvoi: null, statut: 'APostuler', notes: null,
      }),
    })
    if (res.ok) { setEntreprise(''); setPoste(''); setDateLimite(''); void charger() }
  }

  async function changerStatut(c: Candidature, statut: Statut) {
    await fetch(`${API}/candidatures/${c.id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        ...c, statut,
        dateEnvoi: statut === 'Envoyee' && !c.dateEnvoi ? new Date().toISOString() : c.dateEnvoi,
      }),
    })
    void charger()
  }

  return (
    <main>
      <h1>InternHub</h1>
      <p>Ne manque plus de date limite, n'oublie plus de relance.</p>
      {erreur && <p className="erreur">{erreur}</p>}

      {(rappels.relancesDues.length > 0 || rappels.datesLimitesProches.length > 0) && (
        <section className="rappels">
          <h2>Rappels</h2>
          {rappels.relancesDues.map(c => (
            <p key={`r-${c.id}`}>Relance due : {c.poste} chez {c.entreprise}</p>
          ))}
          {rappels.datesLimitesProches.map(c => (
            <p key={`d-${c.id}`}>Date limite proche : {c.poste} chez {c.entreprise}</p>
          ))}
        </section>
      )}

      <form onSubmit={ajouter}>
        <input required placeholder="Entreprise" value={entreprise} onChange={e => setEntreprise(e.target.value)} />
        <input required placeholder="Poste" value={poste} onChange={e => setPoste(e.target.value)} />
        <input type="date" value={dateLimite} onChange={e => setDateLimite(e.target.value)} />
        <button type="submit">Ajouter</button>
      </form>

      <section className="pipeline">
        {STATUTS.map(statut => (
          <div key={statut} className="colonne">
            <h2>{LIBELLES[statut]}</h2>
            {candidatures.filter(c => c.statut === statut).map(c => (
              <article key={c.id} className="carte">
                <strong>{c.poste}</strong>
                <span>{c.entreprise}</span>
                {c.dateLimite && <small>Limite : {new Date(c.dateLimite).toLocaleDateString('fr-CA')}</small>}
                <select value={c.statut} onChange={e => void changerStatut(c, e.target.value as Statut)}>
                  {STATUTS.map(s => <option key={s} value={s}>{LIBELLES[s]}</option>)}
                </select>
              </article>
            ))}
          </div>
        ))}
      </section>
      <SuiviStage />
    </main>
  )
}
