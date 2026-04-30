# 🛠️ MechanicShop System

An enterprise-grade, clean-architecture management system for mechanic workshops, built with .NET 10, Blazor WebAssembly, and PostgreSQL.

## 🚀 Key Features

- **Clean Architecture**: Strict separation of concerns (Domain, Application, Infrastructure, API, Client, Contracts).
- **Strongly-Typed Localization**: No `.resx` files. Powered by `My.Extensions.Localization.Json` with centralized `LocalizationKeys` in the Contracts layer.
- **PostgreSQL & JSONB**: High-performance persistence with native JSONB support for bilingual text.
- **UTC Enforcement**: System-wide UTC `DateTimeOffset` strategy for global data consistency.
- **Vertical Slice Use Cases**: MediatR-powered CQRS with isolated feature handlers.
- **Reactive UI**: Modern Blazor WebAssembly frontend with SignalR real-time updates.

## 🏛️ Architectural Constitution

For detailed documentation on each layer, refer to the following blueprints:

- [**Solution Architecture Overview**](ARCHITECTURE.md)
- [**Contracts Layer Blueprint**](src/MechanicShop.Contracts/Contracts_Layer_Blueprint.md)
- [**Domain Layer Blueprint**](src/MechanicShop.Domain/Domain_Layer_Blueprint.md)
- [**Application Layer Blueprint**](src/MechanicShop.Application/Application_Layer_Blueprint.md)
- [**Infrastructure Layer Blueprint**](src/MechanicShop.Infrastructure/Infrastructure_Layer_Blueprint.md)
- [**API Layer Blueprint**](src/MechanicShop.Api/Api_Layer_Blueprint.md)
- [**Client Layer Blueprint**](src/MechanicShop.Client/Client_Layer_Blueprint.md)

## 🛠️ Prerequisites

- **.NET 10 SDK**
- **Docker Desktop** (for PostgreSQL)
- **Visual Studio 2022** (v17.12+) or **VS Code**

## 🏁 Getting Started

1. **Clone the repository**.
2. **Start the Infrastructure**: Run `docker-compose up -d` to launch PostgreSQL.
3. **Initialize the Database**: The system automatically applies migrations and seeds data in development mode.
4. **Run the API**: `dotnet run --project src/MechanicShop.Api`
5. **Run the Client**: Included in the API host or run separately.

## 🧪 Testing

The solution includes a comprehensive test suite:

- **Unit Tests**: Blazing fast, mock-free domain logic tests.
- **Integration Tests**: Full database-backed controller tests using `Testcontainers`.
- **Subcutaneous Tests**: End-to-end logic tests bypassing the HTTP layer.

Run all tests:

```powershell
dotnet test
```
