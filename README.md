# MyStreet Sneakers

Local-only full-stack sneaker shopping application using .NET 10, React, TypeScript, EF Core, PostgreSQL, JWT, BCrypt, xUnit, Moq, FluentAssertions, Swagger, and Postman.

## Privacy and network behavior

The source contains no analytics, telemetry, tracking pixels, remote logging, ChatGPT integration, or code that reports execution details. Application API calls target only the configured local backend. Product artwork is stored locally under `frontend/mystreet-ui/public/images`. NuGet, npm, and Docker require internet access only when downloading dependencies/images during setup.

## Run locally

Prerequisites: .NET 10 SDK, Node.js, npm, Docker Desktop, VS Code.

```bash
docker compose up -d
cd backend/MyStreet.Api
dotnet restore
dotnet ef database update --project ../MyStreet.Infrastructure --startup-project .
dotnet run
```

In another terminal:

```bash
cd frontend/mystreet-ui
npm install
npm run dev
```

Open `http://localhost:5173`. Swagger is normally at `http://localhost:5293/swagger`; use the port shown by `dotnet run` if different. Update `frontend/mystreet-ui/.env` when the API port changes.

## Seed accounts

- Admin: `admin@mystreet.com` / `Admin@123`
- User: `user@mystreet.com` / `User@123`

These credentials are for local demonstration only.

## Features

- Register, login, logout, BCrypt password hashing and JWT
- Simple `IsAdmin` claim policy
- Product list/detail, brand/search/size APIs
- Local-storage cart with quantity and totals
- Checkout with shipping address, COD or mock UPI
- Order creation, stock reduction, order history/detail
- Admin product CRUD
- Structured errors and console logging
- Swagger and Postman collection
- xUnit, Moq and FluentAssertions service tests

## API outline

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/logout`
- `GET /api/products?brand=&size=&search=`
- `GET /api/products/{id}`
- `POST|PUT|DELETE /api/products` (admin)
- `POST /api/orders`
- `GET /api/orders/mine`
- `GET /api/orders/{id}`

## Tests and coverage

```bash
cd backend
dotnet test --collect:"XPlat Code Coverage"
```

Coverage is focused on service-layer business methods. Add integration tests if the evaluation requires endpoint-level coverage.

## Architecture

React -> Axios -> Controllers -> Application services -> Repository interfaces -> EF Core repositories -> PostgreSQL.

The Domain project contains entities. Application contains DTOs, abstractions and business logic. Infrastructure contains EF Core, repositories, JWT and BCrypt. API contains HTTP concerns and middleware.

## Trade-offs

- Cart is stored in browser localStorage, as allowed by the requirements.
- Sizes use a comma-separated string to keep the schema foundational.
- JWT logout is client-side token deletion because no token revocation store is required.
- Images are local placeholders; admins may set local image paths.
- Mock payments always succeed.

## Git workflow

Use `main` for stable code, `feature/*` branches for changes, and pull requests before merging. Do not commit `node_modules`, `bin`, `obj`, `.env` secrets, coverage output, or production credentials.

## AI-assisted development notes

AI tools may be used as a pair-programming aid for boilerplate, explanations, test-case ideas, debugging and refactoring. Engineers remain responsible for reviewing, testing and understanding all code.

Representative prompts:

- "Create DTOs and service interfaces for a simple product catalog while keeping EF Core out of controllers."
- "Suggest unit tests for registration, product size normalization and order total calculation."
- "Review JWT middleware ordering and explain authentication versus authorization."
- "Refactor duplicated React API error handling into a small helper."
