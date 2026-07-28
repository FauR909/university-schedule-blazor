# University Schedule Web App

A lightweight single-page web application for tracking university group schedules, built with Blazor Server (.NET 8) and deployed to Azure App Service.

Originally built as a small personal project to help track a weekly class schedule — no database needed, just a JSON file and a clean UI for switching between days and week types (even/odd week).

![App demonstration](images/demo.png)

## Live demo

> Note: hosted on Azure App Service Free Tier, so the app "sleeps" after periods of inactivity — the first load may take a few extra seconds while it cold-starts.

🔗 https://menm12-shedule-hdhsc8euarb7awc6.polandcentral-01.azurewebsites.net/

## Tech stack

- **.NET 8** / **Blazor Server** (Interactive Server render mode)
- **C#** for services and models
- **JSON** file as a lightweight data source (no database required — deliberate KISS choice for a small, static dataset)
- **Bootstrap** for base styling
- **Azure App Service** (Free Tier) for hosting

## Features

- View schedule by day of the week
- Toggle between even/odd week schedules
- Auto-highlights the current day
- Simple, dependency-free data layer (JSON parsing via `System.Text.Json`)

## Running locally

```bash
git clone <this-repo-url>
cd "MENM_12_SCHEDULE"
dotnet restore
dotnet run
```

The app will be available at `https://localhost:5001` (or the port shown in the console).

## Project structure

```
├── Components/         # Razor components (pages, layout)
├── Models/             # Lesson / DaySchedule / RootSchedule data models
├── Services/           # ScheduleService — loads and parses schedule.json
├── schedule.json       # Schedule data source
└── wwwroot/            # Static assets (CSS, images)
```

## Deployment

Deployed via Visual Studio's built-in "Publish" workflow directly to Azure App Service (Free Tier).

**Possible next steps / improvements:**
- Move data storage to Azure Blob Storage or Azure SQL / Cosmos DB if the dataset grows
- Set up CI/CD via GitHub Actions for automated deployments on push to `main`
- Add unit tests for `ScheduleService`

## Why no database?

For a small, static, single-group schedule, a local JSON file is simpler and cheaper to maintain than a full database — a deliberate KISS (Keep It Simple, Stupid) trade-off rather than an oversight.
