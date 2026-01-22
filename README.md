# Rento - Car Rental Management System

Rento is a web-based car rental management system built with ASP.NET MVC. It provides a platform for managing car inventory, viewing available vehicles, and handling car rental operations.

Features

- Car Management: Full CRUD operations for car inventory
- Car Listing: Browse all available cars in the fleet
- Car Details: View detailed information about each vehicle
- Car Categories: Support for different car types (Normal, Family, Sport)
- Availability Tracking: Track which cars are available for rent
- Responsive Design: Modern, responsive UI built with Bootstrap
- Search & Filter: Filter cars by make, type, and price range

Technology Stack

- Framework: ASP.NET MVC 5.2.7
- .NET Framework: 4.7.2
- Database: SQL Server LocalDB with Entity Framework 6.1.3
- Frontend: Bootstrap 3.4.1, jQuery 3.4.1, jQuery Validation
- Backend: C#
- ORM: Entity Framework Code First

Project Structure

```
Rento/
├── Controllers/          # MVC Controllers
│   ├── CarsController.cs    # Car CRUD operations
│   └── HomeController.cs    # Home page and car listing
├── Models/              # Data Models
│   └── Car.cs              # Car entity model
├── Views/               # Razor Views
│   ├── Cars/               # Car management views
│   ├── Home/               # Home page and car listing views
│   └── Shared/            # Shared layouts
├── Data/                # Data Access Layer
│   └── RentoContext.cs    # Entity Framework DbContext
├── Content/             # CSS Stylesheets
├── Scripts/             # JavaScript files
└── images/              # Car images and assets
```

Car Model

The `Car` model includes the following properties:

- `ID`: Unique identifier
- `Maker`: Car manufacturer (e.g., Audi, BMW, Hyundai)
- `Model`: Car model name
- `Year`: Manufacturing year
- `CType`: Car type enum (Normal, Family, Sport)
- `CImage`: Image path/URL
- `Price`: Rental price per day
- `CAvailable`: Availability status (boolean)

Prerequisites

Before running this application, ensure you have the following installed:

- Visual Studio 2017 or later (or Visual Studio Code with C# extension)
- .NET Framework 4.7.2 or higher
- SQL Server LocalDB (usually comes with Visual Studio)
- IIS Express (included with Visual Studio)

Installation & Setup

1. Clone or download the repository
   ```bash
   git clone <repository-url>
   cd Rento
   ```

2. Restore NuGet Packages
   - Open the solution in Visual Studio
   - Right-click on the solution and select "Restore NuGet Packages"
   - Or run: nuget restore in the Package Manager Console

3. Configure Database Connection
   - The application uses LocalDB by default
   - Connection string is configured in Web.config:
     ```xml
     <connectionStrings>
       <add name="RentoContext" 
            connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RentoDB;Integrated Security=True" 
            providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```

4. Initialize Database
   - Entity Framework will create the database automatically on first run
   - Or use Package Manager Console:
     ```
     Enable-Migrations
     Add-Migration InitialCreate
     Update-Database
     ```

5. Build and Run
   - Press F5 in Visual Studio
   - Or use: Ctrl+F5 to run without debugging
   - The application will open in your default browser at https://localhost:44331/

Usage

Admin Functions (Cars Management)

1. Navigate to /Cars to access the car management interface
2. Create: Click "Create New" to add a new car to the inventory
3. View: Click "Details" to view car information
4. Edit: Click "Edit" to modify car details
5. Delete: Click "Delete" to remove a car from inventory

Customer Functions

1. Home Page: View featured cars and browse the fleet
2. Car List: Navigate to /Home/Car_List to see all available cars
3. Car Details: Click on a car to view detailed information
4. Search: Use the search form on the home page to filter cars

Configuration

Database Configuration

To use a different database server, update the connection string in `Web.config`:

```xml
<connectionStrings>
  <add name="RentoContext" 
       connectionString="Data Source=YOUR_SERVER;Initial Catalog=RentoDB;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

IIS Configuration

The application is configured to run on:
- HTTPS Port: 44331
- HTTP Port: 21954

You can modify these settings in Rento.csproj or through Visual Studio project properties.

Dependencies

Key NuGet packages used in this project:

- EntityFramework 6.1.3
- Microsoft.AspNet.Mvc 5.2.7
- Microsoft.AspNet.WebApi 5.2.7
- Bootstrap 3.4.1
- jQuery 3.4.1
- jQuery.Validation 1.17.0
- Newtonsoft.Json 12.0.2

See packages.config for the complete list of dependencies.

Development

Adding New Features

1. New Model: Add to Models/ folder and update RentoContext.cs
2. New Controller: Add to Controllers/ folder following MVC conventions
3. New View: Add to Views/[ControllerName]/ folder

Database Migrations

When making changes to models:

```powershell
# Enable migrations (if not already enabled)
Enable-Migrations

# Add a new migration
Add-Migration MigrationName

# Update the database
Update-Database
```

Troubleshooting

Database Connection Issues

- Ensure SQL Server LocalDB is installed and running
- Check the connection string in `Web.config`
- Verify database permissions

NuGet Package Issues

- Restore packages: `Update-Package -reinstall`
- Clear NuGet cache if needed

Build Errors

- Ensure all NuGet packages are restored
- Check that .NET Framework 4.7.2 is installed
- Verify all project references are correct

License

This project is provided as-is for educational and development purposes.

Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

Contact

For questions or support, please open an issue in the repository.

---

Note: This is a development project. Ensure proper security measures are implemented before deploying to production.

