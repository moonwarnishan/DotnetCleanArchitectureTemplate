# 🚀 Clean Architecture JWT Authentication Template

A comprehensive, production-ready .NET 8.0 Web API template implementing Clean Architecture principles with JWT authentication, ASP.NET Core Identity, and advanced authorization system.

## 🌟 What You Get

This template provides a **complete foundation** for building modern, scalable APIs with:

- ✅ **Fully tested and working** authentication system
- ✅ **Production-ready** security features
- ✅ **Clean Architecture** with proper separation of concerns  
- ✅ **Complete documentation** and usage guides
- ✅ **Docker support** for development and deployment
- ✅ **Best practices** implementation

## 📦 Template Contents

```
clean-auth-template/
├── 📁 AuthTemplate/              # The actual .NET template
│   ├── 🏗️ src/                   # Clean Architecture layers
│   ├── 🐳 docker-compose.yml     # Development environment
│   ├── 🔧 .template.config/      # Template configuration
│   └── 📖 README.md              # Project-specific docs
│
├── 📚 TEMPLATE_USAGE.md           # Complete usage guide (70+ sections)
├── ⚡ QUICK_REFERENCE.md          # Handy reference card  
├── 🔧 install-template.sh/.ps1   # Installation scripts
└── 📁 test/                      # Tested working example
```

## 🎯 Key Features

### 🔐 Authentication & Authorization
- **JWT Bearer Tokens** with configurable expiration
- **Refresh Tokens** for seamless user experience
- **Role-Based Access Control** (Admin, Manager, User)
- **Permission-Based Authorization** (granular control)
- **Account Security** (lockouts, password policies)

### 🏗️ Clean Architecture
- **Domain Layer** - Core entities and business rules
- **Application Layer** - Business logic and DTOs
- **Infrastructure Layer** - Data access and external services
- **API Layer** - Controllers and middleware

### 🗄️ Database & ORM
- **Entity Framework Core** with SQL Server
- **Automatic Migrations** with seed data
- **DateTimeOffset** support for proper timezone handling
- **Optimized queries** and indexing

### 🛡️ Security Features
- **Password complexity** requirements
- **Account lockout** protection
- **JWT token validation** and refresh
- **CORS** configuration for frontend integration
- **Global exception handling**

### 🔧 Developer Experience
- **Docker Compose** for local development
- **Serilog** structured logging
- **Swagger/OpenAPI** documentation
- **Comprehensive error handling**
- **Extensive documentation**

## 🚀 Getting Started

### Step 1: Install Template
```bash
# Clone this repository
git clone <repository-url>
cd clean-auth-template

# Run installation script
./install-template.sh      # Linux/macOS
# OR
.\install-template.ps1     # Windows
```

### Step 2: Create Your Project
```bash
# Create new project
dotnet new cleanauth -n MyAwesomeAPI

# Navigate to project
cd MyAwesomeAPI
```

### Step 3: Start Development
```bash
# Start database
docker-compose up -d

# Apply migrations  
cd src/MyAwesomeAPI.API
dotnet ef database update

# Run the API
dotnet run
```

### Step 4: Verify It Works
```bash
# Register user
curl -X POST "http://localhost:5000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@test.com","password":"Admin123!@#","confirmPassword":"Admin123!@#","firstName":"Admin","lastName":"User"}'

# Login and get JWT
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@test.com","password":"Admin123!@#"}'
```

## 📚 Documentation

| Document | Description | Best For |
|----------|-------------|----------|
| **[📖 TEMPLATE_USAGE.md](./TEMPLATE_USAGE.md)** | Complete 70+ section guide | Deep dive, production setup |
| **[⚡ QUICK_REFERENCE.md](./QUICK_REFERENCE.md)** | Commands and snippets | Daily development |
| **[🏗️ AuthTemplate/README.md](./AuthTemplate/README.md)** | Project-specific docs | Generated project users |

## 🎯 What Makes This Special

### ✅ Thoroughly Tested
- **Built and tested** on real systems
- **Database migrations** verified working
- **API endpoints** fully functional
- **Docker setup** tested and working

### 🏭 Production Ready
- **Security best practices** implemented
- **Error handling** and logging configured
- **Performance optimizations** included
- **Deployment guides** provided

### 📖 Comprehensive Documentation
- **Step-by-step guides** for every scenario
- **Copy-paste examples** for common tasks
- **Troubleshooting guides** for common issues
- **Advanced patterns** and customizations

### 🛡️ Secure by Default
- **No default admin accounts** (security best practice)
- **Proper password hashing** with ASP.NET Identity
- **JWT best practices** implemented
- **SQL injection protection** via EF Core

## 🔄 Typical Development Workflow

1. **Create from template** → `dotnet new cleanauth -n MyProject`
2. **Configure settings** → Update `appsettings.json`
3. **Start database** → `docker-compose up -d`
4. **Add features** → Controllers, entities, services
5. **Test endpoints** → Postman/curl/Swagger
6. **Deploy** → Docker/Azure/IIS

## 🎨 Customization Examples

### Add New Permissions
```csharp
// In ApplicationDbContext seed data
new Permission { Name = "Products.Create", Module = "Products" }
```

### Create Custom Controller
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
[RequirePermission("Products.Read")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        return Ok(products);
    }
}
```

### Add Background Service
```csharp
public class EmailService : BackgroundService
{
    // Implementation
}

// Register in Program.cs
builder.Services.AddHostedService<EmailService>();
```

## 🤝 Contributing

This template is designed to be:
- **Customizable** - Modify to fit your needs
- **Extensible** - Add new features easily
- **Maintainable** - Clean architecture principles
- **Upgradeable** - Follow .NET update patterns

## 📊 Template Stats

- **🏗️ Architecture**: Clean Architecture (4 layers)
- **🔐 Security**: JWT + ASP.NET Identity + Permissions
- **🗄️ Database**: EF Core + SQL Server + Migrations
- **📝 Documentation**: 1000+ lines across 3 files
- **✅ Testing**: Fully verified working setup
- **🐳 Deployment**: Docker + Azure + IIS ready

## 🎉 Success Stories

After using this template, you'll have:
- ✅ A **working API** in minutes, not hours
- ✅ **Production-ready** authentication system
- ✅ **Best practices** implemented from day one
- ✅ **Comprehensive documentation** for your team
- ✅ **Scalable architecture** that grows with your needs

---

## 🚀 Ready to Build Amazing APIs?

```bash
# Get started now!
git clone <this-repo>
cd clean-auth-template
./install-template.sh
dotnet new cleanauth -n MyNextBigThing
```

**Questions?** Check the [Complete Usage Guide](./TEMPLATE_USAGE.md) or [Quick Reference](./QUICK_REFERENCE.md)

---

**Built with ❤️ for the .NET community**

*This template saves you weeks of setup time and provides a solid foundation for building enterprise-grade APIs.*# DotnetCleanArchitectureTemplate
