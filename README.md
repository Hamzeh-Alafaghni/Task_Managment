# Task Management API

ASP.NET Core Web API for managing user tasks with JWT Bearer Authentication and Entity Framework Core (Code First).

## Features
- **Authentication:** Signup (with duplicate email/username validation and BCrypt password hashing) and Login returning a JWT token (`UserId`, `Username`, `Email` claims).
- **Task Management:** Create, filter by criteria (`Title`, `StatusId`), view by ID, update, and delete tasks scoped strictly to the logged-in user.
- **Database:** Relational SQL Server schema with `Users`, `Lookups`, and `Tasks` tables plus seeded `Task Status` lookup values.

## Setup & Run
1. Update the `DefaultConnection` string in `TaskManagement/appsettings.json` to match your SQL Server instance.
2. Apply the database migrations:
   ```bash
   cd TaskManagement
   dotnet ef database update


dotnet run

