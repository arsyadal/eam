# EAM Lite — Enterprise Asset Management

A web-based asset management system built with **Blazor Server** and **PostgreSQL**.

## Features

- **Dashboard** — summary stats (total assets, active, in repair, total value, due maintenance)
- **Assets** — CRUD with modal forms, status tracking, QR code generation
- **Categories** — CRUD with inline modal (name, useful life, residual value %)
- **Maintenance** — track service records, upcoming maintenance alerts
- **Reports** — depreciation calculation (straight-line), bar chart by category, CSV export
- **Dark / Light mode** — toggle persisted in localStorage

## Tech Stack

| Layer          | Technology                     |
| -------------- | ------------------------------ |
| Frontend       | Blazor Server (.NET 9)        |
| Backend        | ASP.NET Core Minimal APIs      |
| ORM            | Dapper                         |
| Database       | PostgreSQL                     |
| Scheduler      | Quartz.NET                     |
| QR Code        | QRCoder                       |

## Getting Started

```bash
# 1. Clone
git clone https://github.com/arsyadal/eam.git
cd eam

# 2. Restore & build
dotnet restore
dotnet build

# 3. Setup database (PostgreSQL)
#    Update connection string in appsettings.json
createdb eam
psql -d eam -f scripts/init-db.sql

# 4. Run
dotnet watch --project EAM.Web
```

## Project Structure

```
EAM.Core/           → Entities & Interfaces
EAM.Infrastructure/ → Repositories, Dapper context, SQL queries
EAM.Web/            → Blazor Server UI, services, pages
scripts/            → Database init scripts
```