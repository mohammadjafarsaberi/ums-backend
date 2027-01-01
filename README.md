# University Management System (UMS)

This repository is a learning project for building a REST API with ASP.NET Core, Entity Framework Core, and SQLite. It uses a university domain to practice modeling relationships between students, student profiles, departments, courses, and enrollments. It also provides practice with API controllers, DTOs, and database migrations.

## Run locally

Install the .NET 11 SDK, then run this command from the repository root:

```sh
dotnet run --launch-profile http
```

Open [Swagger UI](http://localhost:5192/swagger) to explore and try the API. The app applies the included Entity Framework Core migrations on startup in Development and creates the local `university.db` file if needed.
