# Student Attendance Tracker

A local-first ASP.NET Core MVC application for managing student records, daily attendance, reports, and student self-service access using SQLite and cookie-based authentication.

## 1. Project Title

# Student Attendance Tracker

Student Attendance Tracker is a two-role attendance management system for a single-institution, single-computer deployment. It helps administrators maintain student data, mark and review attendance, generate reports, and give students secure access to only their own attendance information.

## 2. Overview

Student attendance is often tracked with spreadsheets or paper registers, which makes it difficult to keep records consistent, calculate percentages, and give students private access to their own progress.

This application solves that problem with a small, self-contained web app:

- **Administrators** sign in with an Admin account and manage the full system: students, student login accounts, attendance rosters, history, reports, CSV exports, and application settings.
- **Students** register with an existing student record, sign in with a Student account, and view their personal dashboard, attendance history, attendance percentage, and profile.
- Data is stored in a local SQLite database. No external database server is required.
- Access is controlled with ASP.NET Core cookie authentication and two roles: `Admin` and `Student`.

The application is intended for local development, demonstration, and single-computer use. The seeded demo credentials are not suitable for a public deployment.

## 3. Features

### Admin

- **Admin authentication**
  - Dedicated Admin sign-in.
  - Generic invalid-credential messaging.
  - Failed-attempt lockout after repeated invalid sign-ins.
  - Optional password and username changes from Admin Profile.

- **Dashboard**
  - Total students, present today, absent today, and attendance rate.
  - Today's summary and quick-action links.

- **Student records (CRUD)**
  - Create, read, update, and delete student records.
  - Search by student code or name.
  - Filter by class, section, and active/inactive status.
  - Sort and page student lists.
  - Unique student-code enforcement.
  - Delete protection when a student has a linked login account.

- **Student account management**
  - View all students and whether each has a login account.
  - Create one login account per existing student.
  - Reset student passwords.
  - Enable or disable student accounts.
  - View account status and last login time.

- **Attendance marking**
  - Class- and section-based roster loading.
  - Statuses: Present, Absent, Late, and Excused.
  - Mark all present, add remarks, and save a full roster.
  - One attendance record per student per date.
  - Transactional saves with validation.

- **Attendance history**
  - Filter by date, class, section, and student search.
  - Paginated history list.
  - Per-student attendance detail with status counts.

- **Reports and analytics**
  - Date-range, class, section, and student filters.
  - Attendance summary, status distribution, class-wise and student-wise reports, low-attendance list, and daily/monthly trends.
  - Class detail report.
  - Print-ready report views.
  - Configurable low-attendance threshold.

- **CSV exports**
  - Export filtered student attendance reports as CSV.
  - Export filtered class attendance reports as CSV.

- **Application settings**
  - Institution name, address, and contact information.
  - Low-attendance threshold.
  - Compact table display option.
  - Admin profile username and password updates.

### Student

- **Individual student login**
  - Each student login is linked to exactly one existing student record.
  - Students can change their own password after signing in.

- **Student registration**
  - Public self-registration using an existing Student Code and matching registered email address or phone number.
  - One account per student.
  - Password and username validation.

- **Personal dashboard**
  - Personal attendance summary and percentage.
  - Only the signed-in student's data is shown.

- **Attendance history**
  - Personal attendance records with date filtering.
  - Status information for each recorded day.

- **Attendance percentage**
  - Calculated from recorded Present, Absent, and Late entries.
  - Excused entries are excluded from the percentage calculation.

- **Profile information**
  - Student code, name, class, section, enrollment date, and active status.

## 4. Technology Stack

| Layer | Technology |
|---|---|
| Language | C# |
| Web framework | ASP.NET Core MVC |
| Runtime | .NET 8 (`net8.0`) |
| Data access | Entity Framework Core 8.0.11 |
| Database | SQLite via `Microsoft.EntityFrameworkCore.Sqlite` 8.0.11 |
| Front-end framework | Bootstrap 5.1.0 (vendored locally) |
| Markup | HTML |
| Styling | CSS |
| Client scripting | JavaScript, jQuery 3.6.0, jQuery Validation, jQuery Validation Unobtrusive |
| Authentication | ASP.NET Core cookie authentication |
| Authorization | ASP.NET Core role-based authorization |

The project targets .NET 8. The local EF Core tool is pinned to version 8.0.11 in `.config/dotnet-tools.json`.

## 5. Screenshots

Screenshot files are not included in this repository. The placeholders below identify where images can be added later.

| Placeholder | Intended content |
|---|---|
| Screenshot 1 — Sign in | Admin/student sign-in page |
| Screenshot 2 — Admin dashboard | Dashboard metrics and quick actions |
| Screenshot 3 — Student management | Student list, search, and filters |
| Screenshot 4 — Student accounts | Account status and management actions |
| Screenshot 5 — Attendance marking | Class roster and status controls |
| Screenshot 6 — Attendance history | Filterable attendance records |
| Screenshot 7 — Reports and analytics | Summary, trends, and low-attendance report |
| Screenshot 8 — Application settings | Institution and threshold settings |
| Screenshot 9 — Student registration | Public registration form |
| Screenshot 10 — Student portal | Personal dashboard and attendance history |

## 6. Project Architecture

The application follows the ASP.NET Core MVC pattern with services for business logic and EF Core for persistence.

- **Controllers** — Handle HTTP requests, authorization, model validation, and view selection.
- **Models** — Define the database entities and domain values such as students, attendance, accounts, roles, and settings.
- **Data** — Contains `ApplicationDbContext`, startup database initialization, and all EF Core migrations.
- **Services** — Hold reusable business logic for students, attendance, reports, authentication, accounts, settings, and dashboards.
- **ViewModels** — Shape data for forms, lists, reports, and dashboards; they do not contain password material.
- **Views** — Razor `.cshtml` files for admin pages, student portal pages, authentication pages, and shared layouts.
- **Helpers** — Small reusable utilities, including CSV generation.
- **wwwroot** — Static assets: CSS, JavaScript, favicon, and locally vendored Bootstrap/jQuery libraries.

```text
StudentAttendanceTracker/
├── .config/
│   └── dotnet-tools.json
├── Controllers/
│   ├── AccountController.cs
│   ├── AttendanceController.cs
│   ├── HomeController.cs
│   ├── ReportsController.cs
│   ├── SettingsController.cs
│   ├── StudentPortalController.cs
│   └── StudentsController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── DbInitializer.cs
│   └── Migrations/
│       ├── 20261123190824_InitialCreate.cs
│       ├── 20261123190824_InitialCreate.Designer.cs
│       ├── 20261123191745_AddStringLengthCheckConstraints.cs
│       ├── 20261123191745_AddStringLengthCheckConstraints.Designer.cs
│       ├── 20261123201624_AddAdminAndApplicationSettings.cs
│       ├── 20261123201624_AddAdminAndApplicationSettings.Designer.cs
│       ├── 20261123204740_AddStudentAccountsAndRoles.cs
│       ├── 20261123204740_AddStudentAccountsAndRoles.Designer.cs
│       ├── 20261124022754_DisableForcedPasswordChanges.cs
│       ├── 20261124022754_DisableForcedPasswordChanges.Designer.cs
│       └── ApplicationDbContextModelSnapshot.cs
├── Helpers/
│   └── ReportCsvBuilder.cs
├── Models/
│   ├── Admin.cs
│   ├── ApplicationSetting.cs
│   ├── AppRoles.cs
│   ├── AttendanceMetrics.cs
│   ├── AttendanceRecord.cs
│   ├── AttendanceStatus.cs
│   ├── AttendanceStatusBadge.cs
│   ├── ErrorViewModel.cs
│   ├── Student.cs
│   └── StudentAccount.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   ├── AccountActionResult.cs
│   ├── AccountDirectory.cs
│   ├── AdminService.cs
│   ├── ApplicationSettingsService.cs
│   ├── AttendanceService.cs
│   ├── AuthenticationService.cs
│   ├── DashboardService.cs
│   ├── IAccountDirectory.cs
│   ├── IAdminService.cs
│   ├── IApplicationSettingsService.cs
│   ├── IAttendanceService.cs
│   ├── IAuthenticationService.cs
│   ├── IDashboardService.cs
│   ├── IReportService.cs
│   ├── IStudentAccountService.cs
│   ├── IStudentPortalService.cs
│   ├── IStudentService.cs
│   ├── PasswordRules.cs
│   ├── ReportService.cs
│   ├── StudentAccountService.cs
│   ├── StudentPortalService.cs
│   └── StudentService.cs
├── ViewModels/
│   ├── AdminProfileViewModel.cs
│   ├── AttendanceEntryViewModel.cs
│   ├── AttendanceHistoryItemViewModel.cs
│   ├── AttendanceHistoryViewModel.cs
│   ├── AttendanceRosterItemViewModel.cs
│   ├── AttendanceRosterViewModel.cs
│   ├── AttendanceSaveResult.cs
│   ├── AttendanceSaveViewModel.cs
│   ├── ChangePasswordViewModel.cs
│   ├── ClassReportDetailViewModel.cs
│   ├── ClassReportRowViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── LoginViewModel.cs
│   ├── PagedResult.cs
│   ├── ReportFilterViewModel.cs
│   ├── ReportSummaryViewModel.cs
│   ├── ReportsViewModel.cs
│   ├── SettingsViewModel.cs
│   ├── StatusDistributionViewModel.cs
│   ├── StudentAccountFormViewModel.cs
│   ├── StudentAccountListItemViewModel.cs
│   ├── StudentAttendanceDetailViewModel.cs
│   ├── StudentDeleteViewModel.cs
│   ├── StudentFormViewModel.cs
│   ├── StudentListViewModel.cs
│   ├── StudentListItemViewModel.cs
│   ├── StudentPasswordResetViewModel.cs
│   ├── StudentPortalViewModel.cs
│   ├── StudentRegistrationViewModel.cs
│   ├── StudentReportRowViewModel.cs
│   └── TrendPointViewModel.cs
├── Views/
│   ├── Account/
│   │   ├── AccessDenied.cshtml
│   │   ├── ChangePassword.cshtml
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   ├── Attendance/
│   │   ├── History.cshtml
│   │   ├── Index.cshtml
│   │   └── Student.cshtml
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Reports/
│   │   ├── _Filters.cshtml
│   │   ├── ClassDetail.cshtml
│   │   └── Index.cshtml
│   ├── Settings/
│   │   ├── Index.cshtml
│   │   └── Profile.cshtml
│   ├── Shared/
│   │   ├── _AuthLayout.cshtml
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   ├── _StudentLayout.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── StudentPortal/
│   │   ├── _Summary.cshtml
│   │   ├── Attendance.cshtml
│   │   ├── Index.cshtml
│   │   └── Profile.cshtml
│   ├── Students/
│   │   ├── _StudentForm.cshtml
│   │   ├── Accounts.cshtml
│   │   ├── Create.cshtml
│   │   ├── CreateAccount.cshtml
│   │   ├── Delete.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Index.cshtml
│   │   └── ResetPassword.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   ├── js/
│   │   └── site.js
│   ├── lib/
│   │   ├── bootstrap/
│   │   ├── jquery/
│   │   ├── jquery-validation/
│   │   └── jquery-validation-unobtrusive/
│   └── favicon.ico
├── .gitignore
├── appsettings.Development.json
├── appsettings.json
├── Program.cs
└── StudentAttendanceTracker.csproj
```

## 7. Prerequisites

- Windows, macOS, or Linux
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — version 8.0 or later
- [Git](https://git-scm.com/downloads)
- VS Code or another compatible editor, such as Visual Studio or JetBrains Rider

You can confirm the SDK version with:

```bash
dotnet --version
```

## 8. Installation Guide

From a terminal, clone the repository and enter the project directory:

```bash
git clone YOUR_REPOSITORY_URL
cd StudentAttendanceTracker
```

Restore NuGet dependencies:

```bash
dotnet restore
```

Restore the local EF Core tool:

```bash
dotnet tool restore
```

Apply database migrations:

```bash
dotnet dotnet-ef database update
```

This migration step is optional because the application also applies pending migrations at startup, but it is useful for confirming that the database was created correctly before launch.

Run the application:

```bash
dotnet run
```

Open the local URL printed by ASP.NET Core. With the default HTTP launch profile, this is normally:

```text
http://localhost:5160
```

The HTTPS profile also exposes:

```text
https://localhost:7277
```

If `dotnet run` uses a different port because 5160 is occupied, use the address shown in the terminal output.

To build without starting the app:

```bash
dotnet build
```

## 9. Database Setup

The application uses SQLite. The connection string is defined in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=attendance.db"
  }
}
```

The database file is created in the project root when migrations are applied. It is intentionally excluded from Git.

Database creation works as follows:

1. EF Core migrations create the schema: students, attendance records, admins, student accounts, and application settings.
2. Migration seed data creates the default application settings, the demo admin account, a demo student record with code `DEMO001`, and the linked demo student account.
3. `DbInitializer.Initialize` runs at application startup, applies any pending migrations, and performs idempotent first-run seeding if the account tables are empty.
4. Existing local data is preserved; startup does not delete or recreate the database.
5. No attendance records are seeded.

For a completely clean local start, close the application, remove the local `attendance.db`, `attendance.db-shm`, and `attendance.db-wal` files, then run:

```bash
dotnet dotnet-ef database update
dotnet run
```

Deleting those files removes all local application data. Only do this for a disposable development database.

## 10. Demo Credentials

The following development/demo credentials are seeded automatically:

### Admin

```text
Username: admin
Password: admin
```

### Student

```text
Username: student
Password: student
```

These credentials are for local development and demonstration only. Change them before any real deployment.

Passwords are stored as hashes, never as plaintext. Student accounts are linked to existing student records; the demo student account is linked to student code `DEMO001`.

## 11. Student Registration

Students can create their own login account from the sign-in page.

Registration requires:

- A Student Code that matches an existing student record.
- The registered email address or phone number stored for that student.
- A username.
- A password.
- A matching password confirmation.

Before a student can register, an administrator must create the student record and maintain valid contact information on it. If a student has no registered email or phone number, the registration form explains that the administrator must update the contact information first.

Server-side registration checks include:

- The student record must exist and be active.
- The supplied email or phone number must match the stored contact information.
- The student must not already have a login account.
- The username must meet the format rules and be unique across both Admin and Student accounts.
- The password must meet the configured strength rules and match the confirmation.
- The new account is active, linked to the matching student, hashed, and assigned the `Student` role.

After successful registration, the student is redirected to the sign-in page. There is no public Admin registration.

## 12. Application URLs

With the default `http` launch profile:

```text
http://localhost:5160
```

With the `https` launch profile:

```text
https://localhost:7277
```

The actual address is printed by ASP.NET Core in the terminal, for example:

```text
Now listening on: http://localhost:5160
```

Always use the address shown in your own terminal. If another service occupies the default port, ASP.NET Core may use a different port or fail to bind.

Useful local routes include:

| Route | Purpose |
|---|---|
| `/Account/Login` | Sign in |
| `/Account/Register` | Student self-registration |
| `/` | Admin dashboard |
| `/Students` | Student management |
| `/Students/Accounts` | Student login account management |
| `/Attendance` | Mark attendance |
| `/Attendance/History` | Attendance history |
| `/Reports` | Reports and analytics |
| `/Settings` | Application settings |
| `/StudentPortal` | Student dashboard |

## 13. Troubleshooting

### .NET SDK not installed

Check the installed SDK:

```bash
dotnet --info
```

Install the .NET 8 SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0), then open a new terminal and retry.

### Database migration errors

- Run commands from the project root, the folder containing `StudentAttendanceTracker.csproj` and `.config/dotnet-tools.json`.
- Restore the local tool with `dotnet tool restore`.
- Apply migrations with `dotnet dotnet-ef database update`.
- Check that `appsettings.json` contains the `DefaultConnection` connection string.
- If a disposable local database is inconsistent, delete its `attendance.db*` files and rerun the migrations. Do not do this with data you need to keep.

### Port already in use

Stop the process using the port, or run on another port:

```bash
$env:ASPNETCORE_URLS="http://localhost:5165"
dotnet run --no-launch-profile
```

On macOS or Linux:

```bash
ASPNETCORE_URLS=http://localhost:5165 dotnet run --no-launch-profile
```

Then open the URL printed in the terminal.

### Application connection refused

- Confirm the application is still running in the terminal.
- Use the exact URL printed by ASP.NET Core.
- Make sure there is no firewall or proxy blocking the local port.
- Check the terminal for startup errors.

### Local EF tool missing

If `dotnet dotnet-ef` is not recognized, run:

```bash
dotnet tool restore
dotnet tool list --local
```

The tool manifest should list `dotnet-ef` version 8.0.11.

### HTTPS development certificate issues

Trust the local development certificate:

```bash
dotnet dev-certs https --trust
```

Alternatively, run the HTTP profile:

```bash
dotnet run --launch-profile http
```

or use `dotnet run --no-launch-profile` with a plain HTTP `ASPNETCORE_URLS` value.

## 14. Security Notes

- **Password hashing** — Admin and Student passwords are hashed with ASP.NET Core Identity's `PasswordHasher<T>`. Plaintext passwords are not stored or displayed.
- **Cookie authentication** — Authentication uses an HttpOnly, SameSite=Lax cookie with sliding expiration. Cookie Secure policy follows the request scheme, so HTTPS should be used outside local development.
- **Role-based authorization** — Global authorization is enforced, with Admin and Student roles controlling access to controllers and actions.
- **Student data isolation** — The student portal derives the student identity from the authenticated account on every request. Students cannot select another student through a URL, query string, or form value.
- **Anti-forgery protection** — Anti-forgery validation is global, and state-changing POST actions use validation tokens.
- **Login throttling** — Repeated failed sign-in attempts temporarily lock accounts.
- **Generic login errors** — The application does not reveal whether an unknown username or an incorrect password was supplied.
- **POST-only logout** — Signing out requires a POST request with an anti-forgery token.

The seeded `admin`/`admin` and `student`/`student` accounts are development/demo credentials. Before real deployment, replace them with strong unique credentials, enable HTTPS, protect the SQLite database file with appropriate filesystem permissions, and review hosting/network security.

## 15. Future Improvements

The following ideas are **planned only** and are not implemented in this repository:

- Automated unit and integration tests.
- Email- or SMS-based password reset workflows.
- Audit logging for attendance changes and account actions.
- Deployment scripts or container support.
- Optional scheduled database backups.
- Expanded reporting filters and export formats.

## 16. License

No open-source license has been declared for this project. Do not assume the application is licensed for reuse or redistribution.

Vendored third-party libraries under `wwwroot/lib` retain their own license files.
