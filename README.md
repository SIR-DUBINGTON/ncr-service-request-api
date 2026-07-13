# Service Request API

[![Continuous Integration](https://github.com/SIR-DUBINGTON/ncr-service-request-api/actions/workflows/ci.yml/badge.svg)](https://github.com/SIR-DUBINGTON/ncr-service-request-api/actions/workflows/ci.yml)

A containerized ASP.NET Core Web API that retrieves service requests from a MySQL database using their unique ID.

This project was created as a technical exercise for NCR. It prioritizes clear architecture, reproducible local deployment, appropriate HTTP behaviour, automated testing, and close adherence to the requested scope.

## Exercise Requirements

The exercise requested:

- A locally deployed SQL database
- Service requests containing:
  - A unique ID
  - A description of the work to be completed
  - Customer details
- A containerized API
- An endpoint that accepts a service-request ID
- A JSON response containing the associated service request

The implementation satisfies these requirements using ASP.NET Core, MySQL, Entity Framework Core, and Docker Compose.

## Assumptions and Scope Decisions

The brief intentionally leaves several implementation details open. The following assumptions were made:

### Retrieval is the only required API operation

The exercise asks for an API that retrieves a service request by ID. Therefore, only the following endpoint was implemented:

```http
GET /api/service-requests/{id}
```

Create, update, and delete operations were excluded because they were not requested.

### Service-request IDs are positive integers

Service-request IDs are represented as auto-incrementing integer primary keys.

An ID of zero or less is treated as invalid input and returns:

```http
400 Bad Request
```

A valid positive ID that does not exist returns:

```http
404 Not Found
```

### Customer details are structured relational data

The brief does not specify which customer fields are required. The following representative fields were selected:

- Name
- Email address
- Phone number
- Address

The values are fictional and exist only to demonstrate the required functionality.

### A customer may have multiple service requests

Customer information is stored in a separate `Customers` table rather than being repeated within every service-request row.

This assumes that one customer may raise multiple service requests.

Each service request belongs to exactly one customer.

### Sample data may be included

The brief states that the field values are not important. Deterministic sample data is therefore inserted through an Entity Framework migration so the endpoint can be tested immediately after startup.

### The application is intended to run locally

The requested deployment target is a local development environment.

Docker Compose is used to run:

- The ASP.NET Core API
- MySQL
- phpMyAdmin

No public cloud deployment has been included.

### Authentication is outside the requested scope

The exercise does not mention authentication or authorization. The retrieval endpoint is therefore publicly accessible within the local environment.

A production service containing real customer information would require appropriate access controls.

### Automatic migrations are acceptable for the exercise

Entity Framework migrations are applied automatically when the API starts.

This provides a one-command local setup and ensures that a reviewer does not need to install Entity Framework tooling or run migration commands manually.

In a production environment, migrations would normally be managed through a controlled deployment process.

### Development credentials may be committed for reproducibility

The credentials in `docker-compose.yml` are disposable local-development credentials.

They are included so the exercise can be cloned and started without additional secret configuration. They must not be reused for any other environment.

Production credentials would be supplied through a secrets manager or protected deployment environment.

### phpMyAdmin is an optional development tool

phpMyAdmin is included to make it easy to inspect the schema and sample data.

The API connects directly to MySQL and does not depend on phpMyAdmin.

## Features

- Retrieves a service request using its unique ID
- Returns service-request and customer information as JSON
- Uses a normalized MySQL relational database
- Runs the API, MySQL, and phpMyAdmin in Docker containers
- Applies Entity Framework Core migrations automatically
- Includes deterministic sample data
- Returns appropriate HTTP status codes
- Uses standardized `ProblemDetails` error responses
- Includes isolated unit tests for controller and service behaviour
- Provides interactive API documentation through Swagger UI

## Technology Stack

- ASP.NET Core Web API
- C#
- .NET 8
- Entity Framework Core
- Pomelo Entity Framework Core MySQL provider
- MySQL 8.4
- phpMyAdmin
- Docker
- Docker Compose
- Swagger / OpenAPI
- MSTest
- Moq

## Architecture

The application uses a small layered architecture:

```mermaid
flowchart TD
    Client[API Client / Swagger]
    Controller[ServiceRequestsController]
    Service[IServiceRequestService]
    Repository[IServiceRequestRepository]
    EF[Entity Framework Core]
    Database[(MySQL)]

    Client -->|HTTP GET| Controller
    Controller --> Service
    Service --> Repository
    Repository --> EF
    EF --> Database
```

Each layer has a focused responsibility:

- **Controllers** handle HTTP requests and responses.
- **Services** handle application logic and DTO mapping.
- **Repositories** handle database access.
- **DTOs** define the public JSON contract.
- **Models** represent database entities.
- **Entity Framework Core** maps entities to the MySQL schema.

Interfaces and dependency injection reduce coupling between layers and allow components to be tested independently.

## Request Flow

```text
HTTP Request
    ↓
ServiceRequestsController
    ↓
IServiceRequestService
    ↓
IServiceRequestRepository
    ↓
Entity Framework Core
    ↓
MySQL
```

The response follows the reverse path and is mapped to a DTO before being serialized as JSON.

## Database Design

A customer can have multiple service requests. Each service request belongs to one customer.

```mermaid
erDiagram
    CUSTOMERS ||--o{ SERVICE_REQUESTS : has

    CUSTOMERS {
        int Id PK
        varchar Name
        varchar Email
        varchar PhoneNumber
        varchar Address
    }

    SERVICE_REQUESTS {
        int Id PK
        varchar Description
        int CustomerId FK
    }
```

Customer details are stored separately to avoid duplicating the same information when one customer has multiple service requests.

The foreign key uses restrictive deletion behaviour. A customer cannot be deleted while service requests still reference them.

## Prerequisites

Install:

- Docker Desktop
- Git

Visual Studio and the .NET SDK are only required when modifying the source code or running the tests outside Docker.

Docker Desktop must be running before starting the application.

## Running the Application

Clone the repository:

```bash
git clone https://github.com/SIR-DUBINGTON/ncr-service-request-api.git
cd ncr-service-request-api
```

Start the complete application:

```bash
docker compose up --build -d
```

The first startup may take longer while Docker downloads and builds the required images.

Docker Compose starts three services:

| Service | Address |
|---|---|
| Swagger UI | `http://localhost:8080/swagger` |
| API | `http://localhost:8080` |
| phpMyAdmin | `http://localhost:8081` |
| MySQL | `localhost:3306` |

The API waits for MySQL to become healthy before starting. Entity Framework Core then applies any outstanding migrations automatically.

## API Endpoint

### Retrieve a service request

```http
GET /api/service-requests/{id}
```

Example:

```http
GET http://localhost:8080/api/service-requests/1
```

### Successful response

Status:

```http
200 OK
```

Body:

```json
{
  "id": 1,
  "description": "Investigate and repair a cash dispenser that is failing to dispense notes.",
  "customer": {
    "id": 1,
    "name": "Dundee Retail Services",
    "email": "support@dundeeretail.example",
    "phoneNumber": "01382 555001",
    "address": "1 Example Street, Dundee"
  }
}
```

### Invalid ID

Request:

```http
GET /api/service-requests/0
```

Response:

```http
400 Bad Request
```

```json
{
  "title": "Invalid service request ID",
  "status": 400,
  "detail": "The service request ID must be greater than zero."
}
```

### Service request not found

Request:

```http
GET /api/service-requests/999
```

Response:

```http
404 Not Found
```

```json
{
  "title": "Service request not found",
  "status": 404,
  "detail": "No service request exists with ID 999."
}
```

## Sample Data

The database contains three sample service requests after initialization:

| ID | Description |
|---:|---|
| 1 | Investigate and repair a cash dispenser that is failing to dispense notes |
| 2 | Replace the damaged customer display and verify normal operation |
| 3 | Inspect an intermittent card reader fault and provide a diagnostic report |

These records allow the API to be tested immediately after startup.

All sample customers and contact details are fictional.

## phpMyAdmin

phpMyAdmin is included as an optional local database-inspection tool.

Open:

```text
http://localhost:8081
```

Development login:

```text
Username: service_user
Password: local_service_password
```

phpMyAdmin is not required by the API. The API communicates directly with MySQL.

## Running the Automated Tests

The test suite uses MSTest and Moq.

From the repository root:

```bash
dotnet test
```

The tests cover:

- `400 Bad Request` for an invalid ID
- Prevention of service execution for invalid input
- `404 Not Found` for a missing service request
- `200 OK` for an existing service request
- Entity-to-DTO mapping
- Repository interaction

The unit tests do not require Docker or MySQL because external dependencies are replaced with mocks.

Current result:

```text
5 passed
0 failed
0 skipped
```

## Stopping the Application

Stop the containers while preserving the database volume:

```bash
docker compose down
```

## Resetting the Database

Stop the containers and remove the MySQL data volume:

```bash
docker compose down -v
```

Rebuild and start the application:

```bash
docker compose up --build -d
```

This recreates the database, applies the migrations, and inserts the sample records.

## Project Structure

```text
ServiceRequestApi/
├── Controllers/
│   └── ServiceRequestsController.cs
├── Data/
│   └── ServiceRequestDbContext.cs
├── DTOs/
│   ├── CustomerResponseDto.cs
│   └── ServiceRequestResponseDto.cs
├── Migrations/
├── Models/
│   ├── Customer.cs
│   └── ServiceRequest.cs
├── Repositories/
│   ├── IServiceRequestRepository.cs
│   └── ServiceRequestRepository.cs
├── Services/
│   ├── IServiceRequestService.cs
│   └── ServiceRequestService.cs
├── ServiceRequestApi.Tests/
│   ├── Controllers/
│   │   └── ServiceRequestsControllerTests.cs
│   └── Services/
│       └── ServiceRequestServiceTests.cs
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── Program.cs
├── ServiceRequestApi.csproj
├── ServiceRequestApi.sln
└── README.md
```

## Design Decisions

### ASP.NET Core

ASP.NET Core provides built-in routing, dependency injection, JSON serialization, configuration management, HTTP response handling, and strong support for containerized APIs.

### MySQL

MySQL was selected because it is appropriate for structured relational data and was already familiar to the developer.

### Separate customer table

Customer details are normalized into a separate table so that a customer can be associated with multiple service requests without duplicating their information.

### DTOs

The API returns DTOs rather than exposing Entity Framework entities directly.

This prevents the persistence model from becoming the public API contract and avoids accidentally exposing navigation properties or internal fields.

### Repository and service layers

The repository contains database-access logic, while the service handles DTO mapping and application behaviour.

This keeps the controller focused on HTTP concerns and allows each component to be tested independently.

### Dependency injection

Controllers and services depend on interfaces rather than constructing concrete dependencies themselves.

This reduces coupling and makes alternative implementations or mocked test dependencies easy to provide.

### `AsNoTracking`

The database query uses `AsNoTracking()` because the returned service request is read-only.

Entity Framework therefore does not need to retain change-tracking information.

### Asynchronous database access

The repository uses asynchronous Entity Framework operations so database work does not unnecessarily block the request thread.

### Cancellation tokens

The HTTP cancellation token is passed through the controller, service, and repository layers.

This allows database work to be cancelled when the originating HTTP request is abandoned.

### Automatic migrations

Entity Framework migrations are applied when the API container starts.

This makes the exercise reproducible with one Docker Compose command.

In a larger production environment, database migrations would normally form part of a controlled deployment process.

### Docker Compose

Docker Compose provides a consistent environment containing the API, MySQL, and phpMyAdmin.

The API connects to the database using the Docker service name:

```text
mysql
```

Inside a container, `localhost` would refer to the current container rather than the database container.

### Error responses

Invalid and missing IDs return standardized `ProblemDetails` responses with appropriate HTTP status codes.

## Security Considerations

The credentials stored in `docker-compose.yml` are disposable local-development credentials included to make the exercise easy to run.

Production credentials should not be committed to source control. They should be supplied through a secure secrets-management system or protected deployment environment.

The API does not contain real customer information.

phpMyAdmin would normally be excluded from a production deployment.

The API container runs using the non-root user supplied by the .NET runtime image.

## Potential Production Improvements

Given additional production requirements, possible improvements would include:

- Authentication and authorization
- Centralized exception-handling middleware
- Structured logging and monitoring
- Dedicated application health-check endpoints
- Integration tests using an isolated test database
- Secure secret management
- Rate limiting
- API versioning
- Controlled migration deployment
- Separate development and production configurations
- CI/CD deployment stages
- Pagination or filtering if collection endpoints were introduced

These features were deliberately excluded because they are outside the requested scope.

## Validation

The complete application was tested from a clean environment using:

```bash
docker compose down -v
docker compose up --build -d
```

This validation confirmed that:

- The previous database volume was removed
- All containers started successfully
- MySQL reached a healthy state
- The API connected through Docker networking
- Database migrations were applied automatically
- Sample data was inserted
- `GET /api/service-requests/1` returned `200 OK`
- The response used `application/json`
- Invalid IDs returned `400 Bad Request`
- Missing IDs returned `404 Not Found`
- All automated tests passed
