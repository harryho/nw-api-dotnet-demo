# Northwind Minimal API - .NET 8 Demo

A demo API built with .NET 8 Minimal APIs for managing Northwind database customers with JWT authentication and scope-based authorization.

## Project Structure

```
northwind-api-dotnet-demo/
├── Northwind.Api/              # Main API project
│   ├── Auth/                   # Authorization policies
│   ├── Data/                   # EF Core DbContext
│   ├── Endpoints/              # API endpoint definitions
│   ├── Entities/               # Domain entities
│   ├── Extensions/             # CORS, Swagger, Error handling
│   ├── Repositories/           # Repository pattern
│   ├── Dtos.cs                 # Data Transfer Objects
│   └── Program.cs              # Entry point
├── Northwind.Api.Test/         # Test project
```

## Key Features

**🔐 Security**
- JWT Bearer authentication using `dotnet user-jwts` CLI
- Scope-based authorization (customers:read/write)
- CORS configuration

**📊 API Design**
- Minimal API pattern (.NET 8)
- OpenAPI/Swagger documentation
- Global exception handling
- Proper error responses (409 Conflict, 404 Not Found, 403 Forbidden)

**💾 Data Access**
- Repository pattern for clean separation
- Direct connection to existing Northwind database (no migrations)

**✅ Testing**
- Integration tests for endpoints
- Repository unit tests
- Automated coverage reporting

## Prerequisites

- **.NET 8 SDK** 
  -  __dotnet-reportgenerator-globaltool__
  `dotnet tool install -g dotnet-reportgenerator-globaltool`
- **SQL Server**
- **Visual Studio Code**

## Quick Start

### Database Setup

The application connects to the Northwind database running in a Docker container.

1. **Clone the database samples repository:**
   ```bash
   git clone https://github.com/harryho/db-samples.git
   cd db-samples
   ```

2. **Follow the repository's README** to create the mssqlQL container with the Northwind database. The setup will create a container named `mssql-infra` with the `northwind` database.

3. **Verify the container is running:**
   ```bash
   docker ps | grep mssql-infra
   ```

4. **If the container is stopped, start it:**
   ```bash
   docker start mssql-infra
   ```

### Generate JWT Tokens


```bash
# Mac or Linux
./generate-jwt-tokens.sh

# Windows
.\generate-jwt-tokens.ps1
```

### Start the API

```bash
dotnet run --project Northwind.Api
```

**Access Points:**
- 🌐 API: `http://localhost:5117`
- 🌐 HTTPS: `https://localhost:7238`
- 📚 Swagger UI: `http://localhost:5117/swagger/index.html`

### Test the API

**Option 1: REST Client (Recommended)**
1. Open `local-test.http` in VS Code
2. Install "REST Client" extension if needed
3. Click "Send Request" above any HTTP request

**Option 2: Swagger UI**
1. Navigate to `http://localhost:5117/swagger`
2. Click "Authorize" button
3. Paste a JWT token from `local-test.http`
4. Test endpoints interactively

## Testing

### Run Tests

```bash
# Run all tests
dotnet test

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```


### Generate Coverage Report

```bash
# macOS/Linux
./test-coverage.sh

# Windows
.\test-coverage.ps1
```

This script runs tests, generates an HTML coverage report, and opens it in your browser.






---

**💡 Quick Tips:**
- Always generate tokens before testing: `./generate-jwt-tokens.sh`
- Use Swagger UI for quick exploration: `http://localhost:5117/swagger/index.html`
- `local-test.http` is gitignored (contains sensitive tokens)
- Check terminal logs if requests fail

**Available Scripts**

| Script | Platform | Purpose |
|--------|----------|---------|
| `generate-jwt-tokens.sh` | macOS/Linux | Generate JWT tokens, update `local-test.http` |
| `generate-jwt-tokens.ps1` | Windows | Generate JWT tokens, update `local-test.http` |
| `test-coverage.sh` | macOS/Linux | Run tests with coverage report |
| `test-coverage.ps1` | Windows | Run tests with coverage report |