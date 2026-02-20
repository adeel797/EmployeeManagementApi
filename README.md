# 🚀 Employee Management API

A professional, high-performance RESTful API built with **ASP.NET Core 10.0**, following **Clean Architecture** and **Repository Pattern** principles. This project manages employees and departments with a robust database backend.

---

## 📂 Project Architecture

The project is structured according to **Clean Architecture** principles to ensure scalability, maintainability, and testability.

### Folder Structure
```text
EmployeeManagementApi/
├── Controllers/         # API Endpoints (Handling HTTP requests)
├── Data/                # Database Context (EF Core configurations)
├── Dtos/                # Data Transfer Objects (Request/Response models)
│   ├── EmployeeDtos/
│   └── DepartmentDtos/
├── Models/              # Database Entities
├── Repository/          # Data Access Layer (Implementing IRepository)
│   └── Interface/       # Repository Contracts
├── Services/            # Business Logic Layer
│   └── Interface/       # Service Contracts
├── Properties/          # Launch Settings & Configuration
├── Program.cs           # Application Entry Point & Dependency Injection
└── appsettings.json     # Configuration (Connection Strings, etc.)
```

---

## 🛠️ Tech Stack

- **Framework:** .NET 10.0 (Latest)
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core (EF Core)
- **Documentation:** Scalar API Reference (Modern Swagger alternative)
- **Architecture:** Repository Pattern + Service Layer

---

## ✨ Features

- ✅ **Department Management:** Full CRUD operations for departments.
- ✅ **Employee Management:** Complete lifecycle management of employees linked to departments.
- ✅ **Clean Separation:** Decoupled business logic from data access.
- ✅ **Modern UI Docs:** Interactive API documentation using Scalar.
- ✅ **Dependency Injection:** Loosely coupled components for better testing.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer Edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) or [VS Code](https://code.visualstudio.com/)

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/adeel797/EmployeeManagementApi.git
   cd EmployeeManagementApi
   ```

2. **Update Connection String:**
   Open `EmployeeManagementApi/appsettings.json` and update the `DefaultConnection` to match your SQL Server instance:
   ```json
   "DefaultConnection": "Server=YOUR_SERVER;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

3. **Apply Migrations:**
   Run the following command in the terminal to create the database:
   ```bash
   dotnet ef database update
   ```

4. **Run the Application:**
   ```bash
   dotnet run --project EmployeeManagementApi
   ```

---

## 📖 API Documentation

Once the application is running, you can access the interactive API documentation at:

- **Scalar UI:** `https://localhost:5001/scalar/v1` (or `http://localhost:5000/scalar/v1`)
- **OpenAPI JSON:** `https://localhost:5001/openapi/v1.json`

---

## 🤝 Contributing

1. Fork the project.
2. Create your feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

---

## 📄 License

Distributed under the MIT License. See `LICENSE` for more information.

---
Created with ❤️ by [Adeel Ahmed](https://github.com/adeel797)
