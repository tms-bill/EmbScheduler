# EmbScheduler - Multi-Tenant Cloud-Based Web Application

A comprehensive multi-tenant ASP.NET Core Web API application with CRUD operations for managing Customers, Users, Orders, Products, and Machines.

## Architecture

This application follows a clean architecture pattern with three main layers:

- **EmbScheduler.Core**: Domain entities and interfaces
- **EmbScheduler.Infrastructure**: Data access layer with Entity Framework Core
- **EmbScheduler.Api**: RESTful API endpoints and controllers

## Features

### Multi-Tenancy Support
- Tenant isolation at the database level using query filters
- Tenant resolution via HTTP headers, query parameters, or subdomain
- Automatic tenant context injection

### CRUD Operations
Complete Create, Read, Update, Delete operations for:
- **Customers**: Manage customer information
- **Users**: User management with password hashing
- **Orders**: Order management with line items
- **Products**: Product catalog management
- **Machines**: Equipment/machine tracking with maintenance scheduling

### Additional Features
- AutoMapper for DTO mapping
- Swagger/OpenAPI documentation
- Soft delete support
- Audit timestamps (CreatedAt, UpdatedAt)
- Repository pattern implementation
- CORS enabled for cross-origin requests

## Technology Stack

- **.NET 8.0**: Latest .NET framework
- **ASP.NET Core Web API**: RESTful API framework
- **Entity Framework Core 8.0**: ORM for database access
- **SQL Server**: Primary database (with PostgreSQL support)
- **AutoMapper**: Object-to-object mapping
- **BCrypt.Net**: Password hashing
- **Swagger/OpenAPI**: API documentation

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server or PostgreSQL
- Visual Studio 2022 / VS Code / Rider (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd EmbScheduler
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update the connection string**

   Edit `src/EmbScheduler.Api/appsettings.json` and update the connection string:

   For SQL Server:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EmbSchedulerDb;Trusted_Connection=true;TrustServerCertificate=true;"
   }
   ```

   For PostgreSQL (update Program.cs to use `UseNpgsql`):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=embscheduler;Username=postgres;Password=your_password"
   }
   ```

4. **Create the database and run migrations**

   From the `src/EmbScheduler.Api` directory:
   ```bash
   dotnet ef migrations add InitialCreate --project ../EmbScheduler.Infrastructure --startup-project .
   dotnet ef database update --project ../EmbScheduler.Infrastructure --startup-project .
   ```

5. **Run the application**
   ```bash
   cd src/EmbScheduler.Api
   dotnet run
   ```

6. **Access the API**
   - Swagger UI: `https://localhost:5001/swagger`
   - API Base URL: `https://localhost:5001/api`

## API Endpoints

### Customers
- `GET /api/customers` - Get all customers
- `GET /api/customers/{id}` - Get customer by ID
- `GET /api/customers/email/{email}` - Get customer by email
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer

### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `GET /api/users/email/{email}` - Get user by email
- `GET /api/users/active?tenantId={id}` - Get active users
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/sku/{sku}` - Get product by SKU
- `GET /api/products/category/{category}?tenantId={id}` - Get products by category
- `GET /api/products/active?tenantId={id}` - Get active products
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Orders
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID
- `GET /api/orders/order-number/{orderNumber}` - Get order by order number
- `GET /api/orders/customer/{customerId}` - Get orders by customer
- `GET /api/orders/status/{status}?tenantId={id}` - Get orders by status
- `POST /api/orders` - Create new order
- `PUT /api/orders/{id}` - Update order
- `DELETE /api/orders/{id}` - Delete order

### Machines
- `GET /api/machines` - Get all machines
- `GET /api/machines/{id}` - Get machine by ID
- `GET /api/machines/serial/{serialNumber}` - Get machine by serial number
- `GET /api/machines/status/{status}?tenantId={id}` - Get machines by status
- `GET /api/machines/maintenance-due?tenantId={id}` - Get machines needing maintenance
- `POST /api/machines` - Create new machine
- `PUT /api/machines/{id}` - Update machine
- `DELETE /api/machines/{id}` - Delete machine

## Multi-Tenancy Configuration

The application supports three methods of tenant resolution:

1. **HTTP Header**: Add `X-Tenant-Id` header with tenant identifier
   ```
   X-Tenant-Id: tenant1
   ```

2. **Query Parameter**: Add `tenantId` query parameter
   ```
   https://localhost:5001/api/customers?tenantId=tenant1
   ```

3. **Subdomain**: Use subdomain-based routing
   ```
   https://tenant1.yourdomain.com/api/customers
   ```

### Setting up Tenants

Before using the API, you need to create tenant records in the database:

```sql
INSERT INTO Tenants (Name, Identifier, IsActive, CreatedAt)
VALUES ('Tenant One', 'tenant1', 1, GETUTCDATE());
```

## Development

### Project Structure
```
EmbScheduler/
├── src/
│   ├── EmbScheduler.Api/           # API layer
│   │   ├── Controllers/            # API controllers
│   │   ├── DTOs/                   # Data transfer objects
│   │   ├── Mappings/               # AutoMapper profiles
│   │   └── MultiTenancy/           # Tenant resolution
│   ├── EmbScheduler.Core/          # Domain layer
│   │   ├── Entities/               # Domain entities
│   │   └── Interfaces/             # Repository interfaces
│   └── EmbScheduler.Infrastructure/ # Data layer
│       ├── Data/                    # DbContext
│       └── Repositories/            # Repository implementations
└── EmbScheduler.sln
```

### Running Migrations

To create a new migration:
```bash
cd src/EmbScheduler.Api
dotnet ef migrations add <MigrationName> --project ../EmbScheduler.Infrastructure --startup-project .
```

To update the database:
```bash
dotnet ef database update --project ../EmbScheduler.Infrastructure --startup-project .
```

To remove the last migration:
```bash
dotnet ef migrations remove --project ../EmbScheduler.Infrastructure --startup-project .
```

## Configuration

### Database Provider

The application is configured to use SQL Server by default. To use PostgreSQL:

1. Update `Program.cs` in `EmbScheduler.Api`:
   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options =>
       options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));
   ```

2. Update the connection string in `appsettings.json`

### CORS

CORS is configured to allow all origins in development. For production, update the CORS policy in `Program.cs`:

```csharp
options.AddPolicy("Production", policy =>
{
    policy.WithOrigins("https://yourdomain.com")
          .AllowAnyMethod()
          .AllowAnyHeader();
});
```

## Security Considerations

- Passwords are hashed using BCrypt
- Implement authentication/authorization middleware for production
- Add API key or JWT token authentication
- Validate and sanitize all input data
- Use HTTPS in production
- Implement rate limiting
- Add input validation attributes to DTOs

## Cloud Deployment

### Azure App Service
1. Create Azure SQL Database
2. Create App Service
3. Configure connection strings in App Service settings
4. Deploy using Visual Studio or Azure DevOps

### AWS
1. Create RDS instance (SQL Server or PostgreSQL)
2. Create Elastic Beanstalk application
3. Configure environment variables
4. Deploy using AWS CLI or CodePipeline

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/EmbScheduler.Api/EmbScheduler.Api.csproj", "EmbScheduler.Api/"]
COPY ["src/EmbScheduler.Core/EmbScheduler.Core.csproj", "EmbScheduler.Core/"]
COPY ["src/EmbScheduler.Infrastructure/EmbScheduler.Infrastructure.csproj", "EmbScheduler.Infrastructure/"]
RUN dotnet restore "EmbScheduler.Api/EmbScheduler.Api.csproj"
COPY src/ .
WORKDIR "/src/EmbScheduler.Api"
RUN dotnet build "EmbScheduler.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EmbScheduler.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EmbScheduler.Api.dll"]
```

## Testing

Example API requests using curl:

### Create a Customer
```bash
curl -X POST https://localhost:5001/api/customers \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant1" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com",
    "phone": "555-1234",
    "address": "123 Main St",
    "city": "New York",
    "state": "NY",
    "zipCode": "10001",
    "country": "USA"
  }'
```

### Create an Order
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: tenant1" \
  -d '{
    "customerId": 1,
    "status": "Pending",
    "notes": "Rush order",
    "orderItems": [
      {
        "productId": 1,
        "quantity": 2
      }
    ]
  }'
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License.

## Support

For issues and questions, please create an issue in the repository.
