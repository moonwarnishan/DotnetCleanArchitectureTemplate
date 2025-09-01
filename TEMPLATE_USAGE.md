# Clean Architecture JWT Authentication Template - Complete Usage Guide

## Table of Contents
- [Quick Start](#quick-start)
- [Installation](#installation)
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [API Endpoints](#api-endpoints)
- [Authentication & Authorization](#authentication--authorization)
- [Development Workflow](#development-workflow)
- [Deployment](#deployment)
- [Troubleshooting](#troubleshooting)
- [Advanced Usage](#advanced-usage)

## Quick Start

### 1. Install Template
```bash
# Clone or download the template
git clone <your-repo> my-auth-template

# Install the template
cd my-auth-template
./install-template.sh  # Linux/macOS
# OR
.\install-template.ps1  # Windows
```

### 2. Create New Project
```bash
# Create project from template
dotnet new cleanauth -n MyAwesomeAPI
cd MyAwesomeAPI
```

### 3. Start Development
```bash
# Start database
docker-compose up -d

# Apply migrations
cd src/MyAwesomeAPI.API
dotnet ef database update

# Run the API
dotnet run
```

## Installation

### Prerequisites
- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Docker** - [Install Docker](https://docs.docker.com/get-docker/)
- **Git** - [Install Git](https://git-scm.com/downloads)
- **VS Code/Visual Studio** (optional but recommended)

### Template Installation Methods

#### Method 1: Using Install Scripts (Recommended)
```bash
# Linux/macOS
./install-template.sh

# Windows PowerShell
.\install-template.ps1
```

#### Method 2: Manual Installation
```bash
dotnet new install ./AuthTemplate
```

#### Method 3: From Package (if published)
```bash
dotnet new install CleanAuth.Template
```

### Verify Installation
```bash
dotnet new list | grep cleanauth
```

## Project Structure

```
MyProject/
├── src/
│   ├── MyProject.API/              # 🌐 Web API Layer
│   │   ├── Controllers/            # API Controllers
│   │   ├── Authorization/          # Custom Authorization Attributes
│   │   ├── Middleware/             # Exception Handling, etc.
│   │   └── Program.cs              # Application Entry Point
│   │
│   ├── MyProject.Application/      # 📋 Business Logic Layer
│   │   ├── DTOs/                   # Data Transfer Objects
│   │   ├── Interfaces/             # Service Interfaces
│   │   ├── Common/                 # Shared Models & Settings
│   │   └── Validators/             # Input Validation (Future)
│   │
│   ├── MyProject.Infrastructure/   # 🗄️ Data Access Layer
│   │   ├── Data/                   # DbContext & Configurations
│   │   ├── Services/               # Service Implementations
│   │   ├── Repositories/           # Data Access (Future)
│   │   └── Migrations/             # EF Core Migrations
│   │
│   └── MyProject.Domain/           # 🏗️ Core Domain Layer
│       ├── Entities/               # Domain Entities
│       ├── Interfaces/             # Repository Interfaces
│       ├── Common/                 # Base Classes
│       └── Enums/                  # Domain Enumerations
│
├── docker-compose.yml              # Docker Services
├── Dockerfile                      # API Container
└── README.md                       # Project Documentation
```

### Layer Responsibilities

| Layer | Responsibility | Dependencies |
|-------|---------------|-------------|
| **API** | HTTP endpoints, routing, middleware | Application |
| **Application** | Business logic, DTOs, interfaces | Domain |
| **Infrastructure** | Database, external services, implementations | Application, Domain |
| **Domain** | Entities, business rules, core interfaces | None |

## Configuration

### 1. Database Connection
Update `appsettings.json` in the API project:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=MyProjectDb;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=true;"
  }
}
```

### 2. JWT Settings
Configure JWT authentication:

```json
{
  "JwtSettings": {
    "Secret": "YourVerySecureSecretKeyHere-ChangeInProduction!",
    "Issuer": "MyProjectAPI",
    "Audience": "MyProjectClient",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

### 3. CORS Settings
Update CORS policy in `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .WithOrigins("http://localhost:3000", "https://yourdomain.com")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});
```

### 4. Logging Configuration
Serilog is pre-configured. Customize in `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/log-.txt",
          "rollingInterval": "Day"
        }
      }
    ]
  }
}
```

## Database Setup

### Option 1: Docker (Recommended)
```bash
# Start SQL Server container
docker-compose up -d

# Wait for SQL Server to start (30 seconds)
sleep 30

# Apply migrations
cd src/YourProject.API
dotnet ef database update
```

### Option 2: Local SQL Server
1. Install SQL Server locally
2. Update connection string in `appsettings.json`
3. Run migrations:
```bash
dotnet ef database update
```

### Option 3: Azure SQL Database
1. Create Azure SQL Database
2. Update connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:yourserver.database.windows.net,1433;Initial Catalog=yourdb;Persist Security Info=False;User ID=yourusername;Password=yourpassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

### Database Schema
The template creates these tables automatically:
- `AspNetUsers` - User accounts
- `AspNetRoles` - User roles (Admin, Manager, User)
- `AspNetUserRoles` - User-role assignments
- `Permissions` - System permissions
- `RolePermissions` - Role-permission mappings
- `UserPermissions` - Individual user permissions
- `RefreshTokens` - JWT refresh tokens

## API Endpoints

### Authentication Endpoints

#### 1. Register User
```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "confirmPassword": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00Z"
}

# Response
{
  "message": "Registration successful"
}
```

#### 2. Login
```bash
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}

# Response
{
  "accessToken": "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9...",
  "refreshToken": "abc123def456...",
  "expiresAt": "2024-01-01T15:30:00Z",
  "user": {
    "id": "12345",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "roles": ["User"],
    "permissions": ["Users.Read"]
  }
}
```

#### 3. Get Profile
```bash
GET /api/auth/profile
Authorization: Bearer {accessToken}

# Response
{
  "id": "12345",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00Z",
  "profileImageUrl": null,
  "roles": ["User"],
  "permissions": ["Users.Read"]
}
```

#### 4. Refresh Token
```bash
POST /api/auth/refresh
Content-Type: application/json

{
  "accessToken": "expired_token_here",
  "refreshToken": "valid_refresh_token"
}

# Response - Same as login
```

#### 5. Logout
```bash
POST /api/auth/logout
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "refreshToken": "token_to_revoke"
}

# Response
{
  "message": "Logged out successfully"
}
```

### Testing with curl

#### Complete Authentication Flow
```bash
# 1. Register
curl -X POST "http://localhost:5000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Password123!",
    "confirmPassword": "Password123!",
    "firstName": "Test",
    "lastName": "User"
  }'

# 2. Login
RESPONSE=$(curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Password123!"
  }')

# Extract token
TOKEN=$(echo $RESPONSE | jq -r '.accessToken')

# 3. Access protected endpoint
curl -X GET "http://localhost:5000/api/auth/profile" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json"
```

## Authentication & Authorization

### JWT Token Structure
```
Header: {
  "alg": "HS256",
  "typ": "JWT"
}

Payload: {
  "nameid": "user-id",
  "email": "user@example.com",
  "unique_name": "username",
  "firstName": "John",
  "lastName": "Doe",
  "role": ["User", "Admin"],
  "permission": ["Users.Read", "Users.Create"],
  "nbf": 1234567890,
  "exp": 1234567890,
  "iat": 1234567890,
  "iss": "YourAPI",
  "aud": "YourClient"
}
```

### Authorization Attributes

#### Role-Based Authorization
```csharp
[Authorize(Roles = "Admin")]
public async Task<IActionResult> AdminOnlyEndpoint()
{
    return Ok("Admin access granted");
}

[Authorize(Roles = "Admin,Manager")]
public async Task<IActionResult> ManagerOrAdminEndpoint()
{
    return Ok("Manager or Admin access");
}
```

#### Permission-Based Authorization
```csharp
[RequirePermission("Users.Create")]
public async Task<IActionResult> CreateUser(CreateUserDto dto)
{
    // Only users with "Users.Create" permission can access
    return Ok();
}

[RequirePermission("Reports.Export")]
public async Task<IActionResult> ExportReports()
{
    // Only users with "Reports.Export" permission can access
    return Ok();
}
```

#### Combined Authorization
```csharp
[Authorize(Roles = "Admin")]
[RequirePermission("Users.Delete")]
public async Task<IActionResult> DeleteUser(string id)
{
    // Must be Admin AND have Users.Delete permission
    return Ok();
}
```

### Default Roles & Permissions

#### Roles
| Role | Description | Default Permissions |
|------|-------------|-------------------|
| `Admin` | System Administrator | All permissions |
| `Manager` | Department Manager | Users.Read, Users.Update |
| `User` | Regular User | Users.Read |

#### Permissions
| Module | Permissions | Description |
|--------|-------------|-------------|
| `Users` | Create, Read, Update, Delete | User management |
| `Roles` | Create, Read, Update, Delete | Role management |

### Custom Permissions
Add new permissions in `ApplicationDbContext.cs`:

```csharp
private void SeedData(ModelBuilder builder)
{
    var newPermissions = new[]
    {
        new Permission { 
            Id = Guid.NewGuid(), 
            Name = "Products.Create", 
            Description = "Create products", 
            Module = "Products",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        },
        new Permission { 
            Id = Guid.NewGuid(), 
            Name = "Orders.View", 
            Description = "View orders", 
            Module = "Orders",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        }
    };
    
    builder.Entity<Permission>().HasData(newPermissions);
}
```

## Development Workflow

### 1. Adding New Controllers

```csharp
// src/YourProject.API/Controllers/ProductsController.cs
[ApiController]
[Route("api/[controller]")]
[Authorize] // Require authentication
public class ProductsController : ControllerBase
{
    [HttpGet]
    [RequirePermission("Products.Read")]
    public async Task<IActionResult> GetProducts()
    {
        return Ok(new[] { "Product1", "Product2" });
    }
    
    [HttpPost]
    [RequirePermission("Products.Create")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        // Implementation
        return Ok();
    }
}
```

### 2. Adding New DTOs

```csharp
// src/YourProject.Application/DTOs/Products/CreateProductDto.cs
namespace YourProject.Application.DTOs.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
```

### 3. Adding New Entities

```csharp
// src/YourProject.Domain/Entities/Product.cs
using YourProject.Domain.Common;

namespace YourProject.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual Category Category { get; set; } = null!;
}
```

### 4. Database Migrations

```bash
# Add migration
cd src/YourProject.Infrastructure
dotnet ef migrations add AddProductEntity --startup-project ../YourProject.API

# Apply migration
dotnet ef database update --startup-project ../YourProject.API

# Remove last migration (if needed)
dotnet ef migrations remove --startup-project ../YourProject.API
```

### 5. Adding Services

```csharp
// Interface
// src/YourProject.Application/Interfaces/IProductService.cs
public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetProductsAsync();
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto);
    Task<bool> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
}

// Implementation
// src/YourProject.Infrastructure/Services/ProductService.cs
public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    
    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<ProductResponseDto>> GetProductsAsync()
    {
        return await _context.Products
            .Where(p => p.IsActive)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();
    }
    
    // Other methods...
}

// Register in Program.cs
builder.Services.AddScoped<IProductService, ProductService>();
```

### 6. Environment Configuration

```json
// appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=YourProject_Dev;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=true;"
  },
  "JwtSettings": {
    "Secret": "development-secret-key-change-in-production"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug"
    }
  }
}

// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=YourProject_Prod;User Id=prod-user;Password=prod-password;TrustServerCertificate=false;"
  },
  "JwtSettings": {
    "Secret": "super-secure-production-secret-key-256-bits-long!"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    }
  }
}
```

## Deployment

### Docker Deployment

#### 1. Build Image
```bash
docker build -t your-api:latest .
```

#### 2. Run with Docker Compose
```bash
docker-compose up -d
```

#### 3. Custom Docker Compose for Production
```yaml
version: '3.8'
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourProductionPassword123!
      - MSSQL_PID=Standard
    volumes:
      - sqlserver_data:/var/opt/mssql
    restart: unless-stopped
    
  api:
    image: your-api:latest
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=YourProjectDb;User Id=sa;Password=YourProductionPassword123!;TrustServerCertificate=true;
    ports:
      - "80:80"
      - "443:443"
    depends_on:
      - sqlserver
    restart: unless-stopped
    volumes:
      - ./logs:/app/logs

volumes:
  sqlserver_data:
```

### Azure Deployment

#### 1. Azure Container Registry
```bash
# Build and push
az acr build --registry yourregistry --image your-api:latest .

# Or with Docker
docker build -t yourregistry.azurecr.io/your-api:latest .
docker push yourregistry.azurecr.io/your-api:latest
```

#### 2. Azure Container Apps
```bash
az containerapp create \
  --name your-api \
  --resource-group your-rg \
  --environment your-env \
  --image yourregistry.azurecr.io/your-api:latest \
  --target-port 80 \
  --ingress external \
  --env-vars ConnectionStrings__DefaultConnection=secretref:connectionstring \
  --secrets connectionstring="Server=tcp:yourserver.database.windows.net,1433;Database=yourdb;User ID=youruser;Password=yourpass;"
```

### IIS Deployment

#### 1. Publish Application
```bash
dotnet publish src/YourProject.API -c Release -o ./publish
```

#### 2. Configure IIS
- Create Application Pool (.NET CLR Version: No Managed Code)
- Create Website pointing to publish folder
- Install ASP.NET Core Hosting Bundle

#### 3. Web.config (auto-generated)
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <system.webServer>
    <handlers>
      <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
    </handlers>
    <aspNetCore processPath="dotnet" arguments=".\YourProject.API.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" />
  </system.webServer>
</configuration>
```

## Troubleshooting

### Common Issues

#### 1. Database Connection Issues
```
Error: Cannot connect to SQL Server
```
**Solutions:**
- Verify SQL Server is running: `docker ps`
- Check connection string format
- Ensure firewall allows port 1433
- Wait for SQL Server container to fully start (30+ seconds)

#### 2. Migration Issues
```
Error: No migrations configuration type found
```
**Solutions:**
```bash
# Ensure you're in the correct directory
cd src/YourProject.Infrastructure

# Specify startup project
dotnet ef database update --startup-project ../YourProject.API

# Check if tools are installed
dotnet ef --version
```

#### 3. JWT Token Issues
```
Error: IDX10223: Unable to validate signature
```
**Solutions:**
- Verify JWT secret matches between token generation and validation
- Check token hasn't expired
- Ensure correct algorithm (HS256)

#### 4. Authorization Issues
```
Error: 403 Forbidden
```
**Solutions:**
- Check if user has required role/permission
- Verify JWT token contains correct claims
- Check authorization attribute spelling

#### 5. CORS Issues
```
Error: CORS policy blocked
```
**Solutions:**
```csharp
// Add to Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()  // Use specific origins in production
            .AllowAnyMethod()
            .AllowAnyHeader());
});

app.UseCors("AllowAll");
```

### Debugging Tips

#### 1. Enable Detailed Errors
```json
// appsettings.Development.json
{
  "DetailedErrors": true,
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

#### 2. View SQL Queries
```csharp
// In Program.cs (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    // Log SQL queries
    services.AddLogging(builder => builder
        .AddConsole()
        .AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information));
}
```

#### 3. JWT Token Debugging
Visit [jwt.io](https://jwt.io) to decode and inspect JWT tokens.

### Performance Tips

#### 1. Database
- Add indexes on frequently queried columns
- Use async/await for all database operations
- Implement pagination for large result sets
- Use `AsNoTracking()` for read-only queries

#### 2. API
- Enable response compression
- Implement caching where appropriate
- Use API versioning
- Add health checks

```csharp
// In Program.cs
builder.Services.AddResponseCompression();
builder.Services.AddMemoryCache();
builder.Services.AddHealthChecks()
    .AddDbContext<ApplicationDbContext>();

app.UseResponseCompression();
app.MapHealthChecks("/health");
```

## Advanced Usage

### Custom Authorization Policies

```csharp
// In Program.cs
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
        
    options.AddPolicy("CanManageUsers", policy =>
        policy.RequireClaim("permission", "Users.Create", "Users.Update", "Users.Delete"));
        
    options.AddPolicy("SeniorStaff", policy =>
        policy.RequireAssertion(context =>
            context.User.IsInRole("Admin") || 
            context.User.IsInRole("Manager")));
});

// Usage in controllers
[Authorize(Policy = "CanManageUsers")]
public async Task<IActionResult> ManageUsers()
{
    return Ok();
}
```

### Custom Middleware

```csharp
// Custom Request Logging Middleware
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("Request: {Method} {Path}", 
            context.Request.Method, 
            context.Request.Path);

        await _next(context);

        _logger.LogInformation("Response: {StatusCode}", 
            context.Response.StatusCode);
    }
}

// Register in Program.cs
app.UseMiddleware<RequestLoggingMiddleware>();
```

### Background Services

```csharp
// Token Cleanup Service
public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;

    public TokenCleanupService(IServiceProvider serviceProvider, ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var expiredTokens = await context.RefreshTokens
                    .Where(t => t.ExpiresAt < DateTimeOffset.UtcNow)
                    .ToListAsync(stoppingToken);

                if (expiredTokens.Any())
                {
                    context.RefreshTokens.RemoveRange(expiredTokens);
                    await context.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("Cleaned up {Count} expired tokens", expiredTokens.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token cleanup");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}

// Register in Program.cs
builder.Services.AddHostedService<TokenCleanupService>();
```

### API Versioning

```csharp
// Install: Microsoft.AspNetCore.Mvc.Versioning
builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("version"),
        new HeaderApiVersionReader("X-Version"),
        new MediaTypeApiVersionReader("ver"));
});

// Versioned Controller
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsV1Controller : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok("Version 1.0 Products");
    }
}

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsV2Controller : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok("Version 2.0 Products with new features");
    }
}
```

### Integration Testing

```csharp
// Tests/IntegrationTests/AuthControllerTests.cs
public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AuthControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Register_ValidUser_ReturnsSuccess()
    {
        // Arrange
        var request = new
        {
            Email = "test@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        // Arrange
        await RegisterTestUser();
        var request = new { Email = "test@example.com", Password = "Password123!" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<LoginResponse>(content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result.AccessToken);
    }
}
```

---

## Need Help?

### Community Support
- **GitHub Issues**: Report bugs and feature requests
- **Documentation**: Check the README.md in your generated project
- **Stack Overflow**: Tag your questions with `clean-architecture` and `.net-core`

### Professional Support
For production deployments or custom modifications, consider professional .NET consulting services.

---

**Happy coding! 🚀**

*This template provides a solid foundation for building scalable, maintainable APIs with Clean Architecture principles.*