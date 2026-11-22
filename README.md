# DriveLoc

Application de **location de voitures** réalisée dans le cadre du mini-projet .NET 2026-2027 (EMSI).

- **Back-office** (WPF) : gestion du parc, des clients, des réservations, des paiements, alertes, tableau de bord.
- **Front-office** (ASP.NET Core MVC) : création de compte, recherche de véhicules disponibles, réservation, bon de réservation PDF.

## Équipe

| Membre | Rôle |
|---|---|
| Yahya Boujabit | Fondations (Core, Data, logs, CI), réservations, paiements, tableau de bord |
| Ihssane Fouah | Back-office WPF : parc, clients, utilisateurs, alertes, import/export |
| Sdaq Rayane | Front-office web, email asynchrone, QR Code, PDF |

## Technologies

.NET 10 · WPF (MVVM) · ASP.NET Core MVC · Entity Framework Core · PostgreSQL · Serilog · xUnit

## Structure

```
src/
  DriveLoc.Core            entités, enums, interfaces, règles métier
  DriveLoc.Data            DbContext EF Core, migrations, services, données de démo
  DriveLoc.Infrastructure  logs, email, QR Code, PDF, import/export
  DriveLoc.Desktop         back-office WPF
  DriveLoc.Web             front-office ASP.NET Core MVC
tests/
  DriveLoc.Tests           tests xUnit
```

## Installation (une seule fois par PC)

1. Installer **Visual Studio 2026** (charges « Développement .NET Desktop » et « ASP.NET et développement web »), **PostgreSQL** et **Git**.
2. Créer une base vide `driveloc_dev` dans PostgreSQL (pgAdmin ou `createdb driveloc_dev`).
3. Enregistrer la chaîne de connexion dans les *user-secrets* (jamais dans Git) :

   ```
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=driveloc_dev;Username=postgres;Password=VOTRE_MOT_DE_PASSE" --project src/DriveLoc.Data
   ```

   Desktop et Web utilisent le même identifiant de secrets (`driveloc-dev`) : ce réglage suffit pour toute la solution.
4. Créer les tables :

   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project src/DriveLoc.Data
   ```

5. Au démarrage, l'application ajoute des données de démonstration.
   Comptes du back-office : `admin@driveloc.ma` / `Admin123!` et `agent@driveloc.ma` / `Agent123!`.

## Utilisation des services (Desktop et Web)

```csharp
services.AddDriveLocLogging(configuration);   // logs (console + logs/driveloc-AAAAMMJJ.log)
services.AddDriveLocData(configuration);      // base de données + services métier
// ... après la construction du host :
await host.Services.InitializeDriveLocDatabaseAsync();   // migrations + données de démo
```

## Règles Git

- `main` : version stable (tags `v0.1-foundation`, `v1.0-final`…). `dev` : intégration.
- Une branche par lot de tâches : `feature/<prenom>-<sujet>`.
- Pull Request vers `dev`, relue par un autre membre, fusion en *merge commit*.
- Messages de commit : `type(scope): message` (feat, fix, test, docs, style, refactor, chore, ci).

## Usage de l'IA

Des assistants IA ont été utilisés pour accélérer le développement. Chaque membre a relu, compris et testé le code de sa partie.
