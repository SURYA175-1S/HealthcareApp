# HealthcareApp – Product & Component Management System

**A WPF Desktop Application for Medical Device Product and Component Management**



## 1. Project Overview

HealthcareApp is a desktop-based Product and Component Management System developed using C#, WPF, .NET 8, and SQL Server.

The application is designed around a medical device manufacturing scenario where products consist of multiple components. It provides a centralized interface to manage product information, maintain component details, validate user input, and calculate component costs.

The application follows the **Model–View–ViewModel (MVVM)** architectural pattern to maintain separation of concerns and improve code organization.

## 2. Key Features

### Product Management

- Create, view, update, and delete products.
- Search products using product code or product name.
- Filter products by Active and Inactive status.
- Validate required fields and maximum input lengths.
- Prevent duplicate product codes.

### Component Management

- Add, view, update, and delete components.
- Associate components with their respective products.
- Validate component names, quantities, and unit costs.
- Display confirmation before deleting components.

### Cost Management

- Calculate individual component cost using:

  `Component Total Cost = Quantity × Unit Cost`

- Calculate the total component cost associated with each product.

- Automatically update totals after component operations.

### Additional Capabilities

- Automatic database refresh at two-minute intervals.
- Resource-based UI localization with language switching.
- Centralized application logging.
- Exception handling and user notifications.
- Delegate and event-based communication.

## 3. Technology Stack

| Category             | Technology                            |
| -------------------- | ------------------------------------- |
| Programming Language | C#                                    |
| Framework            | .NET 8                                |
| Desktop UI           | Windows Presentation Foundation (WPF) |
| i create             | MVVM                                  |
| Database             | Microsoft SQL Server 2022             |
| ORM                  | Entity Framework Core                 |
| Query Operations     | LINQ                                  |
| IDE                  | Visual Studio 2022                    |
| Database Management  | SQL Server Management Studio          |

## 4. Application Architecture

The application follows the MVVM pattern with repository and service layers.

### Architecture Responsibilities

| Layer        | Responsibility                                                      |
| ------------ | ------------------------------------------------------------------- |
| Models       | Represents product and component entities.                          |
| Views        | Provides the WPF user interface using XAML.                         |
| ViewModels   | Handles presentation logic, commands, validation, and data binding. |
| Repositories | Encapsulates database operations.                                   |
| Services     | Handles logging, localization, and notifications.                   |
| Commands     | Implements reusable command handling through RelayCommand.          |

### Application Flow

```text
          WPF Views (XAML)
                 |
                 v
          ViewModels
                 |
          Commands / Binding
                 |
                 v
           Repositories
                 |
                 
          Entity Framework Core
                 |
                 v
          SQL Server Database
```

## 5. Database Design

**Database:** `PerfintDB`

The database contains two main tables.

### Products

| Column      | Data Type     | Description           |
| ----------- | ------------- | --------------------- |
| ProductId   | INT           | Primary key, identity |
| ProductCode | NVARCHAR(50)  | Unique product code   |
| ProductName | NVARCHAR(100) | Product name          |
| Description | NVARCHAR(250) | Optional description  |
| IsActive    | BIT           | Product status        |
| CreatedAt   | DATETIME2     | Creation timestamp    |

### Components

| Column        | Data Type     | Description                      |
| ------------- | ------------- | -------------------------------- |
| ComponentId   | INT           | Primary key, identity            |
| ProductId     | INT           | Foreign key referencing Products |
| ComponentName | NVARCHAR(100) | Component name                   |
| Quantity      | INT           | Component quantity               |
| UnitCost      | DECIMAL(18,2) | Cost per unit                    |

### Relationship

One product can contain multiple components.

```text
Products
--------
ProductId (PK)
ProductCode
ProductName
Description
IsActive
CreatedAt
     |
     | 1
     |
     | N
Components
----------
ComponentId (PK)
ProductId (FK)
ComponentName
Quantity
UnitCost
```

### Database Constraints

- ProductCode must be unique.
- Product name and product code are required.
- Component quantity must be greater than zero.
- Component unit cost cannot be negative.
- Components reference an existing product.
- Product deletion is restricted when dependent components exist.

## 6. Project Structure

```text
HealthcareApp/
│
├── Commands/
│   └── RelayCommand.cs
│
├── Models/
│   ├── Product.cs
│   └── Component.cs
│
├── Views/
│   └── MainWindow.xaml
│
├── ViewModels/
│   ├── ProductViewModel.cs
│   └── ComponentViewModel.cs
│
├── Repositories/
│   ├── ProductRepository.cs
│   └── ComponentRepository.cs
│
├── Services/
│   ├── LoggerService.cs
│   ├── LanguageService.cs
│   └── NotificationService.cs
│
├── Resources/
│   └── Localization resource files
│
├── PerfintDB.sql
├── SampleData.sql
└── README.md
```

*The structure above is illustrative. Update the folder and file names to match the actual Visual Studio solution before submission.*

## 7. Prerequisites

Ensure the following are installed:

- Windows 10 or Windows 11.
- Visual Studio 2022.
- .NET 8 SDK.
- Microsoft SQL Server 2022.
- SQL Server Management Studio.

## 8. Installation and Setup

### Step 1 – Clone the Repository

```bash
git clone https://github.com/SURYA175-1S/HealthcareApp.git
```

### Step 2 – Open the Solution

Open the `.sln` file in Visual Studio 2022.

### Step 3 – Create the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `PerfintDB.sql`.
4. Execute the script to create the database and tables.

### Step 4 – Insert Sample Data

1. Open `SampleData.sql` in SSMS.
2. Execute the script to insert the sample records.

### Step 5 – Configure the Database Connection

Verify the connection string in the application's existing configuration or DbContext setup.

Ensure the SQL Server instance name and authentication settings match your local environment.

Do not commit passwords or sensitive connection information to GitHub.

### Step 6 – Build and Run

1. Restore NuGet packages.
2. Build the solution.
3. Run the WPF application.

## 9. Testing and Validation

The following functional scenarios have been exercised during development. Record the final result of each test before submission.

| Test Area    | Test Scenario                     | Expected Result                                           |
| ------------ | --------------------------------- | --------------------------------------------------------- |
| Product      | Add a valid product               | Product is saved                                          |
| Product      | Duplicate product code            | Validation prevents duplicate                             |
| Product      | Search by product code            | Matching product is displayed                             |
| Product      | Active/Inactive filtering         | Matching products are displayed                           |
| Product      | Update product                    | Changes are saved                                         |
| Product      | Delete product                    | Product is deleted when permitted                         |
| Component    | Add a valid component             | Component is saved                                        |
| Component    | Empty component name              | Validation message is displayed                           |
| Component    | Quantity and unit cost validation | Invalid values are rejected                               |
| Component    | Delete confirmation – No          | Component remains                                         |
| Component    | Delete confirmation – Yes         | Component is deleted                                      |
| Cost         | Calculate component cost          | Quantity × Unit Cost                                      |
| Cost         | Calculate product total           | Component costs are summed                                |
| Refresh      | Modify database data externally   | Application refreshes within its two-minute refresh cycle |
| Localization | Switch application language       | Localized UI text is displayed                            |

### Cost Calculation Example

| Component         | Quantity | Unit Cost |        Total |
| ----------------- | -------: | --------: | -----------: |
| Sensor            |        2 |    500.00 |     1,000.00 |
| Display           |        1 |  1,000.00 |     1,000.00 |
| **Product Total** |          |           | **2,000.00** |

## 10. Logging and Exception Handling

The application uses a centralized logging service to support troubleshooting and debugging.

Logging levels include:

- INFO – Records important application operations.
- WARNING – Records validation and warning conditions.
- ERROR – Records exceptions and application errors.

Log files are appended to the application's `Logs` directory.

## 11. Localization

The application uses resource files to maintain localized UI labels and messages.

A language selection mechanism allows users to switch between the supported languages.

## 12. Delegates and Events

The application demonstrates delegate and event-based communication through `NotificationService`.

The notification event communicates operation messages to the main application window. Event subscriptions are removed when the window closes.

## 13. Future Enhancements

- User authentication and role-based access control.
- Export product and component reports.
- Advanced dashboard and analytics.
- Automated unit and integration test coverage.

## 14. Author

**Developed as part of the Intern Software Programming Assessment.**

**Project:** Product and Component Management Application
**Domain:** Medical Device Product Management
**Repository:** [HealthcareApp](https://github.com/SURYA175-1S/HealthcareApp)

---

*This project demonstrates desktop application development, database integration, MVVM architecture, validation, and maintainable software design using the .NET ecosystem.*
