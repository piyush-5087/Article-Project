# Articles — Academic Publishing & Peer-Review Microservices Platform

A distributed **Academic Article Submission, Peer-Review, and Publishing** backend built with **.NET 10**, following **Domain-Driven Design (DDD)**, **Clean Architecture**, **CQRS / Vertical Slices**, and **Event-Driven Architecture**.

---

## Architecture Overview

```mermaid
flowchart LR
    Client["Client / Postman"]

    subgraph Services["Microservices (.NET 10)"]
        Auth["Auth API<br/>(Identity, JWT, gRPC)"]
        Journals["Journals API<br/>(FastEndpoints, gRPC)"]
        Submission["Submission API<br/>(DDD, Minimal APIs)"]
        Review["Review API<br/>(DDD, Minimal APIs)"]
        Hub["ArticleHub API<br/>(Carter, GraphQL Client)"]
    end

    subgraph Infra["Databases & Messaging"]
        MSSQL[("SQL Server<br/>AuthDb / SubmissionDb / ReviewDb")]
        Redis[("Redis Stack<br/>Journals")]
        Mongo[("MongoDB GridFS<br/>Files & Manuscripts")]
        RMQ(("RabbitMQ<br/>MassTransit"))
        PG[("PostgreSQL<br/>ArticleHubDb")]
        Hasura["Hasura GraphQL Engine"]
        Mailpit["Mailpit SMTP"]
    end

    Client -->|REST / HTTPS| Services
    Submission -->|gRPC| Auth
    Submission -->|gRPC| Journals
    Review -->|gRPC| Auth
    Review -->|gRPC| Journals

    Auth --> MSSQL
    Journals --> Redis
    Submission --> MSSQL
    Submission --> Mongo
    Review --> MSSQL
    Review --> Mongo

    Submission -->|Domain -> Integration Events| RMQ
    RMQ -->|ArticleApprovedForReviewEvent| Review
    RMQ -->|ArticleApprovedForReviewEvent| Hub

    Hub --> PG
    Hub --> Hasura
    Hasura --> PG

    Auth --> Mailpit
    Review --> Mailpit
```

---

## Microservices & Modules

### Services (`src/Services`)
| Service | Responsibility | API Style | Persistence |
|---|---|---|---|
| **Auth** | User registration, password setup/reset, JWT auth & RBAC (`USERADMIN`, `AUT`, `CORAUT`, `EOF`, `REVED`, `REV`), Person gRPC lookup | FastEndpoints + gRPC | SQL Server (`AuthDb`) |
| **Journals** | Journal catalog management, search, Journal gRPC lookup | FastEndpoints + gRPC | Redis Stack |
| **Submission** | Article creation, author/co-author assignment, manuscript uploads, submission & editorial approval workflow | Minimal APIs + MediatR | SQL Server (`SubmissionDb`) + MongoDB GridFS (`submission_files`) |
| **Review** | Initializes review state from approved articles, reviewer invitations, acceptance & assignment workflow | Minimal APIs + MediatR | SQL Server (`ReviewDb`) + MongoDB GridFS (`review_files`) |
| **ArticleHub** | CQRS read model syncing article lifecycle events for GraphQL querying | Carter + GraphQL Client | PostgreSQL (`ArticleHubDb`) + Hasura |

### Shared Building Blocks & Infrastructure Modules
- **`src/BuildingBlocks`**: `Article.Abstractions`, `Articles.Grpc.Contracts`, `Articles.IntegrationEvents.Contracts`, `Articles.Security`, `Blocks.AspNetCore`, `Blocks.Core`, `Blocks.Domain`, `Blocks.EntityFramework` (with EF domain-event dispatch interceptor), `Blocks.Exceptions`, `Blocks.FastEndpoints`, `Blocks.Http.Abstractions`, `Blocks.MediatR`, `Blocks.Messaging`, `Blocks.Redis`
- **`src/Modules`**: `EmailService` (SMTP integration) and `FileStorage` (MongoDB GridFS abstraction)

---

## Tech Stack

- **Runtime & Frameworks:** .NET 10, ASP.NET Core (Minimal APIs, FastEndpoints, Carter)
- **Patterns:** Clean Architecture, Domain-Driven Design (Rich Aggregates, Value Objects, Domain Events), CQRS (`MediatR`), Validation Pipeline (`FluentValidation`), Object Mapping (`Mapster`)
- **Communication:** REST/OpenAPI, **gRPC** (`protobuf-net.Grpc`), **RabbitMQ + MassTransit**
- **Data & Search:** **SQL Server**, **PostgreSQL**, **Hasura GraphQL**, **Redis Stack**, **MongoDB GridFS**
- **Dev & Tooling:** Docker Compose, EF Core Migrations + Design-Time Factories, Mailpit (local SMTP inbox)

---

## Getting Started (Docker Compose)

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- *(Windows HTTPS dev cert)* Ensure an ASP.NET Core HTTPS certificate exists at `%APPDATA%\ASP.NET\HTTPS\aspnetapp.pfx` with password `Password123!` (mounted by `src/docker-compose.override.yml`):
  ```powershell
  dotnet dev-certs https -ep "$env:APPDATA\ASP.NET\HTTPS\aspnetapp.pfx" -p Password123!
  dotnet dev-certs https --trust
  ```

### Run the Entire Stack
```bash
cd src
docker compose up -d --build
```
All EF Core databases migrate automatically on startup (`app.Migrate<TDbContext>()`), and **Auth** seeds the default admin user on first boot:
- **Email:** `admin@articles.com`
- **Password:** `Password123!`

---

## Service & Tooling Endpoints (Local Dev)

| Component | URL / Address | Notes |
|---|---|---|
| **Auth API** | `https://localhost:4451` / `http://localhost:4401` | Swagger UI at `/swagger` |
| **Journals API** | `https://localhost:4452` / `http://localhost:4402` | Swagger UI at `/swagger` |
| **ArticleHub API** | `https://localhost:4453` / `http://localhost:4403` | Swagger UI at `/swagger` |
| **Submission API** | `https://localhost:4454` / `http://localhost:4404` | Swagger UI at `/swagger` |
| **Review API** | `https://localhost:4455` / `http://localhost:4405` | Swagger UI at `/swagger` |
| **Hasura GraphQL Console** | `http://localhost:4493` | Admin secret: `secret` |
| **RabbitMQ Management** | `http://localhost:15672` | `guest` / `guest` |
| **Mailpit Inbox** | `http://localhost:8025` | Captures all outgoing dev emails |
| **Redis Insight UI** | `http://localhost:8801` | Inspect Redis Journal records |
| **SQL Server** | `localhost,1433` | `sa` / `Password123!` |
| **PostgreSQL** | `localhost:5433` | `postgres` / `Password123!` (`ArticleHubDb`) |
| **MongoDB (GridFS)** | `mongodb://root:PASSWORD123!@localhost:27018/?authSource=admin` | `submission_files`, `review_files` |

---

## API Testing with Postman

Import `src/Articles.postman_collection.json` into Postman to walk through the end-to-end flow:
1. **Auth:** Login as Admin (`admin@articles.com`), create users (Authors, Editors, Reviewers), and set passwords using confirmation tokens from Mailpit (`http://localhost:8025`).
2. **Journals:** Create and search journals.
3. **Submission:** Create an article, assign authors, upload a manuscript PDF to MongoDB GridFS, submit, and approve (`POST /api/articles/{articleId}:approve`) — triggering `ArticleApprovedForReviewEvent` over RabbitMQ.
4. **Review:** Invite and accept reviewers on the approved article.
5. **ArticleHub:** Query synced articles via Hasura GraphQL (`POST /articles/graphql`).

---

## Solution Structure

```text
articles/
├── .gitignore
├── README.md
└── src/
    ├── Articles.slnx
    ├── Articles.postman_collection.json
    ├── Dockerfile
    ├── docker-compose.yml
    ├── docker-compose.override.yml
    ├── BuildingBlocks/
    ├── Modules/
    └── Services/
        ├── Auth/
        ├── Journals/
        ├── Submission/
        ├── Review/
        └── ArticleHub/
```
