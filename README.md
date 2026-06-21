# Vehicle Repair Workshop System

Semester project — Advanced Programming (COSC-5136), built to match the
feature requirements document exactly.

👥 Contributors

Muneeb Iftikhar F23BDOCS1E02137

M Shoaib F23BDOCS1E02171
## Tech Stack
- C# / .NET 10, Windows Forms
- SQL Server (raw ADO.NET via Microsoft.Data.SqlClient — no ORM)
- LiveCharts2 (LiveChartsCore.SkiaSharpView.WinForms)

## Setup

### 1. Database
Open SSMS / Visual Studio SQL Server Object Explorer, connect to your
local SQL Server instance, then run `schema.sql`. It will:
- Create the `WorkshopDB` database
- Create 5 tables (`Customers`, `Vehicles`, `Technicians`, `SpareParts`, `JobCards`)
  — all with `NVARCHAR` primary keys and **no FK constraints**, as required
- Insert sample seed data

### 2. Connection String
Open `App.WindowsApp\App.config` and adjust the `Server=` value if your
SQL Server instance name is different from `.\SQLEXPRESS`:

```xml
<add name="WorkshopDB"
     connectionString="Server=.\SQLEXPRESS;Database=WorkshopDB;Trusted_Connection=True;TrustServerCertificate=True;" />
```

### 3. Run
Open `WorkshopSystem.sln` in Visual Studio 2022, set **App.WindowsApp**
as the startup project, restore NuGet packages, and press F5.

## Project Structure

```
App.Core/                      Class library — no UI references
├── Models/                    Customer, Vehicle, Technician, SparePart, JobCard
├── Enums/                     JobStatus, FormMode
├── Interfaces/                ICustomerService, IVehicleService, ITechnicianService,
│                               IPartService, IJobCardService
└── Services/                  DbCustomerService, DbVehicleService, DbTechnicianService,
                                DbPartService, DbJobCardService
                                (ADO.NET, SqlParameter everywhere, using blocks)

App.WindowsApp/                References App.Core
├── App.config                 Connection string lives here (not hardcoded)
├── Program.cs                 Reads connection string, wires up services
├── MainForm                   Side-panel navigation shell + status bar
├── Controls/                  One UserControl per entity
│   ├── DashboardView          Summary cards + 2 LiveCharts2 charts (async load)
│   ├── CustomersView
│   ├── VehiclesView
│   ├── JobCardsView
│   ├── PartsView
│   └── TechniciansView
├── Forms/                     Mode-driven (Add/Edit/View) popup forms
│   ├── CustomerForm
│   ├── VehicleForm
│   ├── TechnicianForm
│   ├── PartForm
│   ├── AdjustStockForm
│   └── JobCardForm
└── Helpers/
    └── IdGenerator            Generates NVARCHAR IDs like CUS-7F3A2B
```

## Required Features — Status

| Feature | Status |
|---|---|
| App.Core class library (models, interfaces, services) | ✅ |
| App.WindowsApp referencing App.Core | ✅ |
| 5 entity models | ✅ |
| SQL Server DB, 3+ tables, NVARCHAR PKs, no FK constraints | ✅ |
| Connection string in App.config | ✅ |
| One DbService per entity implementing App.Core interface | ✅ |
| All 5 CRUD methods (GetAll, GetById, Add, Update, Delete) | ✅ |
| SqlParameter everywhere — no string concatenation | ✅ |
| Connections wrapped in `using` blocks | ✅ |
| MainForm shell with side-panel navigation | ✅ |
| One UserControl per entity | ✅ |
| DataGridView bound via BindingSource | ✅ |
| Toolbar: Add / Edit / View / Delete / Refresh | ✅ |
| Mode-driven form (enum-based Add/Edit/View) | ✅ |
| Field + numeric validation with MessageBox feedback | ✅ |
| Confirm-before-delete (Yes/No MessageBox) | ✅ |
| LiveCharts2, 2+ chart types, real DB data, refreshes on change | ✅ |

## Recommended Features — Status

| Feature | Status |
|---|---|
| Search + dropdown filter | ✅ (search on every view; status filter on Job Cards; low-stock filter on Parts) |
| Dashboard combining stats + charts | ✅ |
| Async operation (`GetAllAsync`) | ✅ (used by Dashboard) |
| Status bar (user / record count / last action) | ✅ |
| Column sorting by clicking header | ✅ (every grid) |
| Loading indicator / disabled UI during long operations | ✅ (Dashboard async load) |

## Notes on Design Decisions

- **No FK constraints**: relationships (e.g. Vehicle → Customer) are
  enforced in the UI (dropdowns only show valid IDs) and joined at
  query time in the `DbXService` classes purely for display — this
  matches the spec's explicit instruction.
- **IDs**: generated client-side via `IdGenerator` as short prefixed
  strings (e.g. `CUS-A1B2C3`) before insert, satisfying the
  NVARCHAR-ID requirement without needing database-side identity
  columns.
- **Mode-driven forms**: each entity has exactly one form class; the
  `FormMode` enum (`Add` / `Edit` / `View`) controls field
  enabled/disabled state and which buttons are shown, rather than
  having 3 separate forms per entity.
