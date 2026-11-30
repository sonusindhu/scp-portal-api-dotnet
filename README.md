# SCP Portal API

A .NET 10 Web API for the SCP Portal authentication system, built with Clean Architecture principles.

## Overview

This API provides authentication services (signup, login) with JWT-based token authentication, password hashing via ASP.NET Core Identity, and PostgreSQL data persistence using Entity Framework Core.

## Architecture

The solution follows **Clean Architecture** with four layers:

```
src/
├── ScpPortal.Api           # Presentation layer - Controllers, middleware, DI setup
├── ScpPortal.Application   # Application layer - Services, DTOs, Interfaces
├── ScpPortal.Infrastructure # Infrastructure layer - EF Core, Repositories, Security implementations
└── ScpPortal.Domain        # Domain layer - Entities, business logic
```

### Layer Responsibilities

| Layer | Responsibilities |
|-------|------------------|
| **Domain** | Core entities (`User`), domain logic, no external dependencies |
| **Application** | Use cases (`AuthService`), DTOs, repository & security interfaces |
| **Infrastructure** | EF Core `DbContext`, `UserRepository`, `JwtTokenGenerator`, `IdentityPasswordHasher`, migrations |
| **API** | Controllers (`AuthController`), middleware pipeline, OpenAPI/Scalar docs, DI composition |

## Tech Stack

- **.NET 10** (Target Framework)
- **ASP.NET Core** - Web API framework
- **Entity Framework Core 10** - ORM with PostgreSQL provider
- **ASP.NET Core Identity** - Password hashing
- **JWT Bearer** - Token authentication (`System.IdentityModel.Tokens.Jwt`)
- **Scalar** - OpenAPI documentation UI
- **PostgreSQL 17** - Database (via Docker)
- **Docker Compose** - Local development environment

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/) (for PostgreSQL)
- Optional: [PostgreSQL client](https://www.postgresql.org/download/) for direct DB access

### Configuration

1. Copy `appsettings.Development.json` from the example or create your own:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=scp_portal;Username=scp_admin;Password=local_dev_password"
  },
  "Jwt": {
    "Secret": "your-super-secret-key-at-least-32-characters-long",
    "ExpirationDays": 30
  }
}
```

**Important**: The JWT secret must be at least 32 bytes (UTF-8). Generate one with:
```bash
openssl rand -base64 32
```

2. Set the connection string via User Secrets (recommended for development):
```bash
cd src/ScpPortal.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=scp_portal;Username=scp_admin;Password=local_dev_password"
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 32)"
dotnet user-secrets set "Jwt:ExpirationDays" "30"
```

### Running with Docker (Recommended)

Start PostgreSQL:
```bash
docker compose up -d
```

This starts PostgreSQL on port **5433** with:
- Database: `scp_portal`
- User: `scp_admin`
- Password: `local_dev_password`

Apply migrations:
```bash
cd src/ScpPortal.Api
dotnet ef database update --project ../ScpPortal.Infrastructure --startup-project .
```

Run the API:
```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7xxx` (check launchSettings.json)
- **HTTP**: `http://localhost:5xxx`
- **Scalar UI**: `https://localhost:7xxx/scalar/v1` (development only)

### Running without Docker

1. Install PostgreSQL locally
2. Create the database and user matching your connection string
3. Apply migrations and run as above

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/auth/signup` | Register a new user |
| `POST` | `/api/auth/login` | Authenticate and receive JWT |

#### Signup Request
```json
POST /api/auth/signup
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "securePassword123",
  "firstName": "John",
  "lastName": "Doe"
}
```

#### Signup Response (201 Created)
```json
{
  "status": true,
  "message": "User has been successfully created.",
  "data": {
    "id": 1,
    "email": "user@example.com",
    "fullName": "John Doe"
  }
}
```

#### Login Request
```json
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "securePassword123"
}
```

#### Login Response (200 OK)
```json
{
  "status": true,
  "message": "User logged in successfully.",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "fullName": "John Doe"
  }
}
```

#### Error Responses

| Status | Scenario |
|--------|----------|
| `400` | Invalid request body |
| `401` | Invalid email/password |
| `409` | Email already exists (signup) |

### Using the JWT Token

Include the token in the Authorization header for protected endpoints:
```
Authorization: Bearer <your-jwt-token>
```

The token contains a single claim: `id` (user's integer ID).

## Project Structure

```
src/
├── ScpPortal.Api/
│   ├── Controllers/
│   │   └── AuthController.cs       # Auth endpoints
│   ├── Properties/
│   │   └── launchSettings.json     # Debug profiles
│   ├── appsettings.json            # Base config (no secrets)
│   ├── appsettings.Development.json # Local overrides (gitignored)
│   ├── Program.cs                  # App entry point, DI, middleware
│   └── ScpPortal.Api.csproj
│
├── ScpPortal.Application/
│   ├── DTOs/Auth/
│   │   ├── LoginRequest.cs
│   │   ├── LoginResult.cs
│   │   ├── SignupRequest.cs
│   │   ├── SignupResponse.cs
│   │   └── SignupResult.cs
│   ├── Interfaces/
│   │   ├── Repositories/
│   │   │   └── IUserRepository.cs
│   │   └── Security/
│   │       ├── IJwtTokenGenerator.cs
│   │       ├── IUserPasswordHasher.cs
│   │       └── PasswordVerificationStatus.cs
│   ├── Services/
│   │   └── AuthService.cs          # Business logic
│   ├── DependencyInjection.cs      # DI registration
│   └── ScpPortal.Application.csproj
│
├── ScpPortal.Infrastructure/
│   ├── Persistence/
│   │   ├── Configurations/
│   │   │   └── UserConfiguration.cs
│   │   ├── Migrations/             # EF Core migrations
│   │   ├── Repositories/
│   │   │   └── UserRepository.cs
│   │   └── ScpPortalDbContext.cs
│   ├── Security/
│   │   ├── IdentityPasswordHasher.cs
│   │   ├── JwtSettings.cs
│   │   └── JwtTokenGenerator.cs
│   ├── DependencyInjection.cs      # DI registration
│   └── ScpPortal.Infrastructure.csproj
│
└── ScpPortal.Domain/
    ├── Entities/
    │   └── User.cs                 # Domain entity
    └── ScpPortal.Domain.csproj
```

## Database Migrations

Create a new migration:
```bash
cd src/ScpPortal.Api
dotnet ef migrations add MigrationName \
  --project ../ScpPortal.Infrastructure \
  --startup-project . \
  --output-dir Persistence/Migrations
```

Apply migrations:
```bash
dotnet ef database update \
  --project ../ScpPortal.Infrastructure \
  --startup-project .
```

## Security Considerations

- **Password Hashing**: Uses ASP.NET Core Identity's `IPasswordHasher<User>` (PBKDF2 with HMAC-SHA256, automatic rehash on algorithm upgrades)
- **JWT**: HS256 signing, 30-day expiry (configurable), `id` claim for user identification
- **Secret Management**: JWT secret and connection strings via User Secrets / environment variables (never commit to source control)
- **Token Validation**: Validates signature, lifetime; issuer/audience validation disabled for simplicity (enable in production)

## Development

### Useful Commands

```bash
# Build solution
dotnet build ScpPortal.slnx

# Run tests (when added)
dotnet test

# Format code
dotnet format

# List EF Core migrations
dotnet ef migrations list --project ../ScpPortal.Infrastructure --startup-project .
```

### Adding New Features

1. **Domain**: Add entity in `ScpPortal.Domain/Entities/`
2. **Application**: Define interface in `Interfaces/`, implement service in `Services/`, add DTOs in `DTOs/`
3. **Infrastructure**: Implement repository in `Persistence/Repositories/`, add EF config in `Persistence/Configurations/`, register in `DependencyInjection.cs`
4. **API**: Add controller in `Controllers/`, register services in `Program.cs`

## License

Internal project - SCP Portal team.