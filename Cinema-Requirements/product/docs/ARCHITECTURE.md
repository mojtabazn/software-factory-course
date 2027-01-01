# Architecture

.NET 11, one Blazor Server application, one SQLite file.

```text
Cinema.Web   pages and components (Blazor Server)
   |    \
   |     Cinema.Data   EF Core, SQLite, migrations
   |    /
Cinema.Core  rules and use cases. No dependencies.
```

| Project | Contains | May not |
|---------|----------|---------|
| `Cinema.Core` | entities, rules, use cases, and the interfaces they need | know EF Core, Blazor or SQLite |
| `Cinema.Data` | `CinemaDbContext`, configurations, migrations, the implementation of the interfaces | contain rules of the cinema |
| `Cinema.Web` | pages, components, sign-in, start-up | contain rules, or use `CinemaDbContext` in a page |

## Decisions

- **No separate web API.** Blazor Server runs on the server, so a page calls a use case directly. An API comes when a second client needs one.
- **Folders by subject** (`Movies`, `Shows`, `Bookings`), not by kind (`Services`, `Models`).
- **No interface without a reason.** `Cinema.Core` has one where it needs data. That is the reason.
- **No generic repository, no mediator, no mapper package.**
- **`IDbContextFactory`** creates a context for each operation, because a Blazor Server page lives longer than one request.

## Tests

| Project | Tests | With |
|---------|-------|------|
| `Cinema.Core.Tests` | rules | plain objects, and a fixed clock |
| `Cinema.Data.Tests` | queries and constraints | a real SQLite file in a temporary folder. No in-memory provider |
| `Cinema.Web.Tests` | components | bUnit |

Tests never use the real clock, and no test needs another one to run first.
