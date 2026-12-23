# FleetCare AI
![CI](https://github.com/samia-tamma/fleetcare-ai/actions/workflows/ci.yml/badge.svg)
Application de gestion des incidents d'un parc automobile, assistée par l'IA.

> 🚧 Projet en cours de développement. Toutes les données sont fictives.

## Objectif
Aider à traiter les incidents plus vite et à repérer leurs causes récurrentes.

## Fonctionnalités prévues
- [x] Déclarer et suivre un incident
- [x] Proposer catégorie, priorité et résumé (IA, validés par l'utilisateur)
- [ ] Retrouver les incidents similaires
- [ ] Suggérer une cause racine

## Architecture
Angular → API ASP.NET Core → SQL Server (Entity Framework Core)
L'API interroge llama3.2 via Microsoft.Extensions.AI et Ollama.

## Lancer le projet
Prérequis : .NET 10, LocalDB, Node.js et Ollama.

Terminal 1, l'API :
```
ollama pull llama3.2
dotnet tool install --global dotnet-ef
dotnet dev-certs https --trust
cd FleetCare/FleetCare.Api
dotnet ef database update
dotnet run --launch-profile https
```

Terminal 2, l'interface :
```
cd fleetcare-web
npm install
npm start
```
Puis ouvrir http://localhost:4200

## Technologies prévues
ASP.NET Core (.NET 10) · Entity Framework Core · SQL Server · Angular ·
Microsoft.Extensions.AI · Ollama · Docker · GitHub Actions
