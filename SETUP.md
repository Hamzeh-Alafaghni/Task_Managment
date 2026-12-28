# Setup

Assumed namespace: `TaskManagementApi`. Change it if your project uses another one.

## 1. Packages (use the major version that matches your .NET version)
    dotnet add package Microsoft.EntityFrameworkCore.SqlServer
    dotnet add package Microsoft.EntityFrameworkCore.Design

## 2. Program.cs (add these, do not replace the file)
    using Microsoft.EntityFrameworkCore;
    using TaskManagementApi.Data;

    // before builder.Build()
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

## 3. appsettings.json (add this section; adjust the server name)
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
    }

## 4. Migration (only if there is no Migrations folder yet)
    dotnet ef migrations add InitialCreate
    dotnet ef database update

If `dotnet ef` is not found: `dotnet tool install --global dotnet-ef`
