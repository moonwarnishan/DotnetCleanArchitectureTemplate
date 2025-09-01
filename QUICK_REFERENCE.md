# 🚀 Quick Reference Guide

## Template Installation
```bash
# Install template
./install-template.sh

# Create project
dotnet new cleanauth -n MyProject
cd MyProject
```

## Development Setup
```bash
# Start database
docker-compose up -d

# Apply migrations
cd src/MyProject.API
dotnet ef database update

# Run API
dotnet run
```

## Common Commands

### Database Operations
```bash
# Add migration
dotnet ef migrations add MigrationName --startup-project ../MyProject.API

# Update database
dotnet ef database update --startup-project ../MyProject.API

# Remove last migration
dotnet ef migrations remove --startup-project ../MyProject.API
```

### Docker Operations
```bash
# Start all services
docker-compose up -d

# Start only database
docker-compose up -d sqlserver

# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Reset database
docker-compose down -v
```

## API Endpoints Quick Test

### Register User
```bash
curl -X POST "http://localhost:5000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Password123!","confirmPassword":"Password123!","firstName":"Test","lastName":"User"}'
```

### Login
```bash
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Password123!"}'
```

### Get Profile (with token)
```bash
curl -X GET "http://localhost:5000/api/auth/profile" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Default Roles & Permissions

| Role | Permissions |
|------|-------------|
| **Admin** | All permissions |
| **Manager** | Users.Read, Users.Update |
| **User** | Users.Read |

## Authorization Examples

### Role-Based
```csharp
[Authorize(Roles = "Admin")]
[Authorize(Roles = "Admin,Manager")]
```

### Permission-Based
```csharp
[RequirePermission("Users.Create")]
[RequirePermission("Products.Delete")]
```

## Project Structure
```
src/
├── MyProject.API/           # Controllers, Middleware
├── MyProject.Application/   # DTOs, Interfaces
├── MyProject.Infrastructure/ # Database, Services
└── MyProject.Domain/        # Entities, Core Logic
```

## Configuration Files

### Connection String
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=MyDb;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=true;"
  }
}
```

### JWT Settings
```json
{
  "JwtSettings": {
    "Secret": "YourSecretKey256BitsLong!",
    "Issuer": "MyAPI",
    "Audience": "MyClient",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

## Troubleshooting

### Port Already in Use
```bash
# Change port
dotnet run --urls="http://localhost:5555"
```

### Database Connection Failed
```bash
# Check SQL Server container
docker ps
docker logs cleanauth_sqlserver

# Restart database
docker-compose restart sqlserver
```

### Migration Issues
```bash
# From Infrastructure directory
cd src/MyProject.Infrastructure
dotnet ef database update --startup-project ../MyProject.API
```

## Development Workflow

1. **Create Feature Branch**
   ```bash
   git checkout -b feature/user-management
   ```

2. **Add New Entity**
   - Create entity in `Domain/Entities/`
   - Update `ApplicationDbContext`
   - Add migration
   - Apply migration

3. **Add Controller**
   - Create controller in `API/Controllers/`
   - Add DTOs in `Application/DTOs/`
   - Add service interface and implementation

4. **Test**
   ```bash
   # Build and test
   dotnet build
   dotnet test # if you have tests
   ```

## Deployment

### Docker Build
```bash
docker build -t myproject-api:latest .
```

### Publish for Production
```bash
dotnet publish src/MyProject.API -c Release -o ./publish
```

---

📚 **For complete documentation**: [TEMPLATE_USAGE.md](./TEMPLATE_USAGE.md)