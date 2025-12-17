# InovaSys Mobile + API

A .NET 8 .NET MAUI mobile app (Android) with a .NET 8 Web API and SQL Server (Dapper) for user management.

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or Full)
- Visual Studio 2022 (with .NET MAUI workload) or VS Code
- Android SDK + Android Emulator (or a physical Android device)
- Git

## Repository Structure

- API: ../Inovasys.Api
- Mobile: .

## Getting Started

### 1) Clone Repositories

Clone this workspace (API + Mobile) and the web app used to provision the database:

```bash
git clone https://github.com/Dzhanel/InovasysMobile.git
cd InovasysMobile

# Clone the web app used to create the database
git clone https://github.com/Dzhanel/InovasysWeb.git
```

### 2) Restore NuGet Packages

At the solution root:

```bash
dotnet restore
```

Or individually:

```bash
dotnet restore Inovasys.Api
dotnet restore InovasysMobile
```

### 3) Create the Database (Required First Task)

You need to run the first task to create the DB from the web app repo: github.com/Dzhanel/InovasysWeb

1. Open the `InovasysWeb` solution in Visual Studio.
2. Run the first task to provision the database (see that repo's README for details). The DB is created on first run in that project.
3. Confirm the database exists (e.g., `InovasysDb`) in SQL Server.

If you prefer CLI and that project uses EF Migrations, run:

```bash
cd InovasysWeb
dotnet restore
# Example if EF Core is used in the web app
dotnet ef database update
```

### 4) Add User Secrets to the API Project

Configure the SQL Server connection string in the API via .NET User Secrets so it is not stored in appsettings.

```bash
cd ../Inovasys.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=InovasysDb;Trusted_Connection=True;MultipleActiveResultSets=true"
dotnet user-secrets list
```

Adjust the value as needed for your SQL Server instance.

### 5) Run the API

```bash
cd ../Inovasys.Api
dotnet run
```

Note the URL printed (e.g., `https://localhost:5xxx`). For Android emulators, use `https://10.0.2.2:PORT` to reach the host machine instead of `https://localhost`.

### 6) Configure Mobile App API Base URL

Update the API base address to match your running API:

- InovasysMobile/MauiProgram.cs

Set the base URL to `https://10.0.2.2:PORT` for Android emulator or the machine IP for a physical device.

### 7) Run the Mobile App (Android)

**Using Visual Studio:**
- Set startup project to `InovasysMobile`
- Select an Android emulator or device
- Press `F5`

**Using .NET CLI:**

```bash
cd InovasysMobile
dotnet build -t:Run -f net8.0-android
```

## Notes

- The app is in developed! Implemntet features tested on an Android phone and Android emulator.
- Ensure the API is running and reachable from the device/emulator.
- If using HTTPS locally, consider trusting dev certificates or switching to HTTP for emulator testing.

