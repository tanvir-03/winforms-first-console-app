# WinFormsFirstApp

A modern WinForms application targeting **.NET 8** that demonstrates CRUD operations for Customer and Product data. All data is stored in **MySQL database**. Logs are saved to files for diagnostics.

## Architecture

WinForms UI -> Repository Pattern -> MySQL Database (Customers, Products)
Logging: FileLogger -> data/app.log

## Quick Start

### 1. Create MySQL Database

Execute the SQL script in WinFormsFirstApp/Database/init_mysql.txt using MySQL

### 2. Configure Connection String

Edit WinFormsFirstApp/appsettings.json:

`json
{
  "DatabaseSettings": {
    "Connection": "Server=localhost;Database=wfapp;User=root;Password=your_password;"
  },
  "LogSettings": {
    "LogFilePath": "data/app.log"
  },
  "PaginationSettings": {
    "PageSize": 8,
    "InitialPage": 1
  }
}
`

### 3. Build and Run

`
dotnet restore
dotnet build
dotnet run --project WinFormsFirstApp
`

## Features

✅ MySQL Database Support (all data stored in MySQL)
✅ CRUD Operations (Create, Read, Update, Delete)
✅ Search and Filtering with Pagination
✅ File-based Logging to data/app.log
✅ Configuration via appsettings.json
✅ Environment Variable Overrides
✅ Unit Tests (xUnit + Moq)

## Configuration (appsettings.json)

- DatabaseSettings:Connection - MySQL connection string
- LogSettings:LogFilePath - Log file location
- PaginationSettings:PageSize - Items per page
- PaginationSettings:InitialPage - Starting page

## Troubleshooting

1. If connection fails:
   - Verify MySQL is running
   - Check connection string in appsettings.json
   - Ensure database 'wfapp' exists

2. If tables not found:
   - Run WinFormsFirstApp/Database/init_mysql.txt script

3. Check logs:
   - View data/app.log for operation details and errors

## Requirements

- .NET 8 SDK
- MySQL 5.7 or later
- Visual Studio 2022 or VS Code

---
Target Framework: .NET 8
Database: MySQL 5.7+
