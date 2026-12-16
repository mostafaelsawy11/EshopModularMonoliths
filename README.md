# E-Shop Modular Monolith

A modular-monolith e-commerce API built with **ASP.NET Core and .NET 10**. The application is organized into independently structured business modules that run together in one deployable application, with shared contracts and asynchronous integration messaging between modules.

> This project is under active development. Configuration and infrastructure defaults are intended for local development, not production.

## What is implemented

- **Catalog** - create, update, delete, and retrieve products; filter by category and page through results. Initial catalog data is seeded at startup when the catalog is empty.
- **Basket** - create and retrieve a basket, add or remove items, and check out. Basket data is stored in PostgreSQL and cached through Redis. All basket HTTP endpoints require authentication.
- **Ordering** - create, list, retrieve, and delete orders. Orders can be created through the order API or from a basket-checkout message.
- **Cross-module events** - a product price change is published to RabbitMQ and handled by Basket to update matching basket item prices. Checkout is written to a PostgreSQL outbox before a background processor publishes it; Ordering consumes the event and creates an order.
- **Shared request handling** - MediatR command/query handlers, FluentValidation pipeline behavior, shared exception handling, and Serilog request/application logging.

## Architecture

This is a **single-process modular monolith**, not a set of independently deployed microservices. One ASP.NET Core host wires the modules together; each module owns its application and persistence code.

```text
                    ASP.NET Core API host
                             |
       +---------------------+---------------------+
       |                     |                     |
    Catalog                Basket               Ordering
       |                     |                     |
       +---- contracts and integration events -----+
                             |
          PostgreSQL | Redis | RabbitMQ | Keycloak
```

Catalog, Basket, and Ordering use separate EF Core `DbContext` types and PostgreSQL schemas in the same configured database. `Shared.Contracts` contains CQRS contracts, `Catalog.Contracts` exposes catalog DTOs/queries used across modules, and `Shared.Messaging` contains integration events and RabbitMQ setup. These projects are compiled into the same application; they are not separately deployed services.

## Technology

- C# and .NET 10 / ASP.NET Core Minimal APIs
- Carter, MediatR, Mapster, and FluentValidation
- Entity Framework Core with PostgreSQL and Npgsql
- Redis distributed cache
- MassTransit with RabbitMQ
- Keycloak authentication for basket endpoints
- Serilog
- Docker Compose

## Getting started

### Prerequisites

- .NET 10 SDK
- Docker Desktop or Docker Engine with the Compose plugin

### Start local infrastructure

From the repository root, start the backing services defined in `src/docker-compose.yml`:

```powershell
cd .\src
docker compose up -d eshopdb distributedcache messagebus identity
```

The Compose override publishes PostgreSQL on `localhost:5432`, Redis on `localhost:6379`, RabbitMQ on `localhost:5672` (management UI on `http://localhost:15672`), and Keycloak on `http://localhost:9090`.

### Configure the API

**The checked-in configuration is not a ready-to-run local profile.** Set a valid PostgreSQL connection string and configure Redis, RabbitMQ, and Keycloak for your local environment before launching the API. The Keycloak container starts without a project realm/client import; create and configure a realm/client that matches the API settings. For local development, store overrides with .NET user secrets rather than committing credentials. For example, from the repository root, store the complete valid connection string as a user secret; replace the placeholder with your local PostgreSQL connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:Database" "<your-valid-local-PostgreSQL-connection-string>" --project .\src\Bootstrapper\Api\Api.csproj
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379" --project .\src\Bootstrapper\Api\Api.csproj
dotnet user-secrets set "MessageBroker:Host" "amqp://localhost:5672" --project .\src\Bootstrapper\Api\Api.csproj
dotnet user-secrets set "MessageBroker:UserName" "guest" --project .\src\Bootstrapper\Api\Api.csproj
dotnet user-secrets set "MessageBroker:Password" "YOUR_LOCAL_RABBITMQ_PASSWORD" --project .\src\Bootstrapper\Api\Api.csproj
```

Replace the example values with credentials matching your local services. Configure the `keycloak` settings in user secrets or environment variables to point to your Keycloak realm and client. Basket routes require a valid access token; the catalog and ordering routes are not marked as requiring authorization in the current endpoint code.

### Build and run

From the repository root:

```powershell
dotnet restore .\src\eshop-modular-monoliths.slnx
dotnet build .\src\eshop-modular-monoliths.slnx
dotnet run --project .\src\Bootstrapper\Api\Api.csproj
```

The supplied `http` launch profile listens on `http://localhost:5000` (the `https` profile also uses `https://localhost:5050`). The Docker Compose override maps the API container to `http://localhost:8080`. When the API runs in a container, configure dependencies using Compose service names such as `eshopdb`, `distributedcache`, and `messagebus`; `localhost` inside a container refers to that container itself.

At startup, each module applies its EF Core migrations. Catalog seed data is added if the catalog has no products. The solution currently contains no test project.

## API overview

Request/response schemas are defined in the corresponding module endpoint files. Every route under `/basket` requires authentication; the catalog and ordering endpoints currently do not declare authorization requirements.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/products` | List products (supports pagination) |
| `GET` | `/products/{id}` | Get a product by ID |
| `GET` | `/products/category/{category}` | List products in a category |
| `POST` | `/products` | Create a product |
| `PUT` | `/products` | Update a product |
| `DELETE` | `/products/{id}` | Delete a product |
| `POST` | `/basket` | Create a basket (authenticated) |
| `GET` | `/basket/{userName}` | Get a basket (authenticated) |
| `POST` | `/basket/{userName}/items` | Add an item (authenticated) |
| `DELETE` | `/basket/{userName}/items/{productId}` | Remove an item (authenticated) |
| `DELETE` | `/basket/{userName}` | Delete a basket (authenticated) |
| `POST` | `/basket/checkout` | Check out a basket (authenticated) |
| `GET` | `/orders` | List orders (supports pagination) |
| `GET` | `/orders/{id}` | Get an order by ID |
| `POST` | `/orders` | Create an order |
| `DELETE` | `/orders/{id}` | Delete an order |

## Repository layout

```text
src/
|-- Bootstrapper/Api/       ASP.NET Core application host
|-- Modules/
|   |-- Basket/Basket/      Basket and checkout module
|   |-- Catalog/            Catalog module and Catalog.Contracts
|   `-- Ordering/Ordering/  Order management module
|-- Shared/
|   |-- Shared/             Common infrastructure and behaviors
|   |-- Shared.Contracts/   CQRS interfaces
|   `-- Shared.Messaging/   Integration events and RabbitMQ setup
|-- docker-compose.yml      API and local infrastructure definitions
`-- eshop-modular-monoliths.slnx
```

## Development notes

- Keep module-specific business logic and persistence inside its module; expose only the contracts required by other modules.
- Use integration events for cross-module workflows rather than coupling modules to one another's internal models.
- Never use the checked-in development credentials for a publicly accessible or production deployment. Rotate any credentials that may have been exposed, and keep real secrets out of source control and Git history.
