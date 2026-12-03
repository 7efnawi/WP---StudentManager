# Student Manager — Windows Programming I (Take-Home Project)

A three-part C# / .NET 10 solution combining Console OOP, Windows Forms UI, and parameterized ADO.NET with SQL Server (`StudentDb`).

## Solution Structure

- **`StudentManager.Core/`** — Console application (OOP hierarchy: `IGradable`, `Person`, `Student`, `Teacher`, `StudentAnalytics`, `do-while` + `switch` menu, `TryParse` input loops, up to 20 students).
- **`StudentManager.App/`** — Windows Forms desktop application (`LoginForm` with 3-attempt lockout, `MainForm` with `MenuStrip`, `StatusStrip`, `Timer`, `ColorDialog`, `DataGridView`, parameterized `StudentRepository`, live `LIKE` search, `ExecuteScalar` stats, and `Student.GetLetter()`).
- **`StudentManager.Tests/`** — MSTest suite covering domain rules, analytics, login lockout, and SQL Server repository CRUD/search/stats.
- **`StudentDb.sql`** — SQL setup script creating `StudentDb`, `dbo.Students`, and 3 seed rows.

## Setup & Run

1. **Provision Database (`StudentDb`):**
   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -C -i StudentDb.sql
   ```
   *(Configured for `.\SQLEXPRESS` in `StudentManager.App/Data/Db.cs`; see comment if switching to `(localdb)\MSSQLLocalDB`.)*

2. **Build & Test:**
   ```powershell
   dotnet build StudentManager.sln
   dotnet test StudentManager.sln
   ```

3. **Run Console App (Part 1):**
   ```powershell
   dotnet run --project StudentManager.Core/StudentManager.Core.csproj
   ```

4. **Run Windows Forms App (Part 2 & 3):**
   ```powershell
   dotnet run --project StudentManager.App/StudentManager.App.csproj
   ```
   - Default credentials: **`admin`** / **`1234`** (locks after 3 failed attempts).

## Screenshots

### Login Screen (`LoginForm`)
![Login Screen](docs/screenshots/Screenshot%202026-12-03%20190548.png)

### Main Dashboard (`MainForm` — CRUD, Live Search & Stats)
![Main Dashboard](docs/screenshots/Screenshot%202026-12-03%20190449.png)
