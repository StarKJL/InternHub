import { useEffect, useState } from 'react'

const API = import.meta.env.VITE_API_URL ?? 'http://localhost:5000'

interface EntreeHeures { id: number; date: string; heures: number; notes: string | null }
interface EntreeJournal { id: number; date: string; taches: string; apprentissages: string | null }

export default function SuiviStage() {
  const [heures, setHeures] = useState<EntreeHeures[]>([])
  const [journal, setJournal] = useState<EntreeJournal[]>([])
  const [nbHeures, setNbHeures] = useState('')
  const [taches, setTaches] = useState('')

  async function charger() {
    try {
      const [rh, rj] = await Promise.all([fetch(`${API}/heures`), fetch(`${API}/journal`)])
      if (rh.ok) setHeures(await rh.json())
      if (rj.ok) setJournal(await rj.json())
    } catch { /* l'erreur API est déjà affichée par la section candidatures */ }
  }

  useEffect(() => { void charger() }, [])

  const total = heures.reduce((s, h) => s + h.heures, 0)

  async function ajouterHeures(e: React.FormEvent) {
    e.preventDefault()
    await fetch(`${API}/heures`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ date: new Date().toISOString(), heures: Number(nbHeures), notes: null }),
    })
    setNbHeures(''); void charger()
  }

  async function ajouterJournal(e: React.FormEvent) {
    e.preventDefault()
    await fetch(`${API}/journal`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ date: new Date().toISOString(), taches, apprentissages: null, difficultes: null }),
    })
    setTaches(''); void charger()
  }

  return (
    <section>
      <h2>Pendant le stage</h2>
      <p>Total d'heures : {total} h</p>
      <form onSubmit={ajouterHeures}>
        <input required type="number" step="0.25" min="0" max="24" placeholder="Heures aujourd'hui"
          value={nbHeures} onChange={e => setNbHeures(e.target.value)} />
        <button type="submit">Ajouter les heures</button>
      </form>
      <form onSubmit={ajouterJournal}>
        <input required placeholder="Tâches du jour (journal de bord)"
          value={taches} onChange={e => setTaches(e.target.value)} />
        <button type="submit">Ajouter au journal</button>
      </form>
      {journal.map(j => (
        <article key={j.id} className="carte">
          <small>{new Date(j.date).toLocaleDateString('fr-CA')}</small>
          <span>{j.taches}</span>
        </article>
      ))}
    </section>
  )
}
