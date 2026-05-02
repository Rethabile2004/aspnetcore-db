# EduTrack — Student Enrollment & Management System

EduTrack is a role-based ASP.NET Core MVC web application for managing student enrollments. It allows institutions to maintain student records including personal details, enrollment dates, contact information, and profile photos — all secured behind a two-tier authentication system built on ASP.NET Core Identity.

---

## Features

- **Student Management** — Create, view, edit, and delete student records with full validation
- **Photo Upload** — Upload and manage student profile photos stored in the server's file system
- **Role-Based Access Control** — Separate Admin and User roles with distinct permissions enforced at the controller action level
- **ASP.NET Core Identity** — Built-in registration, login, and logout functionality scaffolded via Identity UI
- **Pagination & Sorting** — Student list supports pagination and column-level sorting
- **Search** — Filter students by student number
- **Repository Pattern** — Clean separation of data access logic through interfaces and repositories
- **SQLite Database** — Lightweight, file-based database via Entity Framework Core Code First

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 6) |
| ORM | Entity Framework Core 7 |
| Database | SQLite |
| Authentication | ASP.NET Core Identity |
| UI | Razor Views + Bootstrap 5 |
| Architecture | Repository Pattern + MVC |

---

## Roles & Permissions

| Action | Admin | User |
|---|---|---|
| View all students | ✅ | ❌ |
| Delete a student | ✅ | ❌ |
| View student detail | ✅ | ✅ |
| Enroll (create) | ❌ | ✅ |
| Edit enrollment | ❌ | ✅ |

---

## Project Structure

```
ASPNETCore_DB/
├── Controllers/
│   ├── HomeController.cs
│   └── StudentController.cs
├── Data/
│   ├── SQLiteDBContext.cs
│   └── LoginDBContext.cs
├── Database/
│   └── Students.db
├── Interfaces/
│   ├── IStudent.cs
│   └── IDBInitializer.cs
├── Models/
│   └── Student.cs
├── Repositories/
│   ├── StudentRepo.cs
│   └── DBInitializerRepo.cs
├── Views/
│   ├── Home/
│   ├── Student/
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _LoginPartial.cshtml
├── Areas/
│   └── Identity/
│       └── Pages/Account/
│           ├── Login.cshtml
│           ├── Logout.cshtml
│           └── Register.cshtml
├── wwwroot/
│   └── images/         ← student photos stored here
├── WebConstants.cs
├── PaginatedList.cs
└── Program.cs
```

---

## Getting Started

### Prerequisites
- Visual Studio 2022
- .NET 6 SDK
- SQLite (handled automatically via EF Core)

### Setup

1. Clone the repository
   ```bash
   git clone https://github.com/Rethabile2004/aspnetcore-db.git
   ```

2. Open the solution in Visual Studio 2022

3. Restore NuGet packages — Visual Studio will do this automatically on build

4. Run the EF Core migration to create Identity tables
   ```
   update-database -context LoginDBContext
   ```

5. Run the solution and navigate to the **Database** link in the nav to seed the student table

6. Comment out `_seedDatabase.Initialize(_context)` in `HomeController.SeedDatabase()` after the first run

---

## Default Admin Account

| Field | Value |
|---|---|
| Email | admin@gmail.com |
| Password | Test!123 |

The admin account is seeded automatically on first run via `Program.cs`.

---

## Assigning a User Role

After a user registers, assign them the **User** role by inserting their `Id` and the User role `Id` into the `AspNetUserRoles` table in the SQLite database. A front-end admin panel for role management is planned for a future iteration.

---

## Author

Rethabile Eric Siase — Advanced Diploma in Information Technology, Central University of Technology, Free State

---

## License

This project is for academic purposes under the SOD316C Software Development III module.
