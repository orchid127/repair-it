# RepairIT

Application de gestion pour un prestataire de vente et de réparation d'ordinateurs, développée sous forme de microservices ASP.NET Core avec Entity Framework Core, PostgreSQL et Blazor.

## Architecture

La solution `RepairIT.slnx` regroupe :

| Projet | Type | Rôle |
|---|---|---|
| `RepairIT.Shared` | classlib | Modèles partagés (`Computer`, `User`, `Reparation`, `Customer`) et enums métier |
| `RepairIT.CatalogService` | webapi | CRUD des ordinateurs (catalogue) + `RepairITDbContext` (EF Core) |
| `RepairIT.UsersService` | webapi | Gestion des utilisateurs internes (gestionnaires / administrateurs) |
| `RepairIT.CustomersService` | webapi | Gestion des clients externes |
| `RepairIT.RepairService` | webapi | Gestion des réparations (enregistrement, clôture, archivage) |
| `RepairIT.SalesService` | webapi | Gestion des ventes (enregistrement, historique, chiffre d'affaires, top produits, statistiques, tableau de bord) |
| `RepairIT.AuthentificationService` | webapi | Authentification *(à venir, Keycloak)* |
| `RepairIT.Client` | Blazor WASM | Interface front *(à venir)* |
| `RepairIT.Tests` | xUnit | Tests unitaires des services (EF Core InMemory) |

Chaque service web expose une API REST avec Swagger (`/swagger`) et suit la même structure interne :

```
Controllers/   -> endpoints HTTP (ApiController)
Services/      -> logique métier (interface + implémentation), injectée via DI
Data/          -> DbContext (uniquement dans RepairIT.CatalogService, qui le possède)
```

`RepairITDbContext` (et donc la base de données) est centralisé dans `RepairIT.CatalogService` ; les autres services y font référence via un `ProjectReference`. C'est un choix pragmatique pour ce projet pédagogique (une seule base PostgreSQL partagée) plutôt qu'une base par microservice.

`Reparation` est lié à `Customer`, `Computer` et `User` par des clés étrangères EF Core. Une réparation ne peut donc pas référencer un client, un ordinateur ou un utilisateur inexistant.

## Modèle de données

```
Computer      { Id, Name, Brand, State, Stock }
User          { Id, UserId_Keycloak, FirstName, LastName, UserRole, IsActivated }
Reparation    { Id, DateDepot, DateCloture, Statut, Type, Montant, IsArchived,
                ClientId -> Customer, OrdinateurId -> Computer, UtilisateurId -> User }
Customer      { Id, FirstName, LastName, PhoneNumber, Address }
Sale          { Id, SaleDate, Amount,
                CustomerId -> Customer, UserId -> User, ComputerId -> Computer }
```

Enums :
- `StateComputer` : Running, Down, InReparation, OutOfOrder, Slow, Reparable
- `Role` : Administrator, Manager
- `TypeDeReparation` : Diagnostic, ReinstallationWindows, NettoyageComplet, ChangementEcran, ChangementSSD, ChangementRAM, ChangementBatterie, SuppressionVirus, RecuperationDonnees
- `StatutReparation` : EnAttente, Diagnostic, EnCours, Termine, Livre, Annule

## Gestion des ventes

`RepairIT.SalesService` expose les fonctionnalités métier de la gestion des ventes, sous `/api/sales` :

| Fonctionnalité | Endpoint |
|---|---|
| Enregistrer une vente | `POST /api/sales?customerId=&userId=&computerId=&amount=` |
| Historique des ventes | `GET /api/history` |
| Détail d'une vente | `GET /api/sales/{id}` |
| Afficher le chiffre d'affaires | `GET /api/sales/revenue?from=&to=` |
| Exporter le chiffre d'affaires (CSV) | `GET /api/sales/revenue/export?from=&to=` |
| Afficher le top des produits vendus | `GET /api/sales/top-products?top=` |
| Exporter le top des produits vendus (CSV) | `GET /api/sales/top-products/export?top=` |
| Statistiques de ventes | `GET /api/sales/statistics` |
| Tableau de bord | `GET /api/sales/dashboard` |

L'enregistrement d'une vente vérifie que l'utilisateur, le client et l'ordinateur associés à la vente existent, et que ce dernier est en stock (`Computer.Stock`), puis décrémente le stock de 1. Le nombre de produits affichés par défaut pour le top des ventes est paramétrable via `SalesSettings:DefaultTopProductsCount` dans `appsettings.json`.

Le service est entièrement asynchrone (`async`/`await`) et s'appuie sur LINQ (EF Core côté base de données, puis `GroupBy`/`Sum`/`Average` en mémoire pour agréger le top des produits et les statistiques).

## Base de données : PostgreSQL

Le projet utilise **PostgreSQL (port 5432)** via `Npgsql.EntityFrameworkCore.PostgreSQL`. Il n'y a plus aucune référence à SQLite.

Deux façons d'avoir une base disponible en local :

1. **Vous avez déjà PostgreSQL installé en local** : créez simplement le rôle et la base :
   ```sql
   CREATE ROLE repairit WITH LOGIN PASSWORD 'repairit';
   CREATE DATABASE repairit OWNER repairit;
   ```
2. **Vous n'avez pas PostgreSQL** : lancez-le avec Docker (`docker-compose.yml` à la racine) :
   ```bash
   docker compose up -d postgres
   ```
   Si un PostgreSQL tourne déjà nativement sur votre machine sur le port 5432, il occupera ce port avant le conteneur Docker — utilisez alors l'option 1.

La chaîne de connexion est définie dans `appsettings.json` de chaque service (`ConnectionStrings:DefaultConnection`), et peut être surchargée par variable d'environnement (`ConnectionStrings__DefaultConnection`) ou user-secrets sans toucher au code.

### Appliquer les migrations

```bash
dotnet tool install --global dotnet-ef   # si nécessaire
dotnet ef database update --project RepairIT.CatalogService --startup-project RepairIT.CatalogService
```

## Lancer l'application

Chaque service se lance indépendamment :

```bash
dotnet run --project RepairIT.CatalogService    # http://localhost:5146
dotnet run --project RepairIT.UsersService      # http://localhost:5051
dotnet run --project RepairIT.RepairService     # http://localhost:5148
dotnet run --project RepairIT.SalesService      # http://localhost:5007
```

Dans Rider / IntelliJ : ouvrir `RepairIT.slnx`, puis lancer les projets voulus (une "Compound Run Configuration" permet de démarrer plusieurs services en une seule fois).

## Tests

```bash
dotnet test RepairIT.Tests
```

Les services sont testés avec EF Core InMemory (xUnit), sans dépendance à une base PostgreSQL réelle.

## Choix techniques

- **Injection de dépendances** : chaque service déclare son `DbContext` et ses services métier via `builder.Services.AddDbContext<>()` / `AddScoped<>()` dans `Program.cs`.
- **Logging** : `ILogger<T>` est injecté dans les controllers pour tracer les opérations (création, modification, suppression, clôture, archivage…).
- **Configuration** : chaînes de connexion et paramètres applicatifs passent par `IConfiguration` / `appsettings.json`, jamais en dur dans le code.
- **Async/Await et LINQ** : `RepairIT.SalesService` est écrit intégralement en asynchrone (`Task`/`async`/`await` sur toutes les méthodes de `ISaleService` et les actions du contrôleur) et utilise LINQ (`Where`, `GroupBy`, `Sum`, `Average`, `OrderByDescending`) pour calculer le chiffre d'affaires, le top des produits vendus et les statistiques de ventes.
- **Suppression de SQLite** : l'ancienne base `repairitinfo.db` et les migrations associées ont été supprimées ; `RepairITDbContext` n'a plus de configuration de secours (`OnConfiguring`) — il doit être configuré par injection de dépendances (PostgreSQL en exécution normale, InMemory dans les tests).
