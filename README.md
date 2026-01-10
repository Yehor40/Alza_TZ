# Technical Assignment – Back-end Developer

This project is a simple REST API created as a technical assignment. It exposes a small set of endpoints to manage products and demonstrates basic API design, persistence, logging, testing, and Docker usage.

## Functionality

### API v1
- Get all products  
- Get product by ID  
- Update product description  

### API v2
- Get all products with pagination  

## Tech stack

- .NET 8  
- SQL Server  
- Entity Framework Core  
- Swagger (OpenAPI)  
- Docker / Docker Compose  

## Tests

- 2 unit tests  
- 2 database (integration) tests  

## Requirements

To run the project locally you need:
- .NET SDK 8.0  
- SQL Server (local) or Docker  
- Rider or Visual Studio  

## Configuration (connection string)

Before running the application from an IDE, update the connection string in the environment file.

The application reads the database connection from environment variables, so make sure the values match your local SQL Server setup.

Example connection string:

`Server=localhost,1433; Database=Products; User Id=sa; Password=YourPassword; TrustServerCertificate=True;`

## Running the application locally (without Docker)

Before starting the application, apply database migrations:

```
dotnet ef migrations add InitialSeed
dotnet ef database update
```


After that, run the application from your IDE. Swagger will be available once the application starts.

## Running with Docker

The project includes Docker support.

- The API runs in a container  
- The database runs in a SQL Server container  
- Containers are connected using Docker Compose  

To start everything:

`docker compose up --build`

Swagger will be available at:

`http://localhost:8080/swagger`

Before starting Docker containers, make sure ports **8080** and **1433** are not already in use.

## Running tests

The solution contains:
- 2 unit tests  
- 2 database (integration) tests  

To run all tests:

`dotnet test`

## CI

Worker for build is also present
