# Créer le projet de zéro

## Prérequis à installer
- SDK .NET 8 : https://dotnet.microsoft.com/download
- Node.js LTS : https://nodejs.org
- Git : https://git-scm.com
- VS Code ou Visual Studio

Vérifier dans un terminal :

```bash
dotnet --version
node --version
git --version
```

Les trois doivent afficher un numéro de version.

## 1. Dossier du projet
```bash
mkdir suivi-candidatures
cd suivi-candidatures
git init
```

## 2. Back-end ASP.NET Core
```bash
dotnet new webapi -n SuiviCandidatures.Api
cd SuiviCandidatures.Api
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Swashbuckle.AspNetCore
dotnet run
```

Point de contrôle : le terminal affiche une URL du type
`http://localhost:5xxx`. Ouvre-la suivie de `/swagger` :
tu dois voir la page Swagger de l'API.
Arrête le serveur avec Ctrl+C.

## 3. Front-end React + TypeScript
Reviens à la racine du projet, puis :

```bash
cd ..
npm create vite@latest frontend -- --template react-ts
cd frontend
npm install
npm run dev
```

Point de contrôle : ouvre http://localhost:5173,
tu dois voir la page de démarrage React + Vite.
Arrête le serveur avec Ctrl+C.

## 4. Premier commit
À la racine du projet, crée un fichier `.gitignore` :

```gitignore
bin/
obj/
node_modules/
dist/
*.db
```

Puis :

```bash
git add .
git commit -m "Squelette API ASP.NET Core et front React TypeScript"
```

## 5. Ensuite
- Remplacer le contenu de `SuiviCandidatures.Api/Program.cs`
  et ajouter `Models/Candidature.cs` et `Data/AppDbContext.cs`
  (modèle, pipeline de statuts, endpoints, rappels).
- Remplacer `frontend/src/App.tsx` par l'interface du pipeline.
- Lancer les deux en même temps, dans deux terminaux :
  `dotnet run` côté API, `npm run dev` côté front.

## 6. Publier sur GitHub
Git garde l'historique sur ton ordinateur, GitHub le publie :
c'est le lien que tu mettras sur ton CV.

1. Crée un compte sur https://github.com si tu n'en as pas.
2. Crée un nouveau dépôt nommé `InternHub`,
   sans README ni .gitignore (on a déjà les nôtres).
3. À la racine du projet :

```bash
git remote add origin https://github.com/StarKJL/InternHub.git
git branch -M main
git push -u origin main
```

4. Sur ton profil GitHub, épingle le dépôt pour qu'il soit
   visible en premier.
5. Commite souvent, avec des messages clairs :
   ce que le changement fait, pas « update » ou « fix ».
