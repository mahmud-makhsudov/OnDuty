# <img src="docs/images/logo.svg" alt="OnDuty" width="320">

Shows restaurant staff which manager is on duty right now.

## Repository layout

| Folder | Contents |
| --- | --- |
| `src/api` | ASP.NET Core API (.NET 10) |
| `src/web` | React + TypeScript web app |
| `infra` | Azure infrastructure (Bicep) |
| `docs/adr` | Architecture Decision Records |

## Running locally

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download), [Node.js](https://nodejs.org/) (LTS) and [Docker Desktop](https://www.docker.com/products/docker-desktop/).

Run every command from the repository root unless it says otherwise.

### First-time setup

```bash
# Start PostgreSQL and the Mailpit email inbox
docker compose up -d

# Store the database connection string outside the repository
dotnet user-secrets set "ConnectionStrings:OnDuty" "Host=localhost;Database=onduty;Username=onduty;Password=<password>" --project src/api/OnDuty.Api

# Install the Entity Framework tool and create the tables
dotnet tool restore
dotnet ef database update --project src/api/OnDuty.Persistence --startup-project src/api/OnDuty.Api

# Install the web app's packages
cd src/web
npm ci
```

Replace `<password>` with the local PostgreSQL password: the default in `docker-compose.yml`, or your own if you set one in `.env`.

### Every time

```bash
docker compose up -d

# API on http://localhost:5080
dotnet run --project src/api/OnDuty.Api --launch-profile http

# Web app on http://localhost:5173 (in a second terminal)
cd src/web
npm run dev
```

After pulling changes that add a migration, run the `dotnet ef database update` command again.

| Service | URL |
| --- | --- |
| Web app (demo restaurant) | http://localhost:5173/r/demo-kitchen |
| API health check | http://localhost:5080/api/health |
| Mailpit (local email inbox) | http://localhost:8025 |
| PostgreSQL | `localhost:5432`, database `onduty`, user `onduty` |

Stop the services with `docker compose down` (add `-v` to also delete the local database).

## Architecture decisions

Key technical decisions are recorded in [docs/adr](docs/adr).
