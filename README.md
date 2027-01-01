# EduCore SMS — Student Management System

A modern, responsive, full-stack **Student Management System** built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **SQL Server**, **ASP.NET Core Identity**, **Bootstrap 5**, and **Chart.js**.

Designed as an academic administration portal with clean MVC architecture, dependency injection, asynchronous database access, strong validation, CSRF protection, and role-based authentication.

---

## Screenshots

| Admin Login | Executive Dashboard |
| :---: | :---: |
| ![Login Page](docs/screenshots/login.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Student Directory | Student Profile |
| :---: | :---: |
| ![Students List](docs/screenshots/students.png) | ![Student Details](docs/screenshots/student-details.png) |

| Course Catalog | Course Details & Student Assignment |
| :---: | :---: |
| ![Courses List](docs/screenshots/courses.png) | ![Course Details](docs/screenshots/course-details.png) |

| Mobile Responsive Dashboard |
| :---: |
| ![Mobile Dashboard](docs/screenshots/dashboard-mobile.png) |

---

## Key Features

### Dashboard & Analytics
- Live KPI cards: **Total Students**, **Active Students**, **Inactive Students**, and **Total Courses** (all clickable drill-down links).
- Interactive **Chart.js** visualizations (self-hosted locally, no CDN required):
  - Enrollment distribution by course (bar chart)
  - Active vs. Inactive status split (doughnut chart) + gender summary
  - 6-month student registration trend (line/area chart)
- Course seat capacity progress bars.
- Recently registered students table with quick View and Edit actions.

### Student Management (Full CRUD)
- **Auto-generated Student IDs** (e.g., `STU-2026-0001`) backed by a collision-free SQL Server `SEQUENCE` (`dbo.StudentCodeSeq`).
- Complete fields: Full Name, Email (unique), Phone Number, Gender, Date of Birth (with realistic age validation), Address, Course assignment, Admission Date, Status (`Active` / `Inactive`), plus audit timestamps (`CreatedAt`, `UpdatedAt`).
- **Search & Multi-Filter**: Search by name, email, Student ID, or phone; filter by Course and Status; sort by Newest, Name A–Z/Z–A, Admission Date, or Student ID.
- **Server-Side Pagination** with configurable page sizes (`5`, `10`, `25`, `50`) and record range display.
- **Quick Status Toggle** (Active ↔ Inactive) with antiforgery protection.
- **CSV Export** honoring active search/filter criteria, with CSV formula-injection neutralization.
- **Stylish Bootstrap 5 Delete Confirmation Modal** before permanent deletion.

### Course Management
- Responsive course catalog cards showing code, department, duration, credits, enrollment count, and seat utilization bars.
- Add, edit, search, filter (Active/Inactive), and delete courses.
- **Assign & Reassign Students**: Dedicated Course Details page lets admins assign existing students from other courses or move enrolled students to a different course directly.
- **Safe Deletion Protection**: Prevents deleting courses that still have enrolled students via UI warning, server-side check, and SQL Server `ReferentialAction.Restrict`.

### Authentication & Security
- **ASP.NET Core Identity** with custom `AdminUser` entity persisted in the **`AdminUsers`** table.
- Salted PBKDF2 password hashing, account lockout after 5 failed attempts, `HttpOnly` cookie sessions (`SameSite=Lax`), and role-based `[Authorize(Roles = "Admin")]` protection.
- Global CSRF protection via `AutoValidateAntiforgeryTokenAttribute`.
- Dual **server-side** (DataAnnotations + custom date validation + DB unique constraints) and **client-side** (jQuery Unobtrusive Validation + remote email/course-code uniqueness checks) validation.
- Admin **Profile** editing and **Change Password** pages.
- Custom branded error handling (`Error` and `404` / `403` status code pages) and structured logging.

---

## Technology Stack

| Layer | Technology |
| :--- | :--- |
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# 14 |
| ORM | Entity Framework Core 10.0.16 |
| Database | Microsoft SQL Server (LocalDB / SQL Server / Express) |
| Auth | ASP.NET Core Identity 10.0.16 |
| UI | HTML5, CSS3, Bootstrap 5, Bootstrap Icons 1.11.3 (local) |
| Charts | Chart.js 4.4.7 (local) |
| Validation | jQuery Validation + Unobtrusive + DataAnnotations |

---

## Project Structure

```text
Student Management System/
├── Controllers/
│   ├── AccountController.cs      # Login, Logout, Profile, ChangePassword, AccessDenied
│   ├── CoursesController.cs      # Course CRUD, student assignment, unique code check
│   ├── DashboardController.cs    # Analytics dashboard
│   ├── HomeController.cs         # Root redirect & error/status code pages
│   └── StudentsController.cs     # Student CRUD, search/filter/sort/paging, CSV export
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core + Identity DbContext, indexes, FK, sequence
│   ├── DbInitializer.cs          # Auto-migration & idempotent sample data seeding
│   └── Migrations/               # EF Core migrations (InitialCreate)
├── Models/
│   ├── AdminUser.cs              # Custom IdentityUser -> AdminUsers table
│   ├── Course.cs                 # Course entity
│   ├── Enums.cs                  # Gender & StudentStatus enums
│   ├── ErrorViewModel.cs
│   ├── Student.cs                # Student entity
│   └── Validation/               # Custom birth-date & non-future date attributes
├── Services/
│   ├── CourseService.cs          # Async course operations & student assignment
│   ├── DashboardService.cs       # Aggregated KPI & chart queries
│   ├── ServiceResult.cs          # Typed result helper
│   └── StudentService.cs         # Async student CRUD, paging, CSV export
├── ViewModels/                   # Dedicated form/list/detail ViewModels & PaginatedList<T>
├── Views/
│   ├── Account/                  # Login, Profile, ChangePassword, AccessDenied
│   ├── Courses/                  # Index, Details, Create, Edit, _CourseFormFields
│   ├── Dashboard/                # Index (KPIs, Chart.js, recent students)
│   ├── Shared/                   # _Layout, _AuthLayout, modals, alerts, error pages
│   └── Students/                 # Index, Details, Create, Edit, _StudentFormFields
├── wwwroot/
│   ├── css/site.css              # Design system tokens, sidebar, cards, auth layout
│   ├── js/site.js                # Drawer toggle, delete modal wiring, auto-dismiss alerts
│   ├── js/dashboard.js           # Chart.js bar, doughnut, and line charts
│   └── lib/                      # Local Bootstrap, Icons, jQuery, Validation, Chart.js
├── docs/screenshots/             # Portfolio screenshots
├── appsettings.json              # Connection string & logging configuration
├── dotnet-tools.json             # Pinned local dotnet-ef tool (10.0.16)
└── Program.cs                    # DI, Identity, CSRF filter, pipeline, startup seed
```

---

## Database Schema

Key tables created by EF Core migrations:

- **`AdminUsers`** (with `AdminRoles`, `AdminUserRoles`, `AdminUserClaims`, `AdminUserLogins`, `AdminUserTokens`, `AdminRoleClaims`) — ASP.NET Core Identity tables.
- **`Courses`** — Unique index on `CourseCode`; indexed on `Name`.
- **`Students`** — Unique indexes on `StudentCode` and `Email`; indexed on `Status`, `AdmissionDate`, `FullName`, and `CourseId`.
  - Relationship: **One `Course` → Many `Students`** (`FK_Students_Courses_CourseId`, `ON DELETE RESTRICT`).
- **`dbo.StudentCodeSeq`** — SQL Server sequence used to generate sequential, collision-free student IDs (`STU-YYYY-0001`).

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (included with Visual Studio) **or** SQL Server / SQL Server Express

### 1. Clone the Repository
```bash
git clone <your-repo-url>
cd "Student Management System"
```

### 2. Configure the Connection String
The default configuration in `appsettings.json` uses SQL Server LocalDB:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StudentManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```
If you are using a different SQL Server instance, update `DefaultConnection` accordingly:
- **SQL Server Express**: `Server=.\\SQLEXPRESS;Database=StudentManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
- **Default SQL Server instance**: `Server=.;Database=StudentManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

> **Tip:** To override the seeded admin password or connection string without committing secrets, use [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):
> ```bash
> dotnet user-secrets init
> dotnet user-secrets set "SeedAdmin:Password" "YourStrongPass!2026"
> ```

### 3. Restore Dependencies & Local Tools
```bash
dotnet restore
dotnet tool restore
```

### 4. Apply Database Migrations
This repository includes a pinned local `dotnet-ef` manifest (`dotnet-tools.json`). Run:
```bash
dotnet tool run dotnet-ef database update
```

*(Alternatively, the application automatically calls `Database.MigrateAsync()` and seeds initial data on startup.)*

#### Creating New Migrations (Development)
```bash
dotnet tool run dotnet-ef migrations add <MigrationName> -o Data/Migrations
dotnet tool run dotnet-ef database update
```

#### Generating SQL Migration Script (Production)
```bash
dotnet tool run dotnet-ef migrations script --idempotent -o migrate.sql
```

### 5. Run the Application
```bash
dotnet run --launch-profile http
```
Then open **http://localhost:5107** in your browser. (Or use `--launch-profile https` for **https://localhost:7172**.)

---

## Default Demo Credentials

On first startup, `DbInitializer` seeds:
- **1 Administrator account**
- **6 Academic Courses** (`CS-301`, `DS-204`, `SE-402`, `CY-210`, `BA-105`, `UX-112`)
- **18 Realistic Students** (14 Active, 4 Inactive) spread across the past 6 months

| Field | Value |
| :--- | :--- |
| Email | `admin@sms.edu` |
| Password | `Admin@12345` |

> **Security Note:** These credentials are provided strictly for local development and portfolio demos. Change the password immediately via **Change Password** (or override `SeedAdmin:Password` via environment variables / User Secrets) before deploying to any shared or production environment.

---

## Security Highlights
- Global `AutoValidateAntiforgeryTokenAttribute` enforces CSRF token validation on all state-changing requests.
- Dedicated ViewModels with explicit `[Bind(...)]` attributes prevent over-posting / mass-assignment attacks.
- `LocalRedirect` prevents open-redirect vulnerabilities on sign-in return URLs.
- Unique email and course-code constraints enforced at both the application layer and SQL Server index level.
- CSV export neutralizes spreadsheet formula injection (`=`, `+`, `-`, `@`).
- Passwords hashed with ASP.NET Core Identity PBKDF2 with automatic lockout after repeated failures.
