# Login & Register API using JWT

A simple ASP.NET Core Web API project that demonstrates user authentication and authorization using JWT (JSON Web Token) and ASP.NET Core Identity.

## Features

- User Registration
- User Login
- JWT Authentication
- ASP.NET Core Identity
- Role-Based Authorization
- Entity Framework Core
- SQL Server
- Swagger API Documentation

## Technologies Used

- ASP.NET Core 10
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Swagger / OpenAPI

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/Auth/Register` | Register a new user |
| POST | `/api/Auth/Login` | Login and get JWT token |

## Getting Started

### Clone the repository

```bash
git clone https://github.com/EmadAdel22/RegisterAndLoginByUseingJwt.git
```

### Navigate to the project

```bash
cd loginRegisterJWT
```

### Update the Connection String

Open `appsettings.json` and update the SQL Server connection string.

### Apply Migrations

```bash
dotnet ef database update
```

### Run the project

```bash
dotnet run
```

### Open Swagger

```
https://localhost:xxxx/swagger
```

## Project Structure

- Controllers
- Models
- DTOs
- Data
- Services
- Authentication
- Entity Framework Core
- JWT Configuration

## Author

**Emad Adel**

GitHub: https://github.com/EmadAdel22
