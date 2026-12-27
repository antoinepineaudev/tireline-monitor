# TireLine Monitor

Supervision en temps réel d'une ligne de production de pneus, construite en **microservices C# .NET** autour de **Kafka**.

Le projet reproduit en miniature l'architecture d'une usine connectée (Industrie 4.0) : des automates simulés exposent leurs données en OPC UA, un connecteur edge les publie dans Kafka, et des microservices spécialisés les consomment pour suivre la production, tracer chaque pneu et anticiper les pannes. Un tableau de bord Angular affiche l'atelier en direct.

> Projet en cours de développement : voir la [feuille de route](#feuille-de-route).

## Architecture

```mermaid
flowchart LR
    PLC["Automates simulés<br/>OPC UA"] --> EDGE["Connecteur edge<br/>.NET"]
    EDGE --> K[("Kafka")]
    K --> P["Production<br/>cadence, TRS"]
    K --> T["Traçabilité<br/>SQL Server"]
    K --> M["Maintenance<br/>alertes"]
    P --> UI["Front Angular<br/>temps réel"]
    T --> UI
    M --> UI
```

| Brique | Rôle |
| --- | --- |
| **Simulateur d'automates** | Presses de cuisson virtuelles exposées en OPC UA : cycles, arrêts et pannes aléatoires |
| **Connecteur edge** | Lit les automates en OPC UA et publie chaque événement dans Kafka |
| **Kafka** | Bus d'événements : découple les machines des services qui exploitent leurs données |
| **Production** | Calcule la cadence et le TRS (taux de rendement synthétique) de chaque presse |
| **Traçabilité** | Enregistre les paramètres de fabrication de chaque pneu |
| **Maintenance** | Détecte les dérives (cycle anormalement long, panne) et lève des alertes |
| **Front Angular** | Tableau de bord d'atelier mis à jour en temps réel |

## Stack technique

- **Back-end** : C# / .NET 10 (Worker Services, ASP.NET Core Web API), Entity Framework Core
- **Messagerie** : (prévu)Apache Kafka (mode KRaft)
- **Industriel** : OPC UA
- **Base de données** : SQL Server
- **Front-end** : (prévu)Angular, SignalR
- **Infrastructure** : (prévu)Docker, Kubernetes (k3s), Ansible
- **Qualité** : xUnit, GitHub Actions

## Feuille de route

- [x] **Socle** : solution .NET, Kafka, Kafka UI et SQL Server dans Docker
- [x] **Simulateur d'automates** : presses virtuelles en OPC UA
- [ ] **Connecteur edge** : OPC UA vers Kafka
- [ ] **Microservices** : production, traçabilité, maintenance
- [ ] **Front Angular** : dashboard temps réel
- [ ] **Déploiement** : Dockerfiles, Kubernetes, playbook Ansible
- [ ] **Qualité** : tests, CI GitHub Actions, démo vidéo

## Démarrage rapide

### Prérequis

- [.NET SDK 10](https://dotnet.microsoft.com/download) ou plus récent
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Lancer l'infrastructure

```bash
# 1. Créer un fichier .env à la racine avec un mot de passe SQL Server fort
echo "MSSQL_SA_PASSWORD=VotreMotDePasse" > .env

# 2. Démarrer Kafka, Kafka UI et SQL Server
docker compose -f docker-compose.infra.yml up -d

# 3. Compiler la solution
dotnet build

# 4. Lancer le simulateur
dotnet run --project src/TireLine.PlcSimulator
```

Kafka UI est ensuite disponible sur http://localhost:8080.

## Structure du dépôt

```
tireline-monitor/
├── src/
│   ├── TireLine.Contracts/       # événements partagés entre les services
│   ├── TireLine.PlcSimulator/    # automates simulés (OPC UA)
│   ├── TireLine.EdgeConnector/   # OPC UA vers Kafka
│   ├── TireLine.Production/      # cadence et TRS
│   ├── TireLine.Traceability/    # historique de chaque pneu
│   └── TireLine.Maintenance/     # alertes
├── tests/
│   └── TireLine.Tests/
├── docker-compose.infra.yml      # infrastructure locale
└── TireLine.slnx
```

## Auteur

**Antoine Pineau** : développeur C# .NET / Angular · [antoine-pineau.fr](https://antoine-pineau.fr)

## Licence

Distribué sous licence MIT. Voir [LICENSE](LICENSE).
