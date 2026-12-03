# School Portal – ADO.NET Full-Stack App

ASP.NET Core 8 Web API + ADO.NET + SQL Server + AngularJS 1.8, with JWT login and role-based access.

| Role | Can do |
|---|---|
| Student | View courses (read only) |
| Teacher | Add, view, edit and delete courses |

## Projects

| Folder | What it is |
|---|---|
| `Database/` | SQL script: tables, stored procedures, practice JOIN/subquery queries |
| `SchoolPortal.Api/` | Web API (Controllers → Services → ADO.NET Repositories) and the AngularJS app in `wwwroot/` |
| `SchoolPortal.Api.Tests/` | xUnit + Moq backend unit tests |
| `SchoolPortal.Client.Tests/` | Jasmine + Karma frontend unit tests |

## Run it

1. Run `Database/01_schema.sql` in SSMS.
2. Check the connection string in `SchoolPortal.Api/appsettings.json`.
3. Open the solution in Visual Studio, choose the **IIS Express** profile, press **F5**.
4. Register a Teacher and a Student, log in, and try the Courses page.

## Test it

```bash
# Backend (or Test > Run All Tests in Visual Studio)
dotnet test

# Frontend
cd SchoolPortal.Client.Tests
npm install
npm test
```

Full step-by-step instructions are in [GUIDE.md](GUIDE.md).
