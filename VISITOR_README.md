# VisitorManagement

A Visitor Management System built with **ASP.NET Core (.NET 10)**, consisting of a separate MVC front end and a Web API back end, using SQL Server for data storage.

## Overview

This project lets an organization manage visitor requests — visitors (or front-desk staff) submit visit requests, admins review and approve/reject them, and employees can track their own requests. Authentication is handled via JWT/API-key backed by the Web API, with the MVC app consuming that API.

## Features

- Visitor request creation
- Admin approval workflow for visitor requests
- "My Requests" view for tracking visitor request status
- Login/authentication flow
- Separated API layer secured with JWT + API key middleware

## Project Structure

```
VISITOR_PROJECT/
├── MVC/
│   └── VisitorMVC/
│       ├── VisitorMVC/            # ASP.NET Core MVC front end (Controllers, Views, wwwroot)
│       ├── VisitorMVC.Core/       # Shared models/view models
│       └── VisitorMVC.slnx
├── WebApi/
│   └── VisitorWebApi/
│       ├── VisitorWebApi/             # ASP.NET Core Web API (Controllers, Program.cs)
│       ├── VisitorWebApi.Core/        # Interfaces & models (Login, VisitorRequest)
│       ├── VisitorWebApi.Data/        # Data access layer (repositories, DB connection factory)
│       ├── VisitorWebApi.Utilities/   # Shared services (JWT, API key middleware)
│       └── VisitorWebApi.slnx
└── Screenshots/                   # App screenshots (Add, AdminPage, EmpPage)
```

## Tech Stack

- ASP.NET Core MVC & Web API (.NET 10)
- SQL Server (ADO.NET based repositories)
- Serilog for logging
- JWT authentication + custom API key middleware
- Bootstrap, jQuery, jqGrid (front end)

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express or full edition)
- Visual Studio 2022 / VS Code with C# extension

## Database Setup

1. Create a SQL Server database named `ASSESSMENT` (or update the connection string to point at your own database name).
2. Update the connection string in `WebApi/VisitorWebApi/VisitorWebApi/appsettings.json` (`ConnectionStrings:DefaultConnection`) with your SQL Server instance, username, and password.

> ⚠️ **Security note:** The sample `appsettings.json` contains a hardcoded SQL Server username/password, a JWT signing key, and an API token. Replace these with your own values (ideally via environment variables or [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)) before deploying, and avoid committing real credentials to source control.

## Running the Project

Run the Web API first, then the MVC app (in separate terminals):

```bash
# Terminal 1 - Web API
cd WebApi/VisitorWebApi
dotnet restore
dotnet build
dotnet run --project VisitorWebApi

# Terminal 2 - MVC app
cd MVC/VisitorMVC
dotnet restore
dotnet build
dotnet run --project VisitorMVC
```

Then open the MVC app URL shown in the console (e.g. `https://localhost:5001`).

## Screenshots

See the `Screenshots/` folder for sample views (`Add.jpg`, `AdminPage.jpg`, `EmpPage.jpg`).

## License

This project is provided as-is for educational/sample purposes.
