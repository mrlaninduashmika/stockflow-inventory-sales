# StockFlow — Inventory & Sales Management System

StockFlow is a portfolio web application for small retail businesses, built with C#, ASP.NET Core MVC, Entity Framework Core and SQL Server. It combines inventory tracking, point-of-sale checkout, printable invoices and sales reporting in a responsive interface. Currency is LKR; business dates use Sri Lanka time (UTC+05:30).

## Features

- Dashboard with active products, low-stock alerts, daily revenue, inventory value and seven-day sales activity.
- Admin and Staff sign-in using ASP.NET Core Identity; role-based authorization and login lockout.
- Create, search, update, archive and restore products; unique SKUs and reorder levels.
- Stock receipts/removals with reasons and an audit history.
- Multi-product checkout with live totals, server-side pricing, stock validation, SQL transaction and optimistic concurrency using rowversion.
- Historical invoices with original product names/prices, printable or saveable as PDF via the browser.
- Date-filtered revenue and gross-profit reports, CSV export and staff account creation.

## Stack

| Layer | Technology |
|---|---|
| Backend | C# / ASP.NET Core MVC (.NET 10) |
| Frontend | Razor, HTML, CSS, vanilla JavaScript |
| Database | SQL Server / EF Core |
| Authentication | ASP.NET Core Identity |
| CI | GitHub Actions build workflow |

## Quick start (Windows)

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and SQL Server Express **LocalDB** (from Visual Studio Installer or SQL Server Express setup). VS Code or a compatible Visual Studio installation is optional. Verify `dotnet --version` and `sqllocaldb info`.
2. Open PowerShell in the folder containing `StockFlow.csproj`. Run:

```powershell
dotnet restore
dotnet user-secrets set "Seed:AdminPassword" "YOUR_OWN_STRONG_PASSWORD"
dotnet dev-certs https --trust
dotnet run
```

Replace `YOUR_OWN_STRONG_PASSWORD` with a unique password of at least 10 characters, including upper/lowercase, a digit and a symbol. Never commit your password. The app creates `StockFlowDb` and sample inventory on its first successful development startup. Sign in at `https://localhost:7142` with `admin@stockflow.local` and the password you set. For an existing admin, changing the seed password does not reset that account. You may set `Seed:AdminEmail` before the first run to use another email.

If LocalDB is unavailable, use an existing SQL Server instance and override `ConnectionStrings:DefaultConnection` using user secrets. See [setup notes](docs/SETUP.md). The initial database is created by EF Core `EnsureCreated`, not a migration. Do not use an existing database containing unrelated tables.

## User roles

| Capability | Admin | Staff |
|---|---|---|
| Dashboard, inventory and stock history | Yes | Yes |
| Create/edit/archive products, adjust stock | Yes | No |
| Create sales and view/print invoices | Yes | Yes |
| Sales reports and CSV | Yes | No |
| Create staff accounts | Yes | No |

## Architecture

```mermaid
flowchart LR
    Browser --> MVC[ASP.NET Core MVC controllers and Razor views]
    MVC --> Identity[ASP.NET Core Identity]
    MVC --> Service[Sales service]
    MVC --> EF[EF Core DbContext]
    Service --> EF
    Identity --> EF
    EF --> SQL[(SQL Server)]
```

```mermaid
erDiagram
    PRODUCT ||--o{ SALE_ITEM : referenced_by
    SALE ||--|{ SALE_ITEM : contains
    PRODUCT ||--o{ STOCK_MOVEMENT : tracks
```

## Project structure

```text
Controllers/   HTTP endpoints, authorization and validation
Data/          EF Core context and initial data
Models/        Entities and form/view models
Services/      Transactional checkout and business clock
Views/         Razor pages and shared layout
wwwroot/       Responsive CSS and JavaScript
Properties/    Local launch settings
docs/          Setup, walkthrough and manual test checklist
.github/       Continuous integration workflow
```

## Screenshots

### Login
![Login](docs/screenshots/login.png)

### Dashboard
![Dashboard](docs/screenshots/dashboard.png)

### Product Management
![Products](docs/screenshots/products.png)

### Stock Management
![Stock](docs/screenshots/stock.png)

### Sales Management
![Sales](docs/screenshots/sales.png)

### Invoice
![Invoice](docs/screenshots/invoice.png)

### Reports & Analytics
![Reports](docs/screenshots/reports.png)

## Verification and limitations

See [manual acceptance tests](docs/TESTING.md). This source was prepared without an available .NET SDK or SQL Server runtime, so build and end-to-end execution are not verified here. The included CI workflow checks compilation when pushed to GitHub; it does not test the database.

This is a local portfolio application, not a production POS. No taxes, discounts, returns, payments, supplier purchasing, password reset, account deactivation, or production deployment/migration process are included. Reports show gross profit, not net profit. Before production, add migrations, automated integration tests, secure deployment configuration, backups, access lifecycle management and privacy controls. The development SQL connection trusts the local server certificate; use properly validated TLS in production.

## Learning notes

Read [the code walkthrough](docs/WALKTHROUGH.md) and customize the UI and features yourself before presenting this project in an interview. Document your own contributions accurately.
