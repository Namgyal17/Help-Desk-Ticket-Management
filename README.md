# HelpDeskManagement

Help Desk Ticket Management System built using ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, SQL Server, xUnit, Moq and GitHub.

## Features

- **Dashboard**: High-level widgets summarizing Total Tickets, Open Tickets, and Closed Tickets.
- **View All Tickets**: List of all tickets in a clean, modern dashboard table.
- **Ticket Details**: Detailed view of each ticket, including status, priority, description, creation date, and reporter.
- **Raise New Ticket**: Creation form with validation (priority dropdown, default status "Open").
- **Edit Ticket**: Edit capabilities for ticket status, priority, title, and description.
- **Delete Ticket**: Secure deletion of tickets.
- **Filter by Status**: Clean navigation filter to slice and view tickets by status (Open, In Progress, Closed).

## Technologies Used

- **Backend API**: ASP.NET Core Web API, Entity Framework Core (SQL Server provider)
- **Architecture**: Repository Pattern, Asynchronous programming, Service Layer separation
- **Frontend MVC**: ASP.NET Core Model-View-Controller, HttpClient integration
- **Testing**: xUnit, Moq (mocking database repositories, testing controllers)
- **Version Control**: Git, GitHub

## Project Structure

```
HelpDeskManagement/
├── HelpDesk.Api/      # REST API, DB Context, Repositories, Controllers
├── HelpDesk.Mvc/      # MVC Web App UI, Controllers, Service Layer (HttpClient)
├── HelpDesk.Tests/    # xUnit Unit Tests mocking API repositories
└── HelpDeskManagement.sln
```

## Running the Application

1. **Database Migration**:
   Run database migrations to generate database tables:
   ```bash
   dotnet ef database update --project HelpDesk.Api
   ```
2. **Run Web API**:
   ```bash
   dotnet run --project HelpDesk.Api
   ```
3. **Run MVC Web App**:
   ```bash
   dotnet run --project HelpDesk.Mvc
   ```
