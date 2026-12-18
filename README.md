# 🎓 Student Manager — Windows Programming I

A three-part C# / .NET 10 solution that grows from console OOP to a Windows Forms desktop app backed by parameterized ADO.NET and SQL Server — with an MSTest suite covering the domain rules and the database layer.

**Take-home project — Windows Programming I, NCT.**

## ✨ Highlights

- **Part 1 — Console OOP**: `IGradable` / `Person` / `Student` / `Teacher` hierarchy, `StudentAnalytics`, menu loop with `TryParse` input validation, up to 20 students
- **Part 2 — Windows Forms UI**: `LoginForm` with 3-attempt lockout, `MainForm` with `MenuStrip`, `StatusStrip`, `Timer`, `ColorDialog`, and a `DataGridView` grid
- **Part 3 — ADO.NET + SQL Server**: parameterized `StudentRepository` (no string-built SQL), live `LIKE` search, `ExecuteScalar` stats, letter grades via `Student.GetLetter()`
- **Tested**: MSTest suite over domain rules, analytics, login lockout, and repository CRUD/search/stats against SQL Server

## 🛠 Tech Stack

C# · .NET 10 · Windows Forms · ADO.NET · SQL Server Express · MSTest

## 📁 Solution Structure

```
├── StudentManager.Core/    # Console app — OOP hierarchy & analytics
├── StudentManager.App/     # WinForms app — login, CRUD grid, live search
├── StudentManager.Tests/   # MSTest suite
└── StudentDb.sql           # Creates StudentDb, dbo.Students + 3 seed rows
```

## 🚀 Setup & Run

**Prerequisites:** .NET 10 SDK, SQL Server Express (`.\SQLEXPRESS`), Windows.

1. **Provision the database**
   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -C -i StudentDb.sql
   ```
   *(Instance configured in `StudentManager.App/Data/Db.cs`; see the comment there if switching to `(localdb)\MSSQLLocalDB`.)*

2. **Build & test**
   ```powershell
   dotnet build StudentManager.sln
   dotnet test StudentManager.sln
   ```

3. **Run the console app (Part 1)**
   ```powershell
   dotnet run --project StudentManager.Core/StudentManager.Core.csproj
   ```

4. **Run the Windows Forms app (Parts 2 & 3)**
   ```powershell
   dotnet run --project StudentManager.App/StudentManager.App.csproj
   ```
   Default credentials: **`admin`** / **`1234`** — locks after 3 failed attempts.

## 📸 Screenshots

### Login Screen (`LoginForm`)
![Login Screen](docs/screenshots/Screenshot%202026-12-03%20190548.png)

### Main Dashboard (`MainForm` — CRUD, Live Search & Stats)
![Main Dashboard](docs/screenshots/Screenshot%202026-12-03%20190449.png)
