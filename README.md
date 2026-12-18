# Campus Event Registration Management System

## Project Overview
An ASP.NET Core MVC web application for managing campus events and student registrations. This project uses Entity Framework Core with SQL Server to store and manage data persistently.

## Features

### Event Management
- Create new campus events
- View event details and event listings
- Edit existing events
- Delete events
- Prevent deletion of events that have existing registrations

### Registration Management
- Register students for campus events
- Retrieve events dynamically from the database using a dropdown
- View registration details along with associated event information
- Edit existing registrations
- Cancel registrations with a confirmation page
- View all registrations in a database-backed listing

### Database Integration
- Entity Framework Core Code First approach
- SQL Server database integration
- One-to-Many relationship between Events and Registrations
- Database migrations
- Seed data for initial events
- Asynchronous database operations
- Registration records persist after application restart

### Validation and Error Handling
- Required field validation
- Email format validation
- Student name length validation
- Participant count validation
- Invalid ID handling
- Missing record handling

## Technologies Used
- C#
- ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server
- Razor Views
- LINQ
- Visual Studio

## Database Setup

1. Make sure SQL Server is installed and running.
2. Update the connection string in `appsettings.json` if required.
3. Open the Package Manager Console in Visual Studio.
4. Run the following commands:

```powershell
Update-Database
```

If migrations are not available, create one first:

```powershell
Add-Migration InitialCreate
Update-Database
```

## How to Run

1. Clone or download the repository.
2. Open the project in Visual Studio.
3. Configure the SQL Server connection string.
4. Apply the database migrations.
5. Run the application using Visual Studio.

## Project Structure

- `Controllers` - Handles application requests and CRUD operations
- `Models` - Event and Registration entity classes
- `ViewModels` - Registration form data and validation
- `Data` - ApplicationDbContext
- `Views` - Razor pages for event and registration management
- `Migrations` - EF Core database migrations

## Learning Objectives
- Implement database integration using Entity Framework Core
- Understand Code First migrations
- Apply One-to-Many relationships
- Perform asynchronous CRUD operations
- Use ViewModels and data validation
- Build an ASP.NET Core MVC application connected to SQL Server

## Author
CodeGirls .NET Training Assignment
