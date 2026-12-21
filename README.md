# Course Registration System

A REST API for university course registration, built as a database course project with ASP.NET Core and Entity Framework Core.

## Resources

CRUD endpoints under `/api`: `Students`, `Advisors`, `Courses`, `CourseQuotas`, `StudentCourseSelections`, `NonConfirmedSelections`, `CourseSelectionHistories`, `Transcripts`, `Users`

## Run

Requires the .NET 8 SDK and SQL Server. Set your connection string in `appsettings.json`, then:

```bash
cd VTWeb1/VTWeb1
dotnet ef database update
dotnet run
```

## Tech

C#, ASP.NET Core 8, Entity Framework Core 9, SQL Server, Swagger
