# 🚀 Detailed Steps to Setup LMS Web API using GitHub Copilot Agent (Simplified)

### ✅ Project Structure
## 1️⃣ Create New LMS Web API Project
**Prompt:**

Set up a boilerplate .NET 8 Web API solution for a Learning Management System (LMS) using a clean architecture approach.
Requirements:
- Minimize manual steps in setup and configuration
- Avoid redundant comments; include only useful ones
- Do NOT create a new folder — use the current workspace directory.
- Create a .NET 8 solution (.sln) in the current directory.
- Add the following projects as separate class libraries:
    1. LMS.Domain (Class Library) – Entity models and shared contracts.
    2. LMS.Infrastructure (Class Library) – EF Core DbContext and database configuration.
    3. LMS.Repositories (Class Library) – Contains:
        - `IRepositories` folder for repository interfaces.
        - `Repositories` folder for repository implementations.
    4. LMS.Services (Class Library) – Contains:
        - `IServices` folder for service interfaces.
        - `Services` folder for service implementations.
    5. LMS.API (Web API) – Presentation layer with controllers and middleware.
    6. LMS.Tests (xUnit Test Project) – For unit test coverage
- Add correct project references:
    - LMS.API → LMS.Services, LMS.Domain
    - LMS.Services → LMS.Repositories, LMS.Domain
    - LMS.Repositories → LMS.Infrastructure, LMS.Domain
    - LMS.Infrastructure → LMS.Domain
    - LMS.Tests → LMS.Services, LMS.Repositories, LMS.Infrastructure, LMS.Domain
- In LMS.API, configure:
    - Swagger UI
    - Nullable reference types
    - Proper DI setup in Program.cs for all services and contexts
    - Integrate logging using Serilog
Place all projects and the solution in the current folder without creating any nested subfolders.


---

## 2️⃣ Implement Logging Mechanism for Traceability and Debugging

**Prompt:**

- Integrate a robust logging system using Serilog:
  - Install NuGet packages:
  - Serilog.AspNetCore
  - Serilog.Sinks.Console
  - Serilog.Sinks.File

- Create a LoggerConfiguration in Program.cs:

```json

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/lms-log.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

```
- Register Serilog before building the app:

```json
builder.Host.UseSerilog();
```
- Ensure logs are written during:
  - API calls
  - Exceptions (through middleware)
  - Authentication events

---

## 3️⃣  Install Required NuGet Packages

**Prompt:**


Install the following NuGet packages in the appropriate projects:

➡ LMS.Infrastructure:
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools

➡ LMS.API:
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.AspNetCore.Authorization
- Microsoft.AspNetCore.Mvc.Versioning
- Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer
- Swashbuckle.AspNetCore
- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File

➡ LMS.Repositories:
- Microsoft.EntityFrameworkCore.Abstractions (if needed)

➡ LMS.Services:
- No additional packages required

➡ LMS.Tests:
- xunit
- Moq
- Microsoft.NET.Test.Sdk
- FluentAssertions

General Instructions:
- Use only the public NuGet.org feed (https://api.nuget.org/v3/index.json)
- Add a NuGet.config at the solution root to restrict to public feed
- Use `dotnet add package` with explicit source when needed

---

## 4️⃣ Setup Database Connection

**Prompt:**

In LMS.API, update `appsettings.json` with the following connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LMSDb;User Id=sa;Password=123s;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

In Program.cs of LMS.API:
- Register LMSDbContext from LMS.Infrastructure using the connection string "DefaultConnection"
- Use `AddDbContext<LMSDbContext>()`

---

## 5️⃣ Create DbContext and Entities

**Prompt:**

In LMS.Infrastructure, create `LMSDbContext` class:
- Inherit from `DbContext`
- Add `DbSet<T>` for Course, Quiz, User
- Use Fluent API and DataAnnotations where needed

In LMS.Domain:
- Create separate classes for each entity:
  - `Course.cs`: Id, Name, Description
  - `Quiz.cs`: Id, Title, CourseId (FK)
  - `User.cs`: Id, Username, PasswordHash, Role

Use:
- [Required], [MaxLength]
- Decorate navigation properties with [JsonIgnore]

Ensure relationships are well configured (1-to-many for Course → Quizzes)

---

## 6️⃣  Create Initial Migration & SQL Script

**Prompt:**

From LMS.Infrastructure:

- Run EF Core command: `dotnet ef migrations add InitialCreate`
- Apply migration: `dotnet ef database update`
- Generate SQL script: `dotnet ef migrations script -o ./LMS.Infrastructure/DatabaseScripts/InitialDatabaseSetup.sql`

Include:
- Table creation
- Constraints
- Insert sample data for Courses, Quizzes, and Users

Ensure `DatabaseScripts` folder exists inside `LMS.Infrastructure`.

---

## 7️⃣ Create Repositories, Services, and Controllers

**Prompt:**

For each entity (Course, Quiz, User):

➡ In LMS.Repositories:
- Create `IRepositories` folder:
  - ICourseRepository.cs, IQuizRepository.cs, IUserRepository.cs
- Create `Repositories` folder:
  - CourseRepository.cs, QuizRepository.cs, UserRepository.cs

➡ In LMS.Services:
- Create `IServices` folder:
  - ICourseService.cs, IQuizService.cs, IUserService.cs
- Create `Services` folder:
  - CourseService.cs, QuizService.cs, UserService.cs

➡ In LMS.API:
- Create RESTful controllers (CourseController, etc.)
- Support CRUD operations with [Authorize] for POST/PUT/DELETE
- Make methods async
- Use a consistent response wrapper model
- Apply API versioning:

Register all dependencies in Program.cs of LMS.API:
- Repositories from LMS.Repositories.Repositories
- Services from LMS.Services.Services


---

## 8️⃣ Add Unit Test Coverage with xUnit

**Prompt:**

- Set up automated unit testing:
  - Use xUnit as the testing framework
  - Use Moq for mocking dependencies
  - Use FluentAssertions for expressive test syntax

- In LMS.Tests:
- Create test folders for each layer: Services, Repositories
  - Add test classes:
  - CourseServiceTests
  - UserRepositoryTests
- Write tests for success/failure cases
- Use constructor injection for mocks:

```json
public class CourseServiceTests {
    private readonly Mock<ICourseRepository> _courseRepoMock;
    private readonly CourseService _courseService;

    public CourseServiceTests() {
        _courseRepoMock = new Mock<ICourseRepository>();
        _courseService = new CourseService(_courseRepoMock.Object);
    }

    [Fact]
    public async Task GetAllCourses_ShouldReturnCourses() {
        // Arrange, Act, Assert
    }
}
```
- Run tests using dotnet test

---

## 9️⃣ Setup Global Exception Handling Middleware

**Prompt:**

In LMS.API:

- Create a `Middleware` folder.
- Create `GlobalExceptionMiddleware` class:
  - Catch unhandled exceptions
  - Log using Serilog
  - Return HTTP 500 with a generic message

- Register the middleware in Program.cs using `app.UseMiddleware<GlobalExceptionMiddleware>()`

---

## 1️⃣0️⃣ Setup JWT Authentication

**Prompt:**

In LMS.API:

- Add JWT settings in `appsettings.json`
- Configure JWT authentication in `Program.cs`:
  - Use `AddAuthentication().AddJwtBearer(...)`
  - Validate issuer, audience, lifetime, and signing key
- Add this line to register authorization:

```csharp
builder.Services.AddAuthorization();
```

- Create a simple auth service to generate JWTs on login
- Apply [Authorize] attribute on secure routes

Ensure required packages (`Microsoft.AspNetCore.Authentication.JwtBearer` and `Microsoft.AspNetCore.Authorization`) are installed in LMS.API


---

## 1️⃣1️⃣  Configure Swagger UI for JWT

**Prompt:**

In LMS.API:

- Configure Swagger to support JWT Bearer
  - Add security definition in `SwaggerGenOptions`
  - Add global security requirement

- Add a `UserController` with a `/login` endpoint
  - Accept username & password
  - Return JWT on successful login
  - Show how to test this in Swagger with token input


---

## 🔧 Common Build/Dependency Fixes

**Prompt:**

If any package/dependency issues arise:
- Run `dotnet restore`
- Clean and rebuild the solution
- Reinstall missing packages
- Check project references are correctly linked
- Run tests: dotnet test
- Ensure EF CLI tools are installed with: `dotnet tool install --global dotnet-ef`

---

## 🔁 Final LMS Architecture Flow

```plaintext
Create Solution & Projects ➔ Setup DB Context ➔ Define Entities ➔ Migrations ➔ Repositories ➔ Services ➔ Controllers ➔ Exception Middleware ➔ JWT ➔ Swagger

