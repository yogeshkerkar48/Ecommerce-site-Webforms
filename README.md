# Legacy eCommerce — ASP.NET Web Forms

A small eCommerce web application (product catalog, cart, checkout, accounts) built on
**.NET Framework 4.7** with **ASP.NET Web Forms**. It was migrated from an original ASP.NET MVC 5
version; the UI layer was rebuilt in Web Forms while the business, data, and database layers were
reused unchanged.

## Tech stack

- **.NET Framework 4.7**, C#
- **ASP.NET Web Forms** — master page, `.aspx` pages, user controls (`.ascx`), UpdatePanel (AJAX)
- **Entity Framework 6** — data access (database-first EDMX)
- **ASP.NET Identity + OWIN** — authentication (cookie-based)
- **Unity** — dependency injection
- **SQL Server Express** — database (`LegacyEcommerceDb`)
- **Bootstrap 3 + jQuery** — styling & DataTables

## Architecture (layered)

```
Ecommerce.Web       → UI: Web Forms pages, master, user controls
Ecommerce.Services  → business logic (ProductService, CartService, CheckoutService, OrderService)
Ecommerce.Data      → data access (Entity Framework + repositories)
Ecommerce.Core      → shared models, view-models, and interfaces
```

The UI never touches the database directly: **page → service → repository → database**.

## Features

- Product catalog with category filtering, price range, and sorting (AJAX via UpdatePanel)
- Product detail page with image gallery and variants
- Session-based shopping cart (add / update quantity / remove) with a live header mini-cart
- 4-step checkout wizard: **Address → Shipping → Payment → Confirmation** (with step guards)
- User registration, login/logout, and order history (ASP.NET Identity)
- Config-based page authorization (e.g. "My Orders" requires login)

## Prerequisites

- Windows with **Visual Studio 2019/2022** (or MSBuild) and the **.NET Framework 4.7** targeting pack
- **SQL Server Express** running on `.\SQLEXPRESS`
- IIS Express (bundled with Visual Studio)

## Database setup (one time)

Run the scripts in `database/` **in order** (via SQL Server Management Studio or `sqlcmd`):

```powershell
sqlcmd -S .\SQLEXPRESS -E -i "database\01_create_database.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\02_create_tables.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\03_seed_data.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\04_create_identity_tables.sql"
```

The connection strings live in `src/LegacyEcommerce/Ecommerce.Web/Web.config`
(`LegacyEcommerceDbEntities` for EF, `DefaultConnection` for Identity).

## Running the app

### Option A — Visual Studio
1. Open `src/LegacyEcommerce/LegacyEcommerce.sln`.
2. Set **Ecommerce.Web** as the startup project.
3. Press **F5** (debug) or **Ctrl+F5** (run). NuGet packages restore automatically on build.

### Option B — IIS Express (command line)
```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"src\LegacyEcommerce\Ecommerce.Web" /port:52000
```
Then browse to <http://localhost:52000/>.

> **Note:** NuGet `packages/` are not committed (see `.gitignore`); they restore on build or via
> `nuget restore`.

## Project structure

```
Assignment-webforms/
├─ database/                     SQL scripts (create DB, tables, seed, identity)
├─ docs/                         Migration plan, guides, comparison (local only — gitignored)
├─ src/LegacyEcommerce/
│  ├─ Ecommerce.Web/             ASP.NET Web Forms UI
│  │  ├─ Site.Master             shared layout (navbar, sidebar, mini-cart, ScriptManager)
│  │  ├─ Default / Products / ProductDetail / Cart .aspx
│  │  ├─ Account/                Login, Register, Orders
│  │  ├─ Checkout/               Address → Shipping → Payment → Confirmation
│  │  ├─ Controls/               Sidebar, MiniCart, ProductList, CartTable (.ascx)
│  │  ├─ Infrastructure/         BasePage, BaseControl, session helpers
│  │  └─ App_Start/              UnityConfig (DI), IdentityConfig, Startup.Auth
│  ├─ Ecommerce.Services/        business logic
│  ├─ Ecommerce.Data/            EF model + repositories
│  └─ Ecommerce.Core/            models, view-models, interfaces
└─ LegacyEcommerce.sln
```

## Notes on the MVC → Web Forms migration

- Controllers → `.aspx` pages + code-behind; Razor views → Web Forms markup + user controls.
- `_Layout.cshtml` → `Site.Master`; partials/child-actions → `.ascx` controls.
- MVC AJAX (jQuery) → `UpdatePanel`; `[Authorize]` → `Web.config` `<location>` rules;
  anti-forgery token → `ViewStateUserKey`.
- The `Core`, `Services`, and `Data` projects and the **database are unchanged** between versions.

See the `docs/` folder for the full migration plan, a beginner guide, an MVC-vs-Web Forms comparison,
and a parity checklist.
