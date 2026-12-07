# InternHub — candidatures et suivi de stage pour finissants

Application qui suit tout le parcours de stage des finissants :
les candidatures avant (dates limites, relances), puis le stage
lui-même (heures, journal de bord, objectifs, évaluations).

## Session 1 — ce qui est fait
- Modèle `Candidature` avec pipeline de statuts :
  À postuler → Envoyée → Relance à faire → Entrevue → Offre / Refus
- API ASP.NET Core (minimal API) : CRUD complet sur `/candidatures`
- Endpoint `/rappels` : relances dues (envoyée depuis 7 jours sans réponse)
  et dates limites dans les 3 prochains jours
- Base SQLite via Entity Framework, créée automatiquement au démarrage
- Swagger pour tester l'API dans le navigateur

## Stack
- Front-end : **React + TypeScript** (Vite) — le framework front-end
  le plus utilisé dans l'industrie, donc celui qui ouvre le plus de portes.
- Back-end : **ASP.NET Core** + Entity Framework — très utilisé
  en entreprise, et il réutilise le C# déjà connu.

L'interface React est commencée dans `frontend/` : pipeline par statut,
formulaire d'ajout, rappels affichés. Build vérifié avec `npm run build`.
Les comptes utilisateurs arrivent aux sessions suivantes.
Les versions de documents ne sont pas au centre : la validation a montré
que ce n'était pas un problème pour le premier utilisateur.

## Lancer le projet
Prérequis : SDK .NET 8.

```bash
cd SuiviCandidatures.Api
dotnet run
```

Puis ouvrir l'URL affichée dans le terminal, suivie de `/swagger`.

Front-end, dans un deuxième terminal :

```bash
cd frontend
npm install
npm run dev
```

Puis ouvrir http://localhost:5173. Si l'API roule sur un autre port,
définir `VITE_API_URL` dans `frontend/.env`.

## Tester rapidement
Créer une candidature :

```bash
curl -X POST http://localhost:5000/candidatures \
  -H "Content-Type: application/json" \
  -d '{"entreprise":"Exemple inc.","poste":"Stagiaire développeur","lienOffre":null,"dateLimite":"2026-12-20T00:00:00Z","dateEnvoi":null,"statut":"APostuler","notes":null}'
```

Voir les rappels :

```bash
curl http://localhost:5000/rappels
```

Note : le port exact est celui affiché par `dotnet run`.
