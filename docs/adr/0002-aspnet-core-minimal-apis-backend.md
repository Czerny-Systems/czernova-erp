# ADR 0002: ASP.NET Core minimal APIs backend

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Business rules need a typed, layered, testable home with first-class validation and middleware.

## Decision

C# ASP.NET Core minimal APIs, layered Endpoints/Services/Domain/Data/Dtos/Validation/Middleware/Configuration.

## Consequences

Clear rule ownership; xUnit testability; compile status must be verified with a real .NET SDK (see honesty notes).

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
