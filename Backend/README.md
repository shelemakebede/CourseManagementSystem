# Course Management System — Backend API

ASP.NET Core 10 Web API + EF Core 10 + SQL Server. This source package implements the approved **Course Management System** baseline: four roles and 22 principal data entities from the submitted SRS and Deliverable 2 dictionary.

## Included
- All 22 entity classes and SQL Server EF Core mapping in `Data/ApplicationDbContext.cs`.
- Four-role identity model; JWT authentication; PBKDF2 password hashing; password change.
- Department/program/academic-year/semester/course and grading-scale starter administration endpoints.
- Student profile, enrollment, section roster, marks, weighted final-grade calculation, grade workflow, GPA and CGPA endpoints.
- Department Head and Instructor scoping checks on the relevant academic endpoints.
- Audit logging, centralized exception handling, Swagger in Development, CORS for Vite.
- SQL seed script for the four roles and confirmed A+ to F grading scale.

## Important implementation boundary
The data model and core workflows are included, but this is a **backend source baseline, not a verified production release**. The generated package cannot be compiled in this environment because the .NET SDK is not available here. Run the build and tests locally before relying on it. Some dictionary-wide administration CRUD endpoints, complete validation for every cross-table rule (notably curriculum coverage, semester credit load, curriculum eligibility, cycle detection, grade-range gap/overlap detection, and repeat-course policy), full rejection/grade-correction workflow, and automated test projects remain to be completed. No unspecified repeat-course/withdrawal replacement policy is invented.

## Requirements
- .NET SDK 10.0.x
- SQL Server 2025 (or compatible SQL Server)
- `dotnet-ef` 10.0.15 (optional for migrations)

## 1. Configure secrets (never commit them)
From this directory:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=CourseManagementDB;User Id=sa;Password=YOUR_REAL_LOCAL_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=True"
dotnet user-secrets set "Jwt:Key" "GENERATE_A_RANDOM_SECRET_AT_LEAST_32_BYTES_AND_PASTE_IT_HERE_LOCALLY"
```

Replace values locally; do not send passwords or keys in chat or commit them.

## 2. Restore and build

```bash
dotnet restore
dotnet build
```

Resolve any local compiler/package errors before applying migrations.

## 3. Create database schema

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef migrations add InitialCourseManagementSchema
dotnet ef database update
```

Review the generated migration before applying it to any database containing important data. Back up first.

## 4. Seed roles and grade scale
Run `Database/01_CreateAndSeed.sql` against `CourseManagementDB` after the migration.

## 5. Run

```bash
dotnet run --urls http://localhost:5055
```

Open `http://localhost:5055/swagger` in Development. Health endpoint: `/health`.

## API map
- `POST /api/auth/login` — username/email and password
- `GET /api/auth/me` — authenticated account
- `POST /api/auth/change-password`
- `GET/POST /api/admin/reference/{departments|programs|academic-years|semesters|courses|grade-scales}` — Administrator
- `POST /api/admin/reference/grade-scales/{id}/details` — Administrator
- `GET /api/academic/student/me/profile` — Student
- `GET /api/academic/student/me/enrollments` — Student
- `GET /api/academic/student/me/gpa/{semesterId}` — Student
- `GET /api/academic/student/me/cgpa` — Student
- `POST /api/academic/sections/{sectionId}/enroll` — Student
- `GET /api/academic/sections/{sectionId}/roster` — assigned Instructor / Department Head / Administrator
- `POST /api/marks?assessmentId={id}&enrollmentId={id}&markObtained={value}` — assigned Instructor
- `POST /api/academic/enrollments/{id}/calculate-grade` — Instructor / Department Head / Administrator
- `POST /api/academic/final-grades/{id}/submit` — assigned Instructor
- `POST /api/academic/final-grades/{id}/approve` and `/publish` — Administrator / Department Head

## Security / production checklist
- Implement a controlled first-admin bootstrap (no public admin registration).
- Use HTTPS, strong secrets, rate limiting, lockout policy, refresh-token strategy if needed, and secure deployment configuration.
- Add DTO-only request/response contracts (do not bind EF entities directly in production), pagination, validation, and structured logging.
- Add unit/integration tests and complete every SRS acceptance criterion before submission/deployment.
- Implement semester credit limit using the institution-approved limit; do not guess it.
- Keep historical records; use deactivation, not cascading deletes.
