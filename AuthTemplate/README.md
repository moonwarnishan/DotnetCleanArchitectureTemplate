# 🚀 Clean Architecture with JWT Authentication Template

A production-ready .NET 8.0 Web API template implementing Clean Architecture with JWT authentication, Identity, and comprehensive authorization system.

## ✨ Features

- 🏗️ **Clean Architecture** - Domain, Application, Infrastructure, and API layers
- 🔐 **JWT Authentication** - Bearer token authentication with refresh tokens
- 👥 **ASP.NET Core Identity** - Custom user and role entities with DateTimeOffset support
- 🛡️ **Permission-Based Authorization** - Granular access control with role and permission system
- 🗄️ **Entity Framework Core** - SQL Server with automatic migrations
- 📊 **Structured Logging** - Serilog with console and file outputs
- 🐳 **Docker Support** - Complete containerization with SQL Server
- 📚 **OpenAPI/Swagger** - Auto-generated API documentation
- 🔧 **Production Ready** - Error handling, validation, and security best practices

## 📋 Prerequisites

- **.NET 8.0 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Docker Desktop** - [Install Docker](https://docs.docker.com/get-docker/)
- **Git** - For cloning and version control

## 🚦 Quick Start

### 1️⃣ Install Template
```bash
# Clone the template repository
git clone <your-repo-url>
cd clean-auth-template

# Install template using the install script
./install-template.sh      # Linux/macOS
# OR
.\install-template.ps1     # Windows PowerShell
```

### 2️⃣ Create Your Project
```bash
# Create new project from template
dotnet new cleanauth -n MyAwesomeAPI

# Navigate to your new project
cd MyAwesomeAPI
```

### 3️⃣ Start Development
```bash
# Start SQL Server with Docker
docker-compose up -d

# Apply database migrations
cd src/MyAwesomeAPI.API
dotnet ef database update

# Run the API
dotnet run --urls="http://localhost:5000"
```

### 4️⃣ Test Your API
```bash
# Register a new user
curl -X POST "http://localhost:5000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "Admin123!@#",
    "confirmPassword": "Admin123!@#",
    "firstName": "Admin",
    "lastName": "User"
  }'

# Login and get JWT token
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@test.com",
    "password": "Admin123!@#"
  }'
```

## 📖 Complete Documentation

For detailed usage instructions, deployment guides, and advanced features, see:
**[📚 COMPLETE USAGE GUIDE](../TEMPLATE_USAGE.md)**

The complete guide includes:
- 🔧 Detailed installation methods
- 🏗️ Project structure explanation  
- ⚙️ Configuration options
- 🗄️ Database setup (Docker, Local, Azure)
- 🔌 All API endpoints with examples
- 🛡️ Authentication & authorization guide
- 🔄 Development workflow
- 🚀 Deployment instructions (Docker, Azure, IIS)
- 🐛 Troubleshooting guide
- 🎯 Advanced usage patterns

### Database Setup

#### Option 1: Using Docker
```bash
docker-compose up -d
```

#### Option 2: Using Local SQL Server
Update the connection string in `appsettings.json`

### Run Migrations
```bash
cd src/CleanAuth.API
dotnet ef database update
```

### Run the Application
```bash
dotnet run
```

Navigate to `https://localhost:5001/swagger` to view the API documentation.

## Project Structure

```
CleanAuth/
├── src/
│   ├── CleanAuth.Domain/          # Core entities and interfaces
│   ├── CleanAuth.Application/     # Business logic and DTOs
│   ├── CleanAuth.Infrastructure/  # Data access and external services
│   └── CleanAuth.API/            # Web API and controllers
├── docker-compose.yml
└── Dockerfile
```

## Authentication Endpoints

- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and receive JWT tokens
- `POST /api/auth/refresh` - Refresh access token
- `POST /api/auth/logout` - Logout and revoke refresh token
- `GET /api/auth/profile` - Get current user profile

## Authorization

### Using Permission-Based Authorization
```csharp
[RequirePermission("Users.Create")]
public async Task<IActionResult> CreateUser(CreateUserDto dto)
{
    // Action implementation
}
```

### Using Role-Based Authorization
```csharp
[Authorize(Roles = "Admin,Manager")]
public async Task<IActionResult> AdminAction()
{
    // Action implementation
}
```

## Default Seed Data

The template includes pre-configured seed data that will be created when you run migrations:

### Default Roles
| Role | Description | Permission Level |
|------|-------------|------------------|
| **Admin** | System Administrator | Full access to all modules |
| **Manager** | System Manager | Limited administrative access |
| **User** | Regular User | Basic read-only access |

### Default Permissions
The system uses a module-based permission structure with the format: `Module.Action`

#### Users Module Permissions
- `Users.Create` - Create new users
- `Users.Read` - View user information
- `Users.Update` - Modify user details
- `Users.Delete` - Remove users from system

#### Roles Module Permissions
- `Roles.Create` - Create new roles
- `Roles.Read` - View role information
- `Roles.Update` - Modify role details
- `Roles.Delete` - Remove roles from system

### Default Role-Permission Assignments
| Role | Assigned Permissions |
|------|---------------------|
| **Admin** | All permissions (Users.*, Roles.*) |
| **Manager** | Users.Read, Users.Update |
| **User** | Users.Read |

### Important Notes
- **No default users are created** for security reasons
- You must register the first admin user via `/api/auth/register` endpoint
- After registration, manually assign the Admin role to the user in the database
- All datetime fields use DateTimeOffset for proper timezone handling

## Configuration

### JWT Settings (appsettings.json)
```json
{
  "JwtSettings": {
    "Secret": "YourSecretKey",
    "Issuer": "YourIssuer",
    "Audience": "YourAudience",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

## Security Features

- Password complexity requirements
- Account lockout after failed attempts
- Token expiration and refresh mechanism
- Permission-based fine-grained access control
- Secure token storage recommendations
- CORS configuration for frontend integration

## License

MIT