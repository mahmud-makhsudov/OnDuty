# 0002. Clean Architecture with CQRS

- **Status:** Accepted; the separate anonymous DTOs are superseded by [0003](0003-restaurants-only-for-approved-users.md)
- **Date:** 2026-11-30
- **Supersedes:** the "Code structure" row and the "Architecture" alternatives of [0001](0001-tech-stack.md)

## Context

[0001](0001-tech-stack.md) chose a plain three-project layering (`Api` → `Infrastructure` → `Core`) and rejected Clean Architecture with CQRS as too much ceremony. Two things changed that:

- **Use cases had no home.** Business rules live in `Core`, but the flows around them ("load the week's draft shifts, check them for overlaps, publish them, queue the notification emails, save") would have been written in API endpoints against EF Core. That code couldn't be tested without a database and would grow as admin features are added.
- **Growth.** Four restaurants may adopt the app, and the admin side (schedule drafts, publishing, notifications, invitations) is where most of the code will be. A structure that keeps each use case small and separate avoids a rewrite later.

## Decision

**Projects and dependencies.** Dependencies point inward only:

| Project | Holds | References |
| --- | --- | --- |
| `OnDuty.Domain` | Entities (`Restaurant`, `Manager`, `Shift`) and pure business rules (on-duty calculation, opening and closing roles) | nothing |
| `OnDuty.Application` | Use cases as commands and queries, DTOs, validators, and the interfaces it needs from the outside (`IAppDbContext`, email, file storage, current user) | Domain |
| `OnDuty.Persistence` | `AppDbContext` (implements `IAppDbContext`), EF Core configurations, migrations | Application |
| `OnDuty.Infrastructure` | Outside services: email, blob storage, current user, authorization handlers | Application |
| `OnDuty.Api` | Minimal API endpoints, error mapping, `Program.cs` (the only place everything is wired together) | Application, Persistence, Infrastructure |

**CQRS.** `Application` is organised by feature (`Shifts/Commands`, `Shifts/Queries`, `DTOs`, `Validators`). Each use case is one file holding its command or query and its handler. Commands change state; queries only read and never modify. Both use the same database; there are no separate read and write stores.

**Supporting choices:**

- **Mediator** (martinothamar/Mediator, MIT) dispatches commands and queries, with pipeline behaviors for cross-cutting concerns. Its source generator wires handlers at build time and reports a missing handler as a build warning (an error with `TreatWarningsAsErrors`).
- **FluentValidation** checks *input* in a validation pipeline behavior before a handler runs. The domain still protects its own *invariants* (for example, a shift must end after it starts) in constructors and methods.
- **`IAppDbContext`** exposes the `DbSet`s handlers need. Handlers query EF Core directly; there is no repository layer on top (consistent with 0001).
- **A result type with error kinds** (`NotFound`, `Conflict`, `Validation`, `Forbidden`). Handlers return results, not HTTP status codes; only `OnDuty.Api` maps them to `ProblemDetails` responses, in one place.
- **Mapping by hand** with small extension methods (`shift.ToDto()`). Anonymous and approved-staff DTOs are separate types, so it's visible in code that anonymous responses never contain phone numbers or photos.
- **Minimal APIs** with route groups per feature. An endpoint reads the request, sends a command or query, and maps the result.
- **A rich domain model.** Entities validate themselves in their constructors and keep their setters private, so they change state only through their own methods, never through public setters. Rules that involve several entities at once (who is on duty, who opens and closes) live in pure domain services in `OnDuty.Domain`.

## Alternatives considered

- **Keep the layering from 0001:** the least code, but use cases end up in endpoints, tied to EF Core and HTTP.
- **Application referencing the `DbContext` directly (no `IAppDbContext`):** a common simplification, but it makes the use-case layer depend on a specific persistence project, which breaks the dependency rule.
- **A repository per aggregate instead of `IAppDbContext`:** keeps EF Core out of `Application` entirely, but needs an interface method for every query and hides EF Core's querying power. Worth it for strict Domain-Driven Design, which this app doesn't need. The trade-off accepted here is that `Application` references the EF Core package (not PostgreSQL or the Persistence project).
- **MediatR:** the best-known mediator, but commercially licensed since v13. Its free community tier doesn't cover work for a client above the revenue threshold, which could apply if the restaurant corporation adopts the app. Mediator has the same shape (requests, handlers, pipeline behaviors) under MIT.
- **Hand-written handler interfaces without a mediator:** no dependency, but pipeline behaviors would have to be built by hand.
- **AutoMapper or Mapperly:** AutoMapper is commercially licensed and reports mapping mistakes at runtime. Mapperly is free and checks at build time, but with fewer than twenty mappings, hand-written mapping is clearer and keeps the anonymous/staff split explicit.
- **Controllers:** familiar, but add nothing when each endpoint is one line that sends a request. Minimal APIs remain the choice from 0001.

## Consequences

- **Easier:** each use case is one file that can be read and tested on its own; adding a feature means adding files, not changing existing ones; validation, logging and error mapping happen in one place; the domain rules stay free of frameworks.
- **Harder:** more files per feature (command, handler, validator, DTO), more projects to keep in sync, and a mediator between endpoints and handlers that new readers must learn.
- **Revisit if:** the admin side grows complex enough that strict Domain-Driven Design (aggregates and repositories) pays off, or reads need to scale separately from writes.
