# Code walkthrough and interview preparation

1. `Program.cs` wires up MVC, SQL Server, Identity, authorization, antiforgery and dependency injection.
2. `Models/Entities.cs` defines Product, Sale, SaleItem and StockMovement. SaleItem stores original prices and cost so historical invoices/reports are independent of later catalog changes.
3. `AppDbContext` maps the entities, sets a unique SKU index, restricts deletion and prevents negative quantities at the database level. `SeedData` sets up the two roles and optional demonstration data.
4. `AccountController` handles sign-in using Identity, which hashes passwords. `UsersController` permits only Admin to create Staff logins. Authorization is enforced in controllers, not merely by hiding links.
5. `ProductsController` handles search, create/edit, archive/restore and stock adjustments. `rowversion` detects conflicting updates rather than silently overwriting stock.
6. `SalesService` validates the requested products and quantities, retrieves actual prices from SQL Server, decreases inventory and stores sale, line items and movement records inside one database transaction. If a write fails, the transaction is not committed.
7. `HomeController` and `ReportsController` calculate revenue and gross profit. Business date boundaries are computed in Sri Lanka time and converted to UTC for database queries.
8. Razor views render HTML; CSS handles layout; JavaScript updates the checkout preview and mobile navigation. The server never trusts client-side totals.

## Explain in an interview
- MVC separates data, UI and request-handling logic.
- EF Core maps C# entities to SQL tables; LINQ provides typed queries.
- A transaction ensures inventory and invoice writes succeed or roll back together.
- Optimistic concurrency uses a row version to catch conflicting updates.
- Authentication verifies identity; authorization controls which actions are allowed.
- Gross profit is revenue minus recorded product costs, not net profit.

## Make it yours
Change the business branding and add one feature independently, e.g. supplier management or barcode search. Create your own screenshots, execute the acceptance checklist, and commit each meaningful improvement. Be clear in interviews about what you implemented and what was assisted.

Suggested CV entry after successful setup and personal verification:

**StockFlow — Inventory & Sales Management System** | C#, ASP.NET Core MVC, EF Core, SQL Server, JavaScript
- Implemented an inventory and sales workflow with role-based access, stock movement auditing and transactional checkout.
- Added responsive dashboards, printable invoices and date-filtered sales reporting with CSV export.

Adapt the wording to your actual contributions; add your repository URL after upload.
