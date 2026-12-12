# Setup from zero

## 1. Install the tools
- .NET 10 SDK (not just the runtime): https://dotnet.microsoft.com/download/dotnet/10.0
- SQL Server Express LocalDB: https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb
- Git: https://git-scm.com/downloads
- Optional: Visual Studio with ASP.NET and web development workload, or VS Code with C# Dev Kit.

## 2. Open the project
Extract the ZIP. Open a terminal in the `StockFlow` folder. Run `dotnet --info` and `sqllocaldb info`. If `MSSQLLocalDB` is absent, create/start it:

```powershell
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

## 3. Set your password and run

```powershell
dotnet restore
dotnet user-secrets set "Seed:AdminPassword" "REPLACE_WITH_A_UNIQUE_STRONG_PASSWORD"
dotnet dev-certs https --trust
dotnet run
```

Open the HTTPS URL printed in the terminal (default https://localhost:7142). Use `admin@stockflow.local` and your chosen password. The app creates the database automatically on the first launch. Sample products are seeded only in Development. For non-development use environment variable `Seed__AdminPassword` on the first run; never put it in source control.

## Alternative: SQL Server Express or another SQL Server
For an instance named `SQLEXPRESS`, use Windows authentication, if configured:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=StockFlowDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=False"
```

For a local SQL-authentication server, use your actual host, credentials and port, storing the connection string as a user secret or environment variable `ConnectionStrings__DefaultConnection`. Ensure the login can create the database and schema on first run. LocalDB is Windows-only. Linux/macOS users need an accessible SQL Server instance. This code does not support MySQL or SQLite unchanged.

## Common errors
- `dotnet not recognized`: install SDK, restart terminal.
- `Cannot connect to SQL Server`: check instance name, startup, permissions, and connection string.
- `Set Seed:AdminPassword`: run the user-secrets command in the project folder before starting.
- Password validation error: use at least 10 characters, including uppercase, lowercase, numbers and a symbol.
- HTTPS warning: trust the development certificate; use the HTTPS URL printed by the app.
- Port conflict: stop the other app or change Properties/launchSettings.json.
- Schema changed during development: `EnsureCreated` cannot upgrade an existing schema. For disposable demo data only, back up anything needed and delete the local `StockFlowDb` in SQL Server Management Studio, then restart. For existing real data, use a planned migration path instead.

## Upload to GitHub
Create an empty public repository called `stockflow-inventory-sales` on GitHub; do not initialize it with a README if you already have these files. In the extracted project directory:

```bash
git init
git add .
git status
git commit -m "Initial StockFlow inventory and sales application"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/stockflow-inventory-sales.git
git push -u origin main
```

Replace `YOUR_USERNAME` with your GitHub username. Authenticate using Git Credential Manager or GitHub's supported sign-in methods. Inspect `git status` before committing and never upload credentials, personal data or database files. GitHub Actions automatically attempts the build after push. A GitHub repository hosts code; GitHub Pages cannot run this ASP.NET/SQL Server backend. A live application requires separate hosting.
