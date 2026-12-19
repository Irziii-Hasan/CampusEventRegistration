# Campus Event Registration Management System

## Project Overview
Campus Event Registration Management System is an ASP.NET Core MVC web application developed to manage campus events and student registrations. It uses Entity Framework Core with SQL Server for database integration and supports CRUD operations for events and registrations.

The project also provides CSV, JSON, and XML export functionality to download registration records from the database.

## Features

### Event Management
- Create, view, update, and delete campus events.
- Manage event name, description, date, venue, and available seats.
- Validate event data.
- Prevent deletion of events that have existing registrations.

### Registration Management
- Register students for campus events.
- View registration details.
- Edit and delete registrations.
- Store registration date automatically.
- Associate each registration with its respective event.
- Validate registration information.

### Data Export
- Export registration records in CSV format.
- Export registration records in JSON format.
- Export registration records in XML format.
- Download exported files directly through the browser.
- Export actual database records, including related event information.

### Additional Features
- Entity Framework Core database integration.
- Event and Registration relationship.
- Model and ViewModel validation.
- Success messages for CRUD operations.
- Exception handling during export operations.
- Separate exporter classes using the `IRegistrationExporter` interface.
- DTOs for structured export data.

## Technologies Used
- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10
- Microsoft SQL Server
- Razor Views
- HTML
- CSS

## Project Structure

- `Controllers` – Handles HTTP requests and application logic.
- `Models` – Contains Event and EventRegistration entities.
- `ViewModels` – Contains ViewModels used by MVC views.
- `Data` – Contains ApplicationDbContext and database configuration.
- `Interfaces` – Contains the IRegistrationExporter interface.
- `Exporters` – Contains CSV, JSON, and XML exporter implementations.
- `DTOs` – Contains RegistrationExportDto for export data.
- `Views` – Contains Razor views for Event and Registration management.
- `Migrations` – Contains Entity Framework Core database migrations.

## Database Setup

1. Clone or download the project.
2. Open the solution in Visual Studio.
3. Update the connection string in `appsettings.json` according to your SQL Server configuration.
4. Open Package Manager Console.
5. Run the following command:

   ```powershell
   Update-Database
   ```

6. Run the application using Visual Studio.

## How to Use

1. Open the application.
2. Create and manage campus events.
3. Register students for available events.
4. View, update, or delete registrations.
5. Navigate to the Registration Index page.
6. Select CSV, JSON, or XML from the export dropdown.
7. Click Download to export registration records.

## Author
Irza Hasan

## License
This project was developed as part of a .NET development course assignment.
