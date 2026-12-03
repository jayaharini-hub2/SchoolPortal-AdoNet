# Step-by-Step Guide: ADO.NET + AngularJS (TypeScript) Full-Stack App

Follow the phases in order. Each phase ends with a **Git checkpoint**, so your GitHub history shows the work step by step.

> **Assumptions (change them if your manager says otherwise)**
> - The "records" Teachers manage are **Courses** (Code, Title, Description, Credits). Each course is linked to the Teacher who created it (this gives you a real JOIN and an ER relationship).
> - **.NET 8** (LTS). If your Visual Studio only offers .NET 9 or 10, pick that and change `net8.0` to `net9.0` / `net10.0` in both `.csproj` files.
> - As the spec says, anyone can register as Student or Teacher. There is no approval step.
> - The frontend is **AngularJS 1.8 written in TypeScript**. You write `.ts` files in `SchoolPortal.Client/src`, and the TypeScript compiler turns them into `.js` files in `SchoolPortal.Api/wwwroot/app`. The Web API serves those files, so **one F5 in IIS Express runs the whole app** and there are no CORS problems.

---

## What you will end up with

```
SchoolPortal/                          <- Git repository root
├── .gitignore
├── README.md
├── GUIDE.md
├── SchoolPortal.sln
├── Database/
│   ├── 01_schema.sql                  <- tables + stored procedures
│   └── 02_practice_queries.sql        <- JOIN / subquery examples
├── SchoolPortal.Api/                  <- ASP.NET Core Web API
│   ├── Controllers/  (AuthController, CoursesController)
│   ├── Data/         (ICourseRepository, CourseRepository, IUserRepository, UserRepository)  <- ADO.NET DAL
│   ├── DTOs/         (AuthDtos, CourseRequest)
│   ├── Exceptions/   (AppExceptions)
│   ├── Middleware/   (ExceptionHandlingMiddleware)
│   ├── Models/       (User, Course, Roles)
│   ├── Services/     (AuthService, CourseService, TokenService, PasswordHasher, JwtSettings)
│   ├── Properties/launchSettings.json
│   ├── wwwroot/                       <- what the browser loads
│   │   ├── index.html
│   │   ├── css/site.css
│   │   └── app/
│   │       ├── views/ (login.html, register.html, courses.html)
│   │       └── *.js                   <- GENERATED from SchoolPortal.Client/src (not in Git)
│   ├── appsettings.json
│   ├── Program.cs
│   └── SchoolPortal.Api.csproj
├── SchoolPortal.Api.Tests/            <- xUnit + Moq
│   ├── Helpers/SqlExceptionFactory.cs
│   ├── Services/ (CourseServiceTests, AuthServiceTests)
│   ├── Controllers/CoursesControllerTests.cs
│   └── Middleware/ExceptionHandlingMiddlewareTests.cs
└── SchoolPortal.Client/               <- AngularJS frontend in TypeScript + Jasmine/Karma tests
    ├── package.json                   <- npm scripts: build, watch, test
    ├── tsconfig.json                  <- compiles src/ -> SchoolPortal.Api/wwwroot/app/
    ├── tsconfig.spec.json             <- compiles src/ + specs/ -> .test-build/ for Karma
    ├── karma.conf.js
    ├── src/
    │   ├── app.module.ts, models.ts
    │   ├── services/ (auth.service, auth.interceptor, course.service, api-error.service)
    │   └── controllers/ (nav, login, register, course)
    └── specs/ (test-helpers, auth.service, course.service, course.controller, login.controller)
```

**How a request flows (MVC / Web API layers):**

```
AngularJS/TS (view + controller) --$http + JWT--> CoursesController --> CourseService --> CourseRepository --ADO.NET--> SQL Server
                                                 (HTTP only)        (validation,       (SqlConnection, SqlCommand,
                                                                     business rules)     SqlDataReader, SqlDataAdapter)
```

---

## Phase 0: Install the tools (one time)

| Tool | Notes |
|---|---|
| **Visual Studio Community 2022** (or newer) | In the installer, tick the **ASP.NET and web development** workload. This includes IIS Express, the .NET 8 SDK and SQL Server **LocalDB**. |
| **SQL Server Management Studio (SSMS)** | To run the SQL scripts and look at data. |
| **Node.js LTS** | Needed to compile the TypeScript frontend and to run the Jasmine/Karma tests. Check with `node -v` and `npm -v`. You don't install TypeScript globally: `npm install` in Phase 5 installs the right version into the project. |
| **Git** | Check with `git --version`. Set your name once: `git config --global user.name "Your Name"` and `git config --global user.email "you@example.com"` |
| **Google Chrome** | Karma runs the frontend tests in headless Chrome. |

---

## Phase 1: Create the solution and the Git repository

### 1.1 Create an empty repository on GitHub
1. GitHub → **New repository** → name it `SchoolPortal-AdoNet`.
2. Do **not** tick "Add a README" or ".gitignore" (we bring our own). Click **Create repository**.
3. Keep the page open. You need the URL, for example `https://github.com/<you>/SchoolPortal-AdoNet.git`.

> If a teammate already created the repo: `git clone <url>`, open the `.sln` in Visual Studio and skip to Phase 2.

### 1.2 Create a blank solution in Visual Studio
1. **File → New → Project** → search **Blank Solution** → Next.
2. Solution name: `SchoolPortal`. Location: e.g. `C:\Projects`. → **Create**.
3. This creates `C:\Projects\SchoolPortal\SchoolPortal.sln`.

### 1.3 Add the first files and connect Git
1. Copy **`.gitignore`**, **`README.md`** and **`GUIDE.md`** from the zip into `C:\Projects\SchoolPortal\`.
2. Open a terminal there (**View → Terminal** in Visual Studio, or right-click the folder → *Open in Terminal*) and run:

```bash
git init
git branch -M main
git add .
git commit -m "Initial commit: blank solution, gitignore, readme"
git remote add origin https://github.com/<you>/SchoolPortal-AdoNet.git
git push -u origin main
```

Refresh GitHub. You should see the files.

### 1.4 The Git routine you'll repeat in every phase

Work on a branch per phase, then merge it into `main`:

```bash
git checkout main
git pull                                  # get teammates' latest work (check-out)
git checkout -b feature/<phase-name>      # new branch for this phase

# ... do the work ...

git status                                # see what changed
git add .
git commit -m "<message>"                 # check-in
git push -u origin feature/<phase-name>
```

Then on GitHub: **Compare & pull request → Create pull request → Merge**. Back in the terminal:

```bash
git checkout main
git pull
```

Each phase below tells you the branch name and commit message.

---

## Phase 2: Database (SSMS)

**Branch:** `feature/database`

1. Open SSMS. Server name: `(localdb)\MSSQLLocalDB`, Authentication: *Windows Authentication* → **Connect**.
   (If you installed SQL Server Express instead, the server is `.\SQLEXPRESS`.)
2. In your repo folder, create a folder `Database` and copy **`01_schema.sql`** and **`02_practice_queries.sql`** from the zip into it.
3. In SSMS: **File → Open → File** → `01_schema.sql` → press **F5**. You should see `SchoolPortalDb is ready.`
4. Refresh **Databases** in Object Explorer. Open `SchoolPortalDb → Tables` (see `dbo.Users`, `dbo.Courses`) and `Programmability → Stored Procedures` (see five `sp_Courses_*` procedures).
5. **ER diagram (for your submission):** right-click **Database Diagrams → New Database Diagram** → add both tables → you'll see the `FK_Courses_Users` line (one User → many Courses). Take a screenshot.

**What this covers:** tables, primary/foreign keys, CHECK and UNIQUE constraints. It's normalized: teacher details live only in `Users`, and `Courses` stores just the `CreatedByUserId`. `02_practice_queries.sql` has JOIN and subquery examples to run later, once you have data.

**Git checkpoint:**
```bash
git add .
git commit -m "Add database schema, stored procedures and practice queries"
```
Push, create PR, merge (routine 1.4).

---

## Phase 3: Create the Web API project and the backend code

**Branch:** `feature/api-backend`

### 3.1 Add the project
1. In Solution Explorer, right-click **Solution 'SchoolPortal'** → **Add → New Project**.
2. Choose **ASP.NET Core Web API** (C#) → Next.
3. Project name: `SchoolPortal.Api`. Location: leave the default (the solution folder) → Next.
4. Framework: **.NET 8.0 (Long Term Support)**. Authentication type: **None** (we add JWT ourselves). Tick **Configure for HTTPS**, **Use controllers**, **Enable OpenAPI support** → **Create**.
5. **Delete** these template files: `Controllers/WeatherForecastController.cs`, `WeatherForecast.cs`, and `SchoolPortal.Api.http` if present.

### 3.2 Install NuGet packages
**Tools → NuGet Package Manager → Package Manager Console**. Make sure **Default project** = `SchoolPortal.Api`, then run:

```powershell
Install-Package Microsoft.Data.SqlClient -Version 5.2.2
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.11
Install-Package BCrypt.Net-Next -Version 4.0.3
```

(Swashbuckle is already there from the template.)
*Shortcut:* you can instead replace the content of `SchoolPortal.Api.csproj` with the one from the zip and save. Visual Studio restores the packages automatically.

### 3.3 Paste the backend files
Copy these from the zip's `SchoolPortal.Api` folder into your `SchoolPortal.Api` project folder (create the folders if missing; overwrite when asked):

| Copy from zip | To your project | What it does |
|---|---|---|
| `Models/User.cs`, `Models/Course.cs`, `Models/Roles.cs` | `SchoolPortal.Api/Models/` | Data classes (the **M** in MVC) |
| `DTOs/AuthDtos.cs`, `DTOs/CourseRequest.cs` | `SchoolPortal.Api/DTOs/` | Request/response shapes with validation attributes |
| `Exceptions/AppExceptions.cs` | `SchoolPortal.Api/Exceptions/` | 400/401/404/409/500 exception types |
| `Data/ICourseRepository.cs`, `Data/CourseRepository.cs`, `Data/IUserRepository.cs`, `Data/UserRepository.cs` | `SchoolPortal.Api/Data/` | **ADO.NET Data Access Layer** |
| `Services/*.cs` (5 files) | `SchoolPortal.Api/Services/` | Business logic, JWT creation, BCrypt hashing |
| `Middleware/ExceptionHandlingMiddleware.cs` | `SchoolPortal.Api/Middleware/` | Turns exceptions into JSON errors |
| `Controllers/AuthController.cs`, `Controllers/CoursesController.cs` | `SchoolPortal.Api/Controllers/` | API endpoints (the **C** in MVC) |
| `Program.cs` | replace `SchoolPortal.Api/Program.cs` | DI, JWT, Swagger, static files |
| `appsettings.json` | replace `SchoolPortal.Api/appsettings.json` | Connection string + JWT settings |
| `Properties/launchSettings.json` | replace `SchoolPortal.Api/Properties/launchSettings.json` | IIS Express profile, fixed ports |

Files copied in Explorer appear in Solution Explorer automatically (SDK-style projects include every `.cs` file in the folder).

### 3.4 Understand what you pasted (you'll be asked about this)

- **`CourseRepository`** uses **stored procedures**:
  - `GetAllAsync` → `SqlDataAdapter` + `DataSet` (disconnected: the adapter opens, fills and closes the connection)
  - `GetByIdAsync` → `SqlDataReader` (connected, forward-only, read-only)
  - `CreateAsync` / `UpdateAsync` / `DeleteAsync` → `SqlCommand.ExecuteScalarAsync`
- **`UserRepository`** uses **inline parameterized SQL** (`@Email`, `@Name` …). Values are never glued into the SQL string, which prevents SQL injection.
- The **connection string** is read from `appsettings.json` through `IConfiguration` (injected in the constructor).
- **`CourseService`** validates input and converts `SqlException` into `DataAccessException`, so the user never sees raw database errors.
- **`AuthService`** hashes passwords with **BCrypt** before saving, and on login verifies the hash and issues a **JWT** that contains the user's **role**.
- **`CoursesController`**: class-level `[Authorize]` (must be logged in). GET actions allow `Student,Teacher`. POST/PUT/DELETE are `[Authorize(Roles = "Teacher")]`.
- **OOP:** interfaces + dependency injection (abstraction, loose coupling), each class has one job (single responsibility), and the exception hierarchy uses inheritance.

### 3.5 Build
**Build → Rebuild Solution**. Output should say `Rebuild All: 1 succeeded`. If you get errors, see *Troubleshooting* at the end.

**Git checkpoint:**
```bash
git add .
git commit -m "Add Web API with ADO.NET DAL, services, JWT auth and role-based controllers"
```
Push, PR, merge.

---

## Phase 4: Configure and run the API in IIS Express, then test with Swagger

**Branch:** `feature/api-config`

### 4.1 Check `appsettings.json`
- **Connection string**:
  - LocalDB (default, already set): `Server=(localdb)\\MSSQLLocalDB;Database=SchoolPortalDb;Trusted_Connection=True;TrustServerCertificate=True;`
  - SQL Express: `Server=.\\SQLEXPRESS;Database=SchoolPortalDb;Trusted_Connection=True;TrustServerCertificate=True;`
  - Note the **double backslash** `\\` inside JSON.
- **Jwt:Key**: change it to any random text of **at least 32 characters**. The app refuses to start if it's shorter.

### 4.2 Run
1. In the toolbar's run dropdown (next to the green ▶), choose **IIS Express**.
2. Press **F5**. If asked to trust the development SSL certificate, click **Yes** both times.
3. The browser opens `https://localhost:44380/`. The frontend isn't there yet, so a 404 is expected. Go to **`https://localhost:44380/swagger`**.

### 4.3 Test the API in Swagger
1. **POST `/api/auth/register`** → *Try it out* → body:
   ```json
   { "name": "Tina Teacher", "dateOfBirth": "1990-04-10", "designation": "Teacher", "email": "tina@test.com", "password": "secret1" }
   ```
   Execute → expect **201**.
2. Register a student the same way: `"designation": "Student"`, `"email": "sam@test.com"`.
3. **POST `/api/auth/login`** with `{ "email": "tina@test.com", "password": "secret1" }` → **200**. Copy the `token` value (without quotes).
4. Click **Authorize** (top right) → paste the token → Authorize → Close.
5. **POST `/api/courses`**:
   ```json
   { "code": "CS101", "title": "Intro to Programming", "description": "C# basics", "credits": 3 }
   ```
   → **201**. Then try **GET**, **PUT `/api/courses/1`** and **DELETE** → 200 / 200 / 204.
6. **Role check:** log in as `sam@test.com`, *Authorize* with Sam's token (Logout first in the dialog), and try **POST `/api/courses`** → **403 Forbidden**. **GET** still works → **200**. ✅ Student = read-only.
7. **Negative checks:** POST a course with `"credits": 50` → **400**. GET `/api/courses/999` → **404**. Call GET without a token (Logout in Authorize) → **401**.
8. In SSMS, run `SELECT * FROM dbo.Users` → `PasswordHash` starts with `$2a$` or `$2b$`, so the password is not stored in plain text ✅. Now run `02_practice_queries.sql` too.

**Git checkpoint:** (only if you changed `appsettings.json`)
```bash
git add .
git commit -m "Configure connection string and JWT settings for local IIS Express"
```

> A real app would keep the JWT key out of Git (e.g. with *Manage User Secrets*). For this assignment, appsettings.json is fine, but mention it if asked about security.

---

## Phase 5: AngularJS frontend in TypeScript

**Branch:** `feature/frontend`

**How it works:** you write and edit **only** the `.ts` files in `SchoolPortal.Client/src`. Running `npm run build` (or simply building in Visual Studio, see 5.3) compiles them into `.js` files in `SchoolPortal.Api/wwwroot/app/`, which `index.html` loads. The generated `.js` files are **not** committed to Git; they are re-created on every build.

### 5.1 Update `.gitignore`
Replace your `.gitignore` with the one from the zip. It adds these lines so the generated files stay out of Git:
```
SchoolPortal.Client/.test-build/
SchoolPortal.Api/wwwroot/app/**/*.js
SchoolPortal.Api/wwwroot/app/**/*.js.map
```

### 5.2 Paste the files

**a) The pages (HTML/CSS)** go into the API project. Create `SchoolPortal.Api/wwwroot` if it doesn't exist and copy from the zip's `SchoolPortal.Api/wwwroot/`:

| File | Purpose |
|---|---|
| `index.html` | Loads AngularJS 1.8 + ngRoute (CDN), Bootstrap, and the compiled app scripts. Contains the navbar and `ng-view`. |
| `css/site.css` | Small style tweaks |
| `app/views/login.html`, `register.html`, `courses.html` | The page templates (`courses.html` has the role-based `ng-if="vm.isTeacher"` buttons) |

**b) The TypeScript project** goes next to the other projects. Copy the whole **`SchoolPortal.Client`** folder from the zip into your repo root (next to `SchoolPortal.sln`). Don't copy `node_modules` or `.test-build` if you see them; they get created.

| File in `SchoolPortal.Client/` | Purpose |
|---|---|
| `package.json` | Dependencies (TypeScript, AngularJS type definitions, Karma…) and the `build`, `watch`, `test` scripts |
| `tsconfig.json` | Compiler settings: `strict` mode, `src/` → `../SchoolPortal.Api/wwwroot/app/` |
| `src/models.ts` | **TypeScript interfaces**: `Course`, `CourseForm`, `AuthSession`, `Role = 'Student' \| 'Teacher'`… |
| `src/app.module.ts` | Module `schoolApp`, routes, registers the interceptor, **route guard** |
| `src/services/auth.service.ts` | `AuthService` class: register / login / logout, stores token + role in `localStorage` |
| `src/services/auth.interceptor.ts` | **HTTP interceptor**: adds `Authorization: Bearer <token>`; on 401 logs out |
| `src/services/course.service.ts` | `CourseService` class: typed `$http` calls (`IPromise<Course[]>` …) |
| `src/services/api-error.service.ts` | Turns error responses into readable messages |
| `src/controllers/*.controller.ts` | `NavController`, `LoginController`, `RegisterController`, `CourseController` classes |

**TypeScript + AngularJS pattern used everywhere** (you'll be asked about it):
```ts
namespace SchoolPortal {
    export class CourseService {
        static $inject = ['$http', 'API_BASE_URL'];          // tells AngularJS what to inject
        constructor(private readonly $http: angular.IHttpService, apiBaseUrl: string) { ... }
        getAll(): angular.IPromise<Course[]> { ... }          // typed return value
    }
    angular.module('schoolApp').service('CourseService', CourseService);
}
```
- `static $inject` keeps dependency injection working after minification.
- `angular.IHttpService`, `angular.IPromise<T>` and the others come from `@types/angular`.
- `namespace SchoolPortal` keeps the classes out of the global scope. The compiled files are plain browser scripts, so no module bundler is needed.

### 5.3 Install and compile
1. Open a terminal **in `SchoolPortal.Client`** and run:
   ```bash
   npm install
   npm run build
   ```
   No output from `npm run build` means **no errors**. Check that `SchoolPortal.Api/wwwroot/app/` now has `app.module.js`, `services/*.js` and `controllers/*.js`.
2. **Automatic compile on F5:** if you replaced `SchoolPortal.Api.csproj` with the one from the zip in Phase 3, this is already set up. Otherwise open `SchoolPortal.Api.csproj` and paste this just before `</Project>`:
   ```xml
   <PropertyGroup>
     <ClientDir>$(MSBuildProjectDirectory)\..\SchoolPortal.Client</ClientDir>
   </PropertyGroup>

   <Target Name="BuildTypeScriptClient" BeforeTargets="Build">
     <Warning Condition="!Exists('$(ClientDir)\node_modules')"
              Text="TypeScript frontend NOT compiled: open a terminal in SchoolPortal.Client and run 'npm install' once." />
     <Exec Condition="Exists('$(ClientDir)\node_modules')"
           Command="npm run build"
           WorkingDirectory="$(ClientDir)" />
   </Target>
   ```
   Now every **Build** or **F5** in Visual Studio compiles the TypeScript first. A TypeScript error shows up in the **Error List** and stops the build, just like a C# error.
3. **While developing**, you can run `npm run watch` in a terminal. It recompiles every time you save a `.ts` file. Then just refresh the browser (Ctrl+F5).

### 5.4 Run and try it
1. Press **F5** (IIS Express). The browser opens the **Login** page.
2. **Register** a Student (e.g. `amy@test.com`), log in → Courses page shows the list, a blue "read-only access" message, and **no** Add/Edit/Delete buttons.
3. **Logout**, log in as the Teacher → **+ Add Course**, **Edit** and **Delete** buttons appear. Add, edit and delete a course.
4. Try a wrong password → "Invalid email or password." Try registering the same email twice → "An account with this email already exists."
5. **See TypeScript at work:** in `course.controller.ts`, change `this.courses = courses;` to `this.courses = 'oops';` and run `npm run build`. You get `Type 'string' is not assignable to type 'Course[]'`. Plain JavaScript would only fail in the browser. Undo the change.

> Hiding buttons is only for a nicer UI. Real security is the `[Authorize(Roles = "Teacher")]` on the API, which you proved in Phase 4.3.

**Git checkpoint:**
```bash
git status        # check: NO wwwroot/app/*.js files listed, only .ts / .html / config files
git add .
git commit -m "Add AngularJS frontend in TypeScript with JWT interceptor and role-based UI"
```
Push, PR, merge.

---

## Phase 6: Backend unit tests (xUnit + Moq)

**Branch:** `feature/backend-tests`

### 6.1 Add the test project
1. Right-click the solution → **Add → New Project** → **xUnit Test Project** (C#) → name `SchoolPortal.Api.Tests` → Framework **.NET 8.0** → Create.
2. Delete `UnitTest1.cs`.
3. Right-click **Dependencies** of the test project → **Add Project Reference** → tick `SchoolPortal.Api` → OK.
4. Package Manager Console, **Default project = `SchoolPortal.Api.Tests`**:
   ```powershell
   Install-Package Moq -Version 4.20.72
   ```
5. Double-click the test project to open its `.csproj` and add this inside `<Project>` (it lets tests use ASP.NET types like `DefaultHttpContext`):
   ```xml
   <ItemGroup>
     <FrameworkReference Include="Microsoft.AspNetCore.App" />
   </ItemGroup>
   ```
   *(Or replace the whole `.csproj` with the one from the zip.)*

### 6.2 Paste the tests
Copy from the zip's `SchoolPortal.Api.Tests/` into your test project folder:
- `Helpers/SqlExceptionFactory.cs`
- `Services/CourseServiceTests.cs`, `Services/AuthServiceTests.cs`
- `Controllers/CoursesControllerTests.cs`
- `Middleware/ExceptionHandlingMiddlewareTests.cs`

### 6.3 Run them
**Test → Test Explorer → Run All Tests** (or `dotnet test` in the terminal). All should be green: **47 test cases** (each `InlineData` row of a Theory counts as one).

### 6.4 What the tests cover (match against the assignment)

| Requirement | Tests |
|---|---|
| CRUD valid inputs → expected outputs | `GetAllAsync_ReturnsAllCourses`, `GetByIdAsync_ExistingId_ReturnsCourse`, `CreateAsync_ValidRequest_ReturnsCourseWithNewId`, `UpdateAsync_ExistingCourse_…`, `DeleteAsync_ExistingCourse_…` |
| Edge cases (null / invalid) | `CreateAsync_NullRequest_…`, `CreateAsync_InvalidValues_…` (6 cases), `GetByIdAsync_InvalidId_…` (0, -5), `…MissingCourse_ThrowsNotFound…`, `RegisterAsync_InvalidDesignation_…`, `RegisterAsync_FutureDateOfBirth_…` |
| **SqlException** handling | `GetAllAsync_WhenDatabaseFails_…`, `CreateAsync_WhenDatabaseFails_…`, `DeleteAsync_WhenDatabaseFails_…`, `LoginAsync_WhenDatabaseFails_…`, `DataAccessException_Returns500…` |
| Role-based access (Student can't CRUD, Teacher can) | `WriteActions_AreTeacherOnly_StudentCannotPerformThem` (Create/Update/Delete), `ReadActions_AllowStudentsAndTeachers`, `Controller_RequiresAuthentication` |
| Hashed passwords | `RegisterAsync_ValidRequest_StoresHashedPassword_NotPlainText` |
| Moq mocks the ADO.NET DAL | Every service test uses `Mock<ICourseRepository>` / `Mock<IUserRepository>`, so no database is touched |
| AAA pattern | Look for the `// Arrange // Act // Assert` comments |

**Why `SqlExceptionFactory`?** `SqlException` has no public constructor, so you can't write `new SqlException()`. `RuntimeHelpers.GetUninitializedObject` creates a real `SqlException` object for Moq to throw. This is a common question in reviews.

**Git checkpoint:**
```bash
git add .
git commit -m "Add xUnit + Moq unit tests for services, controller roles and error handling"
```
Push, PR, merge.

---

## Phase 7: Frontend unit tests (Jasmine + Karma, in TypeScript)

**Branch:** `feature/frontend-tests`

1. The specs are already inside the `SchoolPortal.Client` folder you copied in Phase 5:
   - `karma.conf.js` and `tsconfig.spec.json`
   - `specs/test-helpers.ts`, `specs/auth.service.spec.ts`, `specs/course.service.spec.ts`, `specs/course.controller.spec.ts`, `specs/login.controller.spec.ts`

   If you skipped them, copy them now.
2. In a terminal **in `SchoolPortal.Client`**:
   ```bash
   npm test
   ```
   This does two things:
   - `tsc -p tsconfig.spec.json` compiles `src/*.ts` and `specs/*.ts` into `.test-build/`. A type error in a test stops here.
   - `karma start` opens headless Chrome, loads AngularJS + angular-mocks + the compiled code + the HTML views, and runs Jasmine.
3. Expected result: **`Executed 24 of 24 SUCCESS`**.

`node_modules` and `.test-build` are in `.gitignore`. Never commit them; teammates just run `npm install`.

**What a TypeScript spec looks like:**
```ts
beforeEach(angular.mock.module('schoolApp', 'templates'));

beforeEach(angular.mock.inject((_CourseService_: SchoolPortal.CourseService,
                                _$httpBackend_: angular.IHttpBackendService) => { ... }));

it('getAll() returns the course list on SUCCESS', () => {
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 1, code: 'CS101', ... }]);   // Arrange
    courseService.getAll().then(data => { courses = data; });                                 // Act
    $httpBackend.flush();
    expect(courses[0].code).toBe('CS101');                                                     // Assert
});
```

| Requirement | Specs |
|---|---|
| ≥ 2 controllers/services | `AuthService`, `CourseService`, `CourseController`, `LoginController` (4) |
| Successful API response | "stores the token … after a SUCCESSFUL login", "loads and shows courses when the API call SUCCEEDS", "goes to /courses after a SUCCESSFUL login" |
| Error / failure response | "rejects … when login FAILS (401)", "getAll() rejects … (500)", "shows the error message when the API call FAILS", "TEACHER sees the API validation error when save FAILS (400)" |
| Role-based UI visibility | "TEACHER sees Add, Edit and Delete controls" and "STUDENT does NOT see Add, Edit or Delete controls" render the **real `courses.html`** and check which buttons exist |
| `$httpBackend` mocking | Every spec uses `$httpBackend.expectGET/POST/PUT/DELETE` |
| JWT interceptor | "sends the JWT as a Bearer token", "a 401 response logs the user out" |

**Git checkpoint:**
```bash
git add .
git commit -m "Add Jasmine + Karma unit tests in TypeScript for AngularJS services and controllers"
```
Push, PR, merge.

---

## Phase 8: Deployment

### 8.1 IIS Express (required, already done)
The **IIS Express** profile in `launchSettings.json` hosts the API **and** the AngularJS app at `https://localhost:44380`. Pressing **F5** with that profile is your local deployment. Show this in your demo.

### 8.2 Full local IIS (optional, if your manager wants "deploy using IIS")
1. **Turn on IIS:** Windows search → *Turn Windows features on or off* → tick **Internet Information Services** → OK.
2. Install the **ASP.NET Core 8 Hosting Bundle** (from Microsoft's .NET 8 download page), then restart.
3. **Publish:** first **Build → Rebuild Solution** (this compiles the TypeScript into `wwwroot/app`), then right-click `SchoolPortal.Api` → **Publish** → **Folder** → `C:\inetpub\SchoolPortal` → Finish → **Publish**. Check that `C:\inetpub\SchoolPortal\wwwroot\app\app.module.js` exists.
4. **IIS Manager** (`inetmgr`):
   - **Application Pools → Add**: name `SchoolPortalPool`, .NET CLR version **No Managed Code**.
   - **Sites → Add Website**: name `SchoolPortal`, pool `SchoolPortalPool`, physical path `C:\inetpub\SchoolPortal`, port `8080`.
5. **Database access for IIS.** LocalDB doesn't work under IIS, so use SQL Server Express (`.\SQLEXPRESS`): run `01_schema.sql` there, then in SSMS:
   ```sql
   CREATE LOGIN [IIS APPPOOL\SchoolPortalPool] FROM WINDOWS;
   USE SchoolPortalDb;
   CREATE USER [IIS APPPOOL\SchoolPortalPool] FOR LOGIN [IIS APPPOOL\SchoolPortalPool];
   ALTER ROLE db_datareader ADD MEMBER [IIS APPPOOL\SchoolPortalPool];
   ALTER ROLE db_datawriter ADD MEMBER [IIS APPPOOL\SchoolPortalPool];
   GRANT EXECUTE TO [IIS APPPOOL\SchoolPortalPool];
   ```
   Then edit `C:\inetpub\SchoolPortal\appsettings.json` → `Server=.\\SQLEXPRESS;…`.
6. Browse to `http://localhost:8080`. (Swagger is only enabled in Development, so it won't show here. That's expected.)

**Git checkpoint:** Publish output is in `.gitignore`. Commit only if you changed code.

---

## Phase 9: Regression testing and final submission

**Regression testing** means re-running *all* tests after *any* code change to make sure nothing that used to work broke.

1. Make a small change, e.g. in `CourseService.ValidateRequest` change the max credits from 10 to 12.
2. Run both suites:
   ```bash
   dotnet test
   cd SchoolPortal.Client && npm test
   ```
3. `CreateAsync_InvalidValues_ThrowsBadRequest` (the "credits = 11" row) now **fails**. That's regression testing catching a changed rule. Undo the change and re-run → all green.
4. Final steps:
   ```bash
   git checkout main
   git pull
   git log --oneline          # your history shows every phase
   ```
5. Take screenshots for the submission: ER diagram, Swagger 201/403/401 results, Student vs Teacher pages, Test Explorer (all green), Karma output (24 SUCCESS).

---

## Requirements checklist

| Assignment item | Where it's done |
|---|---|
| VS Community, ASP.NET Core Web API, SQL Server, AngularJS | Phases 3, 2, 5 (AngularJS written in TypeScript) |
| IIS Express local host | `launchSettings.json`, Phase 4 / 8.1 |
| Git + GitHub check-in/check-out, push/pull | Phase 1.4 routine, a branch + PR per phase |
| ADO.NET: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter + DataSet | `CourseRepository.cs`, `UserRepository.cs` |
| Raw SQL **and** stored procedures | `UserRepository` (inline), `CourseRepository` (SPs) |
| No ORM | Only `Microsoft.Data.SqlClient` is used |
| Connection string in appsettings.json, injected | `appsettings.json` → `IConfiguration` in repository constructors |
| Dedicated DAL / Repository | `Data/` folder with interfaces |
| Parameterized queries | Every `command.Parameters.Add(...)` |
| xUnit + Moq, ≥5 tests, valid / edge / SqlException | `SchoolPortal.Api.Tests`, 47 cases |
| Role tests (Student can't CRUD, Teacher can) | `CoursesControllerTests` role section |
| Jasmine + Karma, ≥2 controllers/services, success / error / role UI, `$httpBackend` | `SchoolPortal.Client/specs`, 24 specs (TypeScript) |
| MVC / Web API pattern, OOP | Models / Controllers / Services / Repositories, interfaces + DI |
| SSMS, ER diagram, normalization, tables, joins & subqueries | Phase 2, `02_practice_queries.sql` |
| JWT authentication | `TokenService`, `Program.cs`, `auth.interceptor.ts` |
| Roles: Student = Read, Teacher = CRUD | `[Authorize(Roles=…)]` + `ng-if="vm.isTeacher"` |
| Hashed passwords | BCrypt in `PasswordHasher.cs` |
| Registration: Name, DOB, Designation, Email, Password | `register.html`, `RegisterRequest`, `AuthService.RegisterAsync` |
| HTTP interceptor sends JWT | `auth.interceptor.ts` |
| Role-based UI rendering | `courses.html` |
| Deploy locally with IIS | Phase 8 |
| Regression testing | Phase 9 |

---

## Troubleshooting

| Problem | Fix |
|---|---|
| `A network-related or instance-specific error… SQL Server` | Wrong server name in the connection string. Use exactly the server name that works in SSMS, with `\\` in JSON. |
| `Cannot open database "SchoolPortalDb"` | You didn't run `01_schema.sql`, or ran it on a different server. |
| `Could not find stored procedure 'dbo.sp_Courses_GetAll'` | Re-run the whole `01_schema.sql` (all of it, F5). |
| App crashes at start: `Jwt:Key … at least 32 characters` | Make the key longer in `appsettings.json`. |
| 401 on every course call | Token missing or expired (60 min). Log in again. In Swagger, click Authorize again. |
| 403 on POST/PUT/DELETE | You're logged in as a Student. That's correct behavior. |
| Login page is blank / Angular not loading | Press F12 → Console. **404 for `app/app.module.js`** → the TypeScript wasn't compiled: run `npm install` once and `npm run build` in `SchoolPortal.Client` (or Rebuild in VS). **`angular is not defined`** → no internet for the CDN. |
| Build warning "TypeScript frontend NOT compiled" | Run `npm install` once in `SchoolPortal.Client`, then Rebuild. |
| VS build error `'npm' is not recognized` | Node.js isn't on Visual Studio's PATH. Install Node.js LTS, then **restart Visual Studio**. |
| TypeScript error, e.g. `TS2322: Type 'string' is not assignable…` | Fix the line shown in the `.ts` file (not the generated `.js`). Run `npm run build` to check. |
| You edited a `.js` file in `wwwroot/app` and your change vanished | Those files are generated. Always edit the `.ts` file in `SchoolPortal.Client/src`. |
| Browser shows old JS after changes | Hard refresh: **Ctrl + F5**. |
| `npm test`: "No binary for ChromeHeadless" | Install Chrome, or point to Edge: `set CHROME_BIN=C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe` then `npm test`. |
| Tests can't find `DefaultHttpContext` | Add the `FrameworkReference` from step 6.1.5. |
| `net8.0` not installed | Install the .NET 8 SDK, or change `TargetFramework` in both `.csproj` files to the version you have. |
