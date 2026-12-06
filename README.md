# CareerCloud

Multi-tier **.NET 8** enterprise job portal backend featuring Domain POCOs, ADO.NET & Entity Framework Core data access layers, Business Logic validation, ASP.NET Core Web API, gRPC services, and MSTest integration suites.

[![CI](https://github.com/jaimehernan95/CareerCloudA/actions/workflows/ci.yml/badge.svg)](https://github.com/jaimehernan95/CareerCloudA/actions/workflows/ci.yml)

---

## Architecture

| Project | Responsibility |
|---|---|
| `CareerCloud.Pocos` | Domain entity models (`IPoco`) with EF Core data annotations and navigation properties |
| `CareerCloud.DataAccessLayer` | Generic `IDataRepository<T>` abstraction |
| `CareerCloud.ADODataAccessLayer` | Raw `Microsoft.Data.SqlClient` ADO.NET repositories |
| `CareerCloud.EntityFrameworkDataAccess` | EF Core 8 `CareerCloudContext` & `EFGenericRepository<T>` (supports SQL Server or InMemory) |
| `CareerCloud.BusinessLogicLayer` | Domain validation (`ValidationException`, `AggregateException`) & salted SHA-512 auth |
| `CareerCloud.WebAPI` | ASP.NET Core 8 REST controllers + Swagger/OpenAPI |
| `CareerCloud.gRPC` | gRPC Protobuf services across all domain entities |
| `CareerCloudCore.UnitTests.Assignment4` | Deep-dive EF Core CRUD test suite |
| `CareerCloudCore.UnitTests.Assignment5` | Deep-dive Web API controller CRUD test suite |

---

## Quickstart (.NET 8 SDK)

### Build & Run Tests (Zero-DB In-Memory Mode)
```bash
git clone https://github.com/jaimehernan95/CareerCloudA.git
cd CareerCloudA
dotnet build CareerCloud.sln
CAREERCLOUD_USE_INMEMORY=true dotnet test CareerCloud.sln
```

### Run Web API or gRPC Service
```bash
# REST API
dotnet run --project CareerCloud.WebAPI

# gRPC Server
dotnet run --project CareerCloud.gRPC
```
*(Set `ConnectionStrings:DataConnection` in `appsettings.json` to point to a SQL Server instance, or set `CAREERCLOUD_USE_INMEMORY=true` to run without SQL Server.)*
