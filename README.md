# COMP2139 ICE

ASP.NET Core MVC project for Labs 1–4.

## What's included

- Home and About pages
- Project model, controller and Razor views
- PostgreSQL connection with Entity Framework Core
- Project Create, Details, Edit and Delete pages
- Initial database migration in the `Migrations` folder

## Running the project

You'll need .NET 9 and PostgreSQL installed.

1. Open `COMP2139_ICE.sln` in Rider or another .NET IDE.
2. Create a PostgreSQL database called `ProjectManagementDB`.
3. Open a terminal in the project folder and run:

   ```bash
   dotnet restore
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProjectManagementDB;Username=postgres;Password=YOUR_PASSWORD"
   dotnet ef database update
   dotnet run --launch-profile http
   ```

   If `dotnet ef` is not installed, install the matching EF Core tool first:

   ```bash
   dotnet tool install --global dotnet-ef --version 9.0.0
   ```

4. Open `http://localhost:5091`.

`CHANGE_ME` in `appsettings.json` is just a placeholder. Use your own local database credentials, and don't commit real passwords.

## Before submitting

Run `dotnet build`, apply the database migration, and test the Project pages with PostgreSQL before submitting.
