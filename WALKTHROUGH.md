# Soccer Stats — Clean Architecture in .NET 10

A step-by-step walkthrough of building a multi-project Blazor application using Clean Architecture principles with ASP.NET Core, Entity Framework Core, and SQLite.

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Project Structure](#project-structure)
3. [Step 1: Solution Setup](#step-1-solution-setup)
4. [Step 2: Database Layer](#step-2-database-layer)
5. [Step 3: Logic Layer](#step-3-logic-layer)
6. [Step 4: Server (API) Layer](#step-4-server-api-layer)
7. [Step 5: Client (Blazor) Layer](#step-5-client-blazor-layer)
8. [Step 6: Running the Application](#step-6-running-the-application)
9. [Key Takeaways](#key-takeaways)

---

## Architecture Overview

This application follows a layered architecture where each project has a clear responsibility and dependencies flow in one direction:

```
┌─────────────────────────────────────────────────────┐
│                  SoccerStats.Client                  │
│              (Blazor Web App — UI/UX)                │
│            Consumes API via HttpClient               │
└──────────────────────┬──────────────────────────────┘
                       │ HTTP calls
┌──────────────────────▼──────────────────────────────┐
│                  SoccerStats.Server                  │
│            (ASP.NET Core Web API)                    │
│         Exposes REST endpoints for data              │
└──────────┬───────────────────────────┬──────────────┘
           │ references                │ references
┌──────────▼──────────┐  ┌────────────▼──────────────┐
│  SoccerStats.Logic  │  │  SoccerStats.Database     │
│ (Business Services) │  │  (EF Core + Entities)     │
│ Queries, transforms │  │  DbContext, Models, Seed  │
└──────────┬──────────┘  └───────────────────────────┘
           │ references
           └──────────► SoccerStats.Database
```

### Why This Structure?

| Layer | Responsibility | Dependencies |
|-------|---------------|-------------|
| **Database** | Entity definitions, DbContext, EF Core config | None (only NuGet packages) |
| **Logic** | Business services, DTOs, data transformation | Database |
| **Server** | REST API endpoints, DI composition root | Logic, Database |
| **Client** | Blazor UI, pages, components | Database (for shared models) |

**Key principle:** The Client never directly accesses the database. It communicates exclusively through the Server's API endpoints. This means you could swap the Blazor frontend for a React or mobile app without changing a single line of backend code.

---

## Project Structure

```
SoccerStats/
├── SoccerStats.sln
│
├── SoccerStats.Database/           # Data layer
│   ├── Entities/
│   │   ├── Team.cs                 # Team entity
│   │   ├── Player.cs               # Player entity with Position enum
│   │   ├── Match.cs                # Match entity (home/away teams)
│   │   └── Goal.cs                 # Goal entity (links player + match)
│   ├── SoccerDbContext.cs           # EF Core DbContext
│   └── SoccerStats.Database.csproj
│
├── SoccerStats.Logic/              # Business logic layer
│   ├── Services/
│   │   ├── TeamService.cs           # CRUD for teams
│   │   ├── PlayerService.cs         # CRUD for players + top scorers
│   │   ├── MatchService.cs          # CRUD for matches
│   │   └── StatsService.cs          # League table, stats calculations
│   ├── DTOs/
│   │   ├── LeagueTableEntry.cs      # Calculated standings
│   │   ├── TopScorerDto.cs          # Scorer rankings
│   │   └── PlayerStatsDto.cs        # Individual player stats
│   ├── DependencyInjection.cs       # Service registration extension
│   └── SoccerStats.Logic.csproj
│
├── SoccerStats.Server/             # API layer
│   ├── Controllers/
│   │   ├── TeamsController.cs       # /api/teams
│   │   ├── PlayersController.cs     # /api/players
│   │   ├── MatchesController.cs     # /api/matches
│   │   └── StatsController.cs       # /api/stats/*
│   ├── Program.cs                   # Composition root — wires everything
│   └── SoccerStats.Server.csproj
│
├── SoccerStats.Client/             # Blazor frontend
│   ├── Components/
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor     # App shell + sidebar
│   │   │   └── NavMenu.razor        # Navigation
│   │   └── Pages/
│   │       ├── Home.razor           # Dashboard — table + scorers
│   │       ├── Teams.razor          # Team listing
│   │       ├── TeamDetail.razor     # Single team + roster
│   │       ├── Players.razor        # Player listing
│   │       ├── PlayerDetail.razor   # Single player stats
│   │       ├── Matches.razor        # Match results
│   │       └── MatchDetail.razor    # Single match + goals
│   ├── Services/
│   │   └── ApiClient.cs            # HttpClient wrapper
│   ├── wwwroot/app.css              # Dark theme styles
│   ├── Program.cs
│   └── SoccerStats.Client.csproj
│
└── WALKTHROUGH.md                   # This file
```

---

## Step 1: Solution Setup

### Create the solution and projects

```powershell
# Create solution
dotnet new sln -n SoccerStats

# Create projects
dotnet new blazor     -n SoccerStats.Client   -o SoccerStats.Client
dotnet new webapi     -n SoccerStats.Server   -o SoccerStats.Server
dotnet new classlib   -n SoccerStats.Logic    -o SoccerStats.Logic
dotnet new classlib   -n SoccerStats.Database -o SoccerStats.Database

# Add to solution
dotnet sln add SoccerStats.Client/SoccerStats.Client.csproj
dotnet sln add SoccerStats.Server/SoccerStats.Server.csproj
dotnet sln add SoccerStats.Logic/SoccerStats.Logic.csproj
dotnet sln add SoccerStats.Database/SoccerStats.Database.csproj
```

### Add NuGet packages

```powershell
dotnet add SoccerStats.Database package Microsoft.EntityFrameworkCore.Sqlite
dotnet add SoccerStats.Database package Microsoft.EntityFrameworkCore.Design
```

### Wire up project references

```powershell
# Logic depends on Database (needs entities + DbContext)
dotnet add SoccerStats.Logic reference SoccerStats.Database/SoccerStats.Database.csproj

# Server depends on Logic + Database (composition root)
dotnet add SoccerStats.Server reference SoccerStats.Logic/SoccerStats.Logic.csproj
dotnet add SoccerStats.Server reference SoccerStats.Database/SoccerStats.Database.csproj

# Client depends on Database (shared entity models for deserialization)
dotnet add SoccerStats.Client reference SoccerStats.Database/SoccerStats.Database.csproj
```

**Why does Client reference Database?** Only for the entity model classes (Team, Player, etc.) so it can deserialize API responses. It never touches DbContext. In a stricter architecture, you'd create a separate Shared/Contracts project for these models.

---

## Step 2: Database Layer

This is the foundation. No business logic — just entity definitions and EF Core configuration.

### Entity Design

The data model captures soccer relationships:

- A **Team** has many **Players**
- A **Match** has a home **Team** and an away **Team**
- A **Goal** belongs to a **Match** and was scored by a **Player**

```csharp
// Entities/Team.cs
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string Stadium { get; set; } = "";
    public int FoundedYear { get; set; }
    public string? LogoUrl { get; set; }

    // Navigation properties
    public List<Player> Players { get; set; } = new();
    public List<Match> HomeMatches { get; set; } = new();
    public List<Match> AwayMatches { get; set; } = new();
}
```

```csharp
// Entities/Player.cs
public enum Position { Goalkeeper, Defender, Midfielder, Forward }

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public Position Position { get; set; }
    public int JerseyNumber { get; set; }
    public DateTime DateOfBirth { get; set; }

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public List<Goal> Goals { get; set; } = new();
}
```

```csharp
// Entities/Match.cs
public class Match
{
    public int Id { get; set; }
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public DateTime MatchDate { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public string Venue { get; set; } = "";
    public string Season { get; set; } = "";

    public Team HomeTeam { get; set; } = null!;
    public Team AwayTeam { get; set; } = null!;
    public List<Goal> Goals { get; set; } = new();
}
```

```csharp
// Entities/Goal.cs
public class Goal
{
    public int Id { get; set; }
    public int MatchId { get; set; }
    public int PlayerId { get; set; }
    public int Minute { get; set; }
    public bool IsOwnGoal { get; set; }
    public bool IsPenalty { get; set; }

    public Match Match { get; set; } = null!;
    public Player Player { get; set; } = null!;
}
```

### DbContext with Fluent API

```csharp
// SoccerDbContext.cs
public class SoccerDbContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Goal> Goals => Set<Goal>();

    public SoccerDbContext(DbContextOptions<SoccerDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Match has two FK to Team — must configure manually
        builder.Entity<Match>()
            .HasOne(m => m.HomeTeam)
            .WithMany(t => t.HomeMatches)
            .HasForeignKey(m => m.HomeTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Match>()
            .HasOne(m => m.AwayTeam)
            .WithMany(t => t.AwayMatches)
            .HasForeignKey(m => m.AwayTeamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

**Key decision:** The Match entity has two foreign keys to Team (home and away). EF Core can't resolve this automatically, so we use Fluent API with `OnDelete(DeleteBehavior.Restrict)` to prevent cascade delete conflicts.

---

## Step 3: Logic Layer

Services encapsulate all business logic and data access queries. Controllers never touch DbContext directly.

### Service Pattern

Each service follows the same pattern:
1. Inject `SoccerDbContext` via constructor
2. Expose async methods for CRUD operations
3. Use `Include()` for eager loading related data
4. Return entities or DTOs

```csharp
// Services/StatsService.cs (the most interesting one)
public class StatsService
{
    private readonly SoccerDbContext _db;

    public StatsService(SoccerDbContext db) => _db = db;

    public async Task<List<LeagueTableEntry>> GetLeagueTableAsync()
    {
        var teams = await _db.Teams.ToListAsync();
        var matches = await _db.Matches.ToListAsync();

        return teams.Select(t =>
        {
            var home = matches.Where(m => m.HomeTeamId == t.Id);
            var away = matches.Where(m => m.AwayTeamId == t.Id);

            int wins = home.Count(m => m.HomeScore > m.AwayScore)
                     + away.Count(m => m.AwayScore > m.HomeScore);
            int draws = home.Count(m => m.HomeScore == m.AwayScore)
                      + away.Count(m => m.HomeScore == m.AwayScore);
            int losses = home.Count(m => m.HomeScore < m.AwayScore)
                       + away.Count(m => m.AwayScore < m.HomeScore);
            int gf = home.Sum(m => m.HomeScore) + away.Sum(m => m.AwayScore);
            int ga = home.Sum(m => m.AwayScore) + away.Sum(m => m.HomeScore);

            return new LeagueTableEntry
            {
                TeamId = t.Id, TeamName = t.Name,
                Played = wins + draws + losses,
                Wins = wins, Draws = draws, Losses = losses,
                GoalsFor = gf, GoalsAgainst = ga,
                GoalDifference = gf - ga,
                Points = wins * 3 + draws
            };
        })
        .OrderByDescending(e => e.Points)
        .ThenByDescending(e => e.GoalDifference)
        .ThenByDescending(e => e.GoalsFor)
        .ToList();
    }
}
```

### Dependency Injection Extension

```csharp
// DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddLogicServices(this IServiceCollection services)
    {
        services.AddScoped<TeamService>();
        services.AddScoped<PlayerService>();
        services.AddScoped<MatchService>();
        services.AddScoped<StatsService>();
        return services;
    }
}
```

**Why extension methods?** Each layer registers its own services. The Server's `Program.cs` stays clean — just `builder.Services.AddLogicServices()`.

---

## Step 4: Server (API) Layer

The Server is the composition root. It wires up EF Core, registers services, and exposes REST endpoints.

### Program.cs — The Composition Root

```csharp
var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<SoccerDbContext>(options =>
    options.UseSqlite("Data Source=soccer.db"));

// Business logic
builder.Services.AddLogicServices();

// API
builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Auto-create DB + seed on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SoccerDbContext>();
    db.Database.EnsureCreated();
    // ... seed data
}

app.UseCors();
app.MapControllers();
app.Run();
```

### Controller Pattern

Controllers are thin. They delegate everything to services:

```csharp
[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly StatsService _stats;

    public StatsController(StatsService stats) => _stats = stats;

    [HttpGet("league-table")]
    public async Task<IActionResult> GetLeagueTable()
        => Ok(await _stats.GetLeagueTableAsync());

    [HttpGet("top-scorers")]
    public async Task<IActionResult> GetTopScorers()
        => Ok(await _stats.GetTopScorersAsync());

    [HttpGet("player/{id}")]
    public async Task<IActionResult> GetPlayerStats(int id)
    {
        var stats = await _stats.GetPlayerStatsAsync(id);
        return stats is null ? NotFound() : Ok(stats);
    }
}
```

---

## Step 5: Client (Blazor) Layer

The Client is a standalone Blazor app that communicates with the Server via HTTP.

### API Client Service

```csharp
public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http) => _http = http;

    public async Task<List<Team>> GetTeamsAsync()
        => await _http.GetFromJsonAsync<List<Team>>("api/teams") ?? new();

    public async Task<List<LeagueTableEntry>> GetLeagueTableAsync()
        => await _http.GetFromJsonAsync<List<LeagueTableEntry>>("api/stats/league-table") ?? new();

    // ... etc
}
```

### Registration

```csharp
// Program.cs
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5100")
});
builder.Services.AddScoped<ApiClient>();
```

**Key point:** The Client has zero knowledge of Entity Framework, SQLite, or the database. It only knows HTTP + JSON. This is the power of the layered architecture — swap the API for a different backend and the Client doesn't change.

---

## Step 6: Running the Application

### Start the Server (Terminal 1)

```powershell
cd SoccerStats.Server
dotnet run
# Listening on http://localhost:5100
```

### Start the Client (Terminal 2)

```powershell
cd SoccerStats.Client
dotnet run
# Listening on http://localhost:5200
```

Open http://localhost:5200 to see the dashboard.

---

## Key Takeaways

1. **Separation of concerns** — Each project has one job. Database defines data. Logic processes it. Server exposes it. Client displays it.

2. **Dependency direction** — Dependencies flow downward. Client → Server → Logic → Database. Never the reverse.

3. **Testability** — You can unit test Logic services by mocking DbContext. You can test Controllers by mocking services. You can test the Client by mocking HttpClient.

4. **Swappability** — Want PostgreSQL instead of SQLite? Change one line in Server's `Program.cs`. Want a React frontend? The API stays identical.

5. **Team scalability** — Backend devs work on Server + Logic + Database. Frontend devs work on Client. They agree on the API contract and work independently.

---

*Built with .NET 10, Entity Framework Core, Blazor, and SQLite.*
