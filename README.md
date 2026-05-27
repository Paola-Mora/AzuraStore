# Azura 🛍️

A modern full-stack e-commerce platform for clothing retail, built with .NET 8 and clean architecture principles.

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-blue)
![Architecture](https://img.shields.io/badge/Architecture-Clean-green)

## 🌟 Features

- **Complete Shopping Flow**: Product catalog, shopping cart, order management
- **JWT Authentication**: Secure token-based authorization
- **Role-Based Access**: Multi-user role system (Admin, Customer, etc.)
- **Real-time Inventory**: Stock management across products
- **Order Tracking**: Full order lifecycle (pending → confirmed → delivered)
- **API Documentation**: Swagger UI for easy integration
- **Clean Architecture**: Separated layers for maintainability

## 🏗️ Architecture

Azura follows Clean Architecture with clear separation of concerns:

```
┌─────────────────────────────────────────────────┐
│                   API Layer                      │
│         Controllers, Middleware, Routing         │
└──────────────────┬──────────────────────────────┘
                   │
┌──────────────────▼──────────────────────────────┐
│                  Flujo Layer                     │
│         Business Logic, Orchestration            │
└──────────┬───────────────────────┬──────────────┘
           │                       │
┌──────────▼──────┐       ┌────────▼────────┐
│   Reglas Layer  │       │    DA Layer     │
│   Validation    │       │  Data Access    │
│   Business Rules│       │  (Dapper + SP)  │
└─────────────────┘       └─────────┬────────┘
                                    │
                        ┌───────────▼───────────┐
                        │  SQL Server Database  │
                        │  Stored Procedures   │
                        └───────────────────────┘
```

## 📁 Project Structure

```
Azura.API/
├── API/              # REST API with ASP.NET Core
├── Abstracciones/    # Interfaces & DTOs
├── DA/               # Data Access (Dapper)
├── Flujo/            # Business Logic
├── Reglas/           # Validation Rules
├── BD/               # Database Project (SQL)
└── Servicios/        # External Services

Azura.Web/
└── Web/              # MVC Frontend

Seguridad/
└── MiddlewareAutorizacion/  # Custom Auth Middleware
```

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server 2019+
- Visual Studio 2022 or VS Code

### Setup Database

1. Open `Azura.API/BD/BD.sqlproj` in Visual Studio
2. Deploy to your local SQL Server instance
3. Update connection strings in `API/appsettings.json`

### Run the API

```bash
cd Azura.API/API
dotnet restore
dotnet run
```

API will be available at `https://localhost:7045`

Access Swagger UI: `https://localhost:7045/swagger`

## 🔐 Authentication

Azura uses JWT Bearer authentication. Configure in `appsettings.json`:

```json
{
  "Token": {
    "key": "your-secret-key",
    "Issuer": "localhost",
    "Audience": "localhost",
    "Expires": "120"
  }
}
```

## 📊 API Endpoints

| Resource | Endpoints |
|----------|-----------|
| Products | GET, POST, PUT, DELETE |
| Users | GET, POST, PUT, DELETE |
| Orders | GET, POST, PUT, DELETE |
| Cart | GET, POST, PUT, DELETE |
| Auth | POST /login |

See `/swagger` for full API documentation.

## 🛠️ Tech Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 8 |
| ORM | Dapper |
| Database | SQL Server 2019 |
| Auth | JWT Bearer |
| Docs | Swagger/OpenAPI |
| Frontend | ASP.NET MVC |
| Validation | Data Annotations + Custom Rules |

## 📝 Database Schema

- **Users**: Customer and admin accounts
- **Products**: Clothing inventory
- **ProductTypes**: Categories (T-shirts, Pants, etc.)
- **Cart**: Shopping cart items per user
- **Orders**: Purchase orders
- **OrderDetails**: Items per order
- **OrderStates**: Order lifecycle (Pending, Confirmed, Delivered, Cancelled)

## 🧪 Development

```bash
# Build all projects
dotnet build

# Run tests
dotnet test

# Format code
dotnet format
```

## 🤝 Contributing

This project is part of a learning initiative. Feel free to submit issues and pull requests.

## 📄 License

This project is for educational purposes.

---

Built with ❤️ using .NET 8