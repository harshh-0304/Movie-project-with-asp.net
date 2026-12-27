# Movie Project with ASP.NET Core

This repository contains a simple ASP.NET Core MVC application that demonstrates basic CRUD operations for a **Movie** entity. It is built with .NET 6 (or later) and uses Entity Framework Core with a local SQL Server database.

## Table of Contents
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Project Structure](#project-structure)
- [License](#license)

## Prerequisites
- [.NET SDK 6.0+](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) **or** VS Code with C# extensions
- LocalDB (installed with Visual Studio) – used by the default connection string.

## Getting Started
1. **Clone the repository**
   ```bash
   git clone https://github.com/harshh-0304/Movie-project-with-asp.net.git
   cd Movie-project-with-asp.net/WebApplication1
   ```
2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```
3. **Apply database migrations** (creates the local DB)
   ```bash
   dotnet ef database update
   ```
   *If you don't have the `dotnet-ef` tool installed, run:*
   ```bash
   dotnet tool install --global dotnet-ef
   ```
4. **Run the application**
   ```bash
   dotnet run
   ```
   The site will be available at `http://localhost:5062` (or the HTTPS URL shown in the console).

## Project Structure
```
WebApplication1/
├─ Controllers/          # MVC controllers (Home, Movies, HelloWorld)
├─ Models/               # Domain models (Movie, SeedData, ErrorViewModel)
├─ Data/                 # DbContext and migrations
├─ Views/                # Razor views for each controller
├─ wwwroot/              # Static files (CSS, JS, images)
├─ Program.cs            # Application entry point & DI configuration
└─ appsettings.json      # Configuration (connection strings, logging)
```

## License
This project is provided under the MIT License. See the `LICENSE` file for details.
