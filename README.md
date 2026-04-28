# Wokha Human-Elephant Conflict Monitor

ASP.NET Core MVC portal for district-level monitoring of human-elephant conflict in Wokha. The first version includes:

- Dashboard counters for reports, active cases, high-risk incidents, and elephants logged.
- Leaflet/OpenStreetMap map centered on Wokha with incident markers.
- Field entry form for sightings, crop damage, injuries, corridor movement, response status, and follow-up notes.
- SQLite database using Entity Framework Core for local development.
- Seed data for Wokha town fringe, Doyang reservoir belt, and Bhandari agricultural block.

## Run locally

Install the .NET 8 SDK, then run:

```powershell
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run`, usually `https://localhost:5001` or `http://localhost:5000`.

The app creates `wokha-monitoring.db` automatically on first run.

## Deploy on Render

This repo includes a `Dockerfile` and `render.yaml`.

1. Push this project to GitHub.
2. In Render, choose **New > Blueprint**.
3. Connect the GitHub repository.
4. Select the `render.yaml` file and deploy.

Render will create:

- A Docker web service for the ASP.NET Core portal.
- A Render Postgres database.
- A `DATABASE_URL` environment variable used by the app in production.

For local development, the app still uses SQLite. On Render, it uses Postgres automatically.

## Suggested production path

For a real district monitoring deployment, continue with PostgreSQL and later enable PostGIS when you need geospatial queries, corridor analysis, role-based access, and reliable backups.
