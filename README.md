# OffTheGrid — WCF Service (Backend)

Youtube video presentation: [Presentation](https://youtu.be/rh1yDe9KVV8)

The data and business-logic layer for the **OffTheGrid** e-commerce project. It exposes
a WCF service (`Service2.svc`) consumed by the OffTheGrid website, and uses LINQ to SQL
over a SQL Server LocalDB database.

> **Group project.** Built by a team of four as a university project. This fork is
> maintained for portfolio purposes; the original team repository is linked as `upstream`.
> See [Team & contributions](#team--contributions).

## What it does

- Products and categories (list, search, get by id, add/edit, availability)
- Users (registration, login/authentication, profile)
- Cart → orders, invoices, and invoice lines
- Admin reporting queries

## Tech stack

- **WCF** service (`basicHttpBinding`) on .NET Framework 4.7.2, C#
- **LINQ to SQL** (`DataClasses1.dbml`) for data access
- **SQL Server LocalDB**
- Passwords hashed with SHA-1 before storage (`Secrecy.cs`)

## Database setup

The database is **not** committed (it previously held test data including card
details — see the note below). Recreate a clean sample database locally:

```powershell
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i Database-Setup.sql
```

This creates a `Database1` database with the full schema, the real sample product
catalogue, and two demo accounts (both with password `00000000`):

| Role     | Email                |
| -------- | -------------------- |
| Customer | customer@example.com |
| Admin    | admin@example.com    |

The connection string in `Web.config` points at `(LocalDB)\MSSQLLocalDB`,
database `Database1`.

## Running locally

1. Run `Database-Setup.sql` (above).
2. Open `GroupProject.sln` in Visual Studio 2022 and press **F5**, or run with IIS
   Express on port **55007**:
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"<path-to-this-repo>" /port:55007
   ```
3. Confirm it is up: open `http://localhost:55007/Service2.svc?wsdl`.
4. Start the website (separate repo) — it expects the service on `http://localhost:55007`.

## Team & contributions

A four-person university group project, split into backend and frontend.

**Backend — this repo (WCF service + LINQ to SQL data layer):**
- Bradley Thutse
- Njabulo Zwane ([Inno2580](https://github.com/Inno2580))

**Frontend — the [website repo](https://github.com/keitu-lab/GroupProject):**
- Keitumetse Hlahane ([Keitumain](https://github.com/Keitumain))
- Bradley Mamogobo ([Bradley-mams](https://github.com/Bradley-mams))

Original team repository: https://github.com/keitu-lab/GroupProjectService
