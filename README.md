\# University Management System



A role-based university management web app built with \*\*ASP.NET Core (.NET 10)\*\* and \*\*Clean Architecture\*\*. Admins manage departments, staff, students and courses; lecturers complete and grade enrollments for their own department; students see their results and GPA.



> \*\*Live demo:\*\* \_add link here\_ (free hosting, may be offline) · \*\*Video walkthrough:\*\* \_add link here\_



!\[Dashboard](docs/screenshots/dashboard.png)



\## What it does



| Role | Can do |

|---|---|

| \*\*Admin\*\* | Manage departments, lecturers, students and courses. Enroll students. Create logins and reset passwords. Complete and grade enrollments from any class roster. |

| \*\*Lecturer\*\* | See students and courses in \*\*their own department only\*\*. Open class rosters, mark enrollments complete and enter grades. |

| \*\*Student\*\* | See courses in their department. View their own transcript (GPA, credit units, graded courses, current enrollments) and print it. |



\### Business rules enforced by the domain

\- A course cannot exceed its capacity, and capacity cannot be lowered below the number of active enrollments.

\- A student cannot be enrolled twice in the same course.

\- A grade can only be recorded once an enrollment is \*\*completed\*\*.

\- GPA is weighted by credit units on a 5-point scale.

\- Matric numbers are generated automatically and never reused.



\### Security

\- \*\*JWT\*\* authentication with role claims, plus department, student and lecturer identity carried in the token. The server reads who you are from the token, never from the request.

\- \*\*Department isolation enforced on the server\*\*, not just hidden in the UI.

\- \*\*Login lockout\*\* after repeated failed attempts.

\- \*\*Temporary passwords\*\* are generated with a secure random source, shown once, and must be changed on first sign-in. The server refuses every other request until that happens.

\- Secrets live outside the code (User Secrets / environment variables). The app refuses to start without a signing key.

\- Demo accounts and sample data exist \*\*only in development\*\* (or when explicitly switched on).

\- Failed logins, account creation and password resets are written to an audit log.



\## Architecture



```mermaid

flowchart LR

&#x20;   UI\[MVC pages + Bootstrap 5] --> API\[Web API controllers]

&#x20;   API --> APP\[Application: services, DTOs, interfaces]

&#x20;   APP --> DOM\[Domain: entities, rules, value objects]

&#x20;   INF\[Infrastructure: EF Core, Identity, JWT, repositories] --> APP

&#x20;   INF --> DB\[(SQL Server)]

```



```

UniversityManagementSystem.sln

├── UniversityManagementSystem.Domain          Entities, enums, value objects, business rules (no dependencies)

├── UniversityManagementSystem.Application     DTOs, service interfaces, use-case services

├── UniversityManagementSystem.Infrastructure  EF Core, repositories + Unit of Work, Identity, JWT, seeding

├── UniversityManagementSystem.Web             API controllers, MVC pages, Serilog, startup

└── UniversityManagementSystem.Tests           xUnit + Moq

```



\### Decisions worth knowing about

\- \*\*Rules live in the domain\*\*, not in controllers, so they can be tested without a database.

\- \*\*Services depend on interfaces\*\*; Infrastructure implements them. Unit tests use mocks instead of a database.

\- \*\*Tests were written alongside each rule\*\*, not at the end.

\- \*\*No delete for departments\*\*, on purpose: other records point at them.

\- \*\*Unexpected errors\*\* return a short message and a reference number that matches the full entry in the log.



\## Tech stack

ASP.NET Core 10 · Entity Framework Core · SQL Server · ASP.NET Core Identity · JWT · Bootstrap 5 · Serilog · xUnit · Moq



\## Run it locally



\*\*Needs:\*\* .NET 10 SDK, SQL Server (LocalDB is fine), Visual Studio or the `dotnet` CLI.



```powershell

git clone <repo-url>

cd UniversityManagementSystem



\# 1. Set a signing key (any random string of 32+ characters)

cd UniversityManagementSystem.Web

dotnet user-secrets set "Jwt:Key" "<your-random-32+-character-key>"

cd ..



\# 2. Create the database

dotnet ef database update --project UniversityManagementSystem.Infrastructure --startup-project UniversityManagementSystem.Web



\# 3. Run

dotnet run --project UniversityManagementSystem.Web

```



In development the app seeds demo data and these accounts:



| Role | Email | Password |

|---|---|---|

| Admin | admin@ums.com | Admin@12345 |

| Lecturer | lecturer@ums.com | Lecturer@12345 |

| Student | student@ums.com | Student@12345 |



These exist \*\*only in development\*\*. Run the tests with `dotnet test`.



\## Configuration



| Setting | Purpose |

|---|---|

| `Jwt:Key` | \*\*Required.\*\* Signing key, 32+ characters. The app will not start without it. |

| `ConnectionStrings:DefaultConnection` | SQL Server connection string. |

| `Seed:AdminEmail`, `Seed:AdminPassword` | The first Admin, for a real deployment with no demo data. Remove the password setting after first start. |

| `Seed:DemoData` | Set to `true` to load demo data outside development (for example a demo site). |



In production, use environment variables with double underscores, such as `Jwt\_\_Key`. Logs are written to a `logs` folder.



\## Known limitations

\- \*\*No email sending yet.\*\* Temporary passwords are shown to the Admin once, to hand over privately. There is no "forgot password" link.

\- A token issued before a password change or reset stays valid until it expires (60 minutes).

\- Assignments exist in the data model but have no screens yet.

\- Planned: background processing for bulk enrollment and notifications.

