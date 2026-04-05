# Travel Planer

> AI-powered travel planning app: save social media posts, organize trips, track expenses, get AI itinerary suggestions, chat with trip members.

## Architecture

**NOT full microservices from day 1** — building as modular monolith first.

```
┌─────────────────────────────────────────────────────────────────┐
│                        API Gateway (nginx)                       │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────────┐    ┌────────────────────────────────────────┐ │
│  │ Auth Service │    │           Main App (Monolith)          │ │
│  │  (standalone)│    │                                        │ │
│  │              │    │  ┌───────┐ ┌───────┐ ┌──────┐ ┌──────┐│ │
│  │ - Identity   │◄──►│  │ Trip  │ │ Media │ │  AI  │ │ Chat ││ │
│  │ - OAuth      │JWT │  │Module │ │Module │ │Module│ │Module││ │
│  │ - JWT issue  │    │  └───────┘ └───────┘ └──────┘ └──────┘│ │
│  │              │    │  ┌─────────┐                          │ │
│  └──────────────┘    │  │ Payment │                          │ │
│         │            │  │ Module  │                          │ │
│         │            │  └─────────┘                          │ │
│         ▼            └────────────────────────────────────────┘ │
│    RabbitMQ ◄────────────────────────────────────────────────► │
│                                                                  │
├─────────────────────────────────────────────────────────────────┤
│  PostgreSQL (1 schema/module)  │  Redis  │  MinIO  │           │
└─────────────────────────────────────────────────────────────────┘
```

### Key Decisions

- **Auth Service**: True standalone microservice (Duende IdentityServer)
- **Everything else**: Modular monolith, Clean Architecture per module
- **Module communication**: Contracts interfaces (sync) + MediatR events (async)
- **Auth ↔ Monolith**: JWT claims (stateless) + RabbitMQ events
- **Phase 12**: Extract to microservices via Strangler Fig pattern

## Tech Stack

### Backend (.NET 9)
- ASP.NET Core Web API
- Entity Framework Core + Npgsql (PostgreSQL)
- MediatR (CQRS command/query)
- FluentValidation (pipeline validation)
- Dapper (complex SQL like balance sheet)
- Serilog (structured logging)
- MassTransit + RabbitMQ (async messaging)

### Auth
- Duende IdentityServer (Community Edition)
- ASP.NET Core Identity

### Data
- PostgreSQL (one schema per module)
- Redis (cache, JWT denylist, SignalR backplane)
- MinIO (local dev) → Google Cloud Storage (prod) via IStorageProvider

### AI
- Google Gemini API (summarize, organize, suggest itineraries)

### Web (Angular 17+)
- Standalone components (no NgModule)
- NgRx (Redux state)
- TailwindCSS
- SignalR client (@microsoft/signalr)

### Mobile (Flutter)
- Bloc/Cubit state management
- Dio HTTP client
- go_router navigation
- receive_sharing_intent (share sheet)
- google_sign_in, flutter_secure_storage

### Infra
- Docker + Docker Compose (local dev)
- nginx (API gateway)
- Google Cloud Run (production)
- GitHub Actions (CI/CD)
- Stripe (payments)

## Project Structure

```
TravelPlaner/
├── src/
│   ├── AuthService/
│   │   └── AuthService.API/           # Standalone microservice
│   │
│   ├── MainApp/
│   │   ├── MainApp.API/                # Host project, thin controllers
│   │   └── Modules/
│   │       ├── Trip/
│   │       │   ├── Trip.Domain/        # Entities, value objects, interfaces
│   │       │   ├── Trip.Application/   # Commands, queries, handlers
│   │       │   ├── Trip.Infrastructure/# EF repos, external services
│   │       │   └── Trip.Contracts/     # DTOs, interfaces for other modules
│   │       ├── Media/
│   │       ├── AI/
│   │       ├── Chat/
│   │       └── Payment/
│   │
│   └── Shared/
│       └── TravelPlaner.Shared/        # BaseEntity, Result<T>, DomainEvent
│
├── web/                                 # Angular app
├── mobile/                              # Flutter app
├── docker-compose.yml
└── nginx/nginx.conf
```

## Module Pattern (Clean Architecture)

Each module follows this structure:

```
Module.Domain/
├── Entities/           # Aggregate roots, entities
├── ValueObjects/       # Immutable value types
├── Events/             # Domain events
└── Interfaces/         # Repository interfaces (DIP)

Module.Application/
├── Commands/           # Write operations
│   ├── CreateThing/
│   │   ├── CreateThingCommand.cs
│   │   ├── CreateThingHandler.cs
│   │   └── CreateThingValidator.cs
├── Queries/            # Read operations
├── Behaviors/          # MediatR pipeline behaviors
└── Mappings/           # AutoMapper profiles

Module.Infrastructure/
├── Persistence/
│   ├── ModuleDbContext.cs
│   ├── Repositories/
│   ├── Configurations/  # EF entity configs
│   └── Migrations/
└── Services/           # External service implementations

Module.Contracts/
├── DTOs/               # Data transfer objects
├── Interfaces/         # IModuleService for cross-module calls
└── Events/             # Integration events (for RabbitMQ)
```

## Coding Conventions

### Controllers (Thin)
```csharp
[ApiController]
[Route("api/[controller]")]
public class TripController : ControllerBase
{
    private readonly ISender _sender;
    
    [HttpPost]
    public async Task<IActionResult> Create(CreateTripCommand cmd)
        => Ok(await _sender.Send(cmd));  // All logic in handler
}
```

### Commands with Validation
```csharp
public record CreateTripCommand(string Name, DateTime StartDate) : IRequest<Result<Guid>>;

public class CreateTripValidator : AbstractValidator<CreateTripCommand>
{
    public CreateTripValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.StartDate).GreaterThan(DateTime.UtcNow);
    }
}

public class CreateTripHandler : IRequestHandler<CreateTripCommand, Result<Guid>>
{
    private readonly ITripRepository _repo;
    
    public async Task<Result<Guid>> Handle(CreateTripCommand cmd, CancellationToken ct)
    {
        var trip = Trip.Create(cmd.Name, cmd.StartDate);
        await _repo.AddAsync(trip, ct);
        return Result<Guid>.Success(trip.Id);
    }
}
```

### Repository Pattern (DIP)
```csharp
// Domain layer - interface
public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Trip trip, CancellationToken ct);
}

// Infrastructure layer - implementation
public class TripRepository : ITripRepository
{
    private readonly TripDbContext _db;
    // Implementation...
}
```

### Cross-Module Communication
```csharp
// Via Contracts interface (sync)
public interface ITripService  // In Trip.Contracts
{
    Task<TripDto?> GetTripAsync(Guid tripId);
}

// AI module consumes:
public class SuggestItineraryHandler
{
    private readonly ITripService _tripService;  // Injected, never direct DB access
}

// Via MediatR events (async, in-memory)
public record TripCreatedEvent(Guid TripId) : INotification;

// AI module handles:
public class TripCreatedHandler : INotificationHandler<TripCreatedEvent>
{
    // Queue batch summarization...
}
```

## SOLID Examples to Apply

| Principle | Where to Apply |
|-----------|----------------|
| **SRP** | Each handler does ONE thing (CreateTripHandler only creates) |
| **OCP** | ComparePlans feature adds behavior without modifying existing handlers |
| **LSP** | All IStorageProvider implementations (MinIO, GCS) are interchangeable |
| **ISP** | Split IMediaService into IMediaIngestion, IMediaStorage, IMediaQuery |
| **DIP** | Domain depends on ITripRepository interface, not EF Core directly |

## Current Phase

Check `travel-planer-tracker.html` for current progress. The tracker shows:
- Which phase is active
- Which milestones are done
- What to focus on next

## Developer Background

- Strong: SQL (PostgreSQL, MSSQL), vanilla JS/HTML/CSS, Flutter (Bloc, Cubit)
- Learning: Modern .NET 9 patterns, Angular, microservices, gRPC, OAuth/Identity
- Can spend ~8 hours/day on this project

## Commands

```bash
# Start all services
docker compose up -d

# Run migrations (from MainApp.API)
dotnet ef database update --project ../Modules/Trip/Trip.Infrastructure

# Run tests
dotnet test

# Angular dev
cd web && ng serve

# Flutter dev  
cd mobile && flutter run
```

## Notes for Claude

- Prefer concrete code examples over abstract explanations
- I know Flutter well — no need to over-explain Flutter concepts
- I'm new to Angular, modern .NET, microservices — explain these clearly
- Always frame SOLID principles with real examples from this codebase
- Be direct about difficulty and timeline estimates
