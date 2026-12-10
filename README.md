# Product Catalog

A full-stack **Product Catalog** application built with **.NET Core Web API** following **Clean Architecture** principles and a modern **Angular** frontend.


## Overview
This project demonstrates scalable enterprise architecture by strictly separating core business logic from infrastructure and UI concerns. It provides full CRUD operations, search/filtering, and pagination across a decoupled client-server setup.

## Repository layout

```text
backend/
  ProductSolution.slnx
  src/
	Product.Api/             ASP.NET Core API and authentication endpoints
	Product.Application/     Application use cases and DTOs
	Product.Domain/          Domain entities and interfaces
	Product.Infrastructure/  EF Core, SQL Server, repositories, migrations
  tests/
	Product.UnitTests/
frontend/                     Angular application
```

## Requirements

- .NET SDK 11
- SQL Server instance accessible from the API
- Node.js and npm for the Angular frontend

## Configure the API

The API requires a SQL Server connection string and a JWT signing key of at least 32 UTF-8 bytes. Configure these locally with User Secrets rather than committing real credentials:

```powershell
cd backend\src\Product.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Key" "replace-with-a-private-random-secret-at-least-32-bytes"
dotnet user-secrets set "Jwt:Issuer" "Product.Api"
dotnet user-secrets set "Jwt:Audience" "Product.Client"
```

Replace the sample connection string with one appropriate for your SQL Server setup. Do not use the example signing key in a deployed environment. Configure a new private key using your hosting platform's secret manager.

In Development, the API applies EF Core migrations and seeds sample products at startup. The configured database must be reachable and the SQL login must be able to create or update the database schema.

## Run locally

Start the API in a terminal:

```powershell
cd backend\src\Product.Api
dotnet run --launch-profile https
```

The configured HTTPS endpoint is `https://localhost:7199` (HTTP is `http://localhost:5078`). The Angular development proxy forwards `/api` requests to the HTTPS API.

In another terminal, start the frontend:

```powershell
cd frontend
npm install
npm start
```

Open `http://localhost:4200` in your browser.

## Authentication and API

- `POST /api/auth/register` — register a username and password; returns an access token.
- `POST /api/auth/login` — authenticate and return an access token.
- `/api/products` — product listing, details, create, update, and delete endpoints. These require a JWT bearer token.

Send the token with protected requests using:

```http
Authorization: Bearer <access-token>
```

Example registration request:

```json
{
  "username": "demo-user",
  "password": "a-strong-password"
}
```

Example product listing request with paging and optional search:

```text
GET /api/products?pageNumber=1&pageSize=10&searchTerm=keyboard
```

## Build and test

Build the backend solution:

```powershell
cd backend
dotnet build ProductSolution.slnx
```

Run the unit tests:

```powershell
dotnet test ProductSolution.slnx
```

Build the Angular frontend:

```powershell
cd frontend
npm run build
```
