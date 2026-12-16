# E-Shop Modular Monolith

A modular-monolith e-commerce API built with **ASP.NET Core and .NET 10**. The application is organized into independently structured business modules that run together in one deployable application, with shared contracts and asynchronous integration messaging between modules.

> This project is under active development. Configuration and infrastructure defaults are intended for local development, not production.

## Features

- **Catalog** - create, update, delete, retrieve, and page through products; retrieve products by category.
- **Basket** - create and retrieve baskets, add or remove items, update item prices, and check out.
- **Ordering** - create, retrieve, page through, and delete orders.
- **Module integration** - MediatR-based command/query handling and integration events carried through MassTransit/RabbitMQ.
- **Persistence** - PostgreSQL with Entity Framework Core; Redis-backed basket caching and an outbox processor.
- **Cross-cutting services** - request validation, exception handling, structured logging, and Keycloak authentication/authorization.

## Architecture

```text
                         ASP.NET Core API
                                |
            +-------------------+-------------------+
            |                   |                   |
         Catalog              Basket             Ordering
            |                   |                   |
            +-------- Shared contracts ------------+
                                |
                PostgreSQL | Redis | RabbitMQ | Keycloak
```

The modules live under `src/Modules`. The API bootstrapper composes them into one host; `src/Shared` contains common infrastructure, while `src/Shared.Contracts`, `src/Shared.Messaging`, and `src/Modules/Catalog/Catalog.Contracts` contain cross-module contracts and messaging types.

## Technology

- C# / .NET 10 / ASP.NET Core Minimal APIs
- Carter and MediatR
- Entity Framework Core with PostgreSQL
- Redis distributed cache
- MassTransit with RabbitMQ
- Keycloak authentication
- Serilog
- Docker Compose

## Getting started

### Prerequisites

- .NET 10 SDK
- Docker Desktop (or Docker Engine with the Compose plugin)

### Start the supporting services

From the repository root, start the local infrastructure defined in `src/docker-compose.yml`:

```powershell
cd src
docker compose up -d eshopdb distributedcache messagebus identity
```

The compose configuration publishes PostgreSQL on `localhost:5432`, Redis on `localhost:6379`, RabbitMQ on `localhost:5672` (management UI on `http://localhost:15672`), and Keycloak on `http://localhost:9090`.

### Configure and run the API

Set local configuration for the services above before starting the API. Use .NET user secrets, environment variables, or an untracked development settings file for connection strings and identity-provider settings; do not commit real passwords, client secrets, or signing keys. The checked-in settings and compose credentials are development examples only.

From the `src` directory, build and run the API:

```powershell
dotnet restore .\eshop-modular-monoliths.slnx
dotnet build .\eshop-modular-monoliths.slnx
dotnet run --project .\Bootstrapper\Api\Api.csproj
```

The API is configured to listen on `http://localhost:8080` in the Docker Compose override. When running it directly with `dotnet run`, use the address printed by ASP.NET Core or configure `ASPNETCORE_URLS` as needed. Ensure the API's database, Redis, RabbitMQ, and Keycloak settings use addresses reachable from the API process. When the API itself runs in a container, use Compose service names (for example `eshopdb`, `distributedcache`, and `messagebus`) rather than `localhost` for other containers.

The modules apply their EF Core migrations when the application starts. Basket and checkout endpoints require authentication; configure a working Keycloak realm and client before exercising protected routes.

## API overview

The API uses the following routes (request/response schemas are defined in the corresponding module endpoint files):

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/products` | List products (supports pagination) |
| `GET` | `/products/{id}` | Get a product by ID |
| `GET` | `/products/category/{category}` | List products in a category |
| `POST` | `/products` | Create a product |
| `PUT` | `/products` | Update a product |
| `DELETE` | `/products/{id}` | Delete a product |
| `POST` | `/basket` | Create a basket (authenticated) |
| `GET` | `/basket/{userName}` | Get a basket |
| `POST` | `/basket/{userName}/items` | Add an item to a basket |
| `DELETE` | `/basket/{userName}/items/{productId}` | Remove an item from a basket |
| `DELETE` | `/basket/{userName}` | Delete a basket |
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
|   |-- Basket/             Basket and checkout module
|   |-- Catalog/            Product catalog module and contracts
|   `-- Ordering/           Order management module
|-- Shared/                 Shared infrastructure and contracts
|-- docker-compose.yml      Local infrastructure and API services
`-- eshop-modular-monoliths.slnx
postman/                    Postman resources
```

## Development notes

- Keep module-specific business logic and persistence inside its module; expose only the contracts required by other modules.
- Use integration events for cross-module workflows rather than coupling modules to one another's internal models.
- Never use the checked-in development credentials for a publicly accessible or production deployment. Rotate any credentials that may have been exposed, and keep real secrets out of source control and Git history.
