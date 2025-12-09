# Fluxo

Fluxo is a small, opinionated, **use case–first** library for .NET.

It helps you:

- Model your application as `IUseCase<TCommand, TResult>`
- Keep domain logic clean with **ports** (`[Port]` interfaces) and **adapters** (`[Adapter]` classes)
- Plug in cross-cutting concerns via `IUseCaseBehavior<TCommand, TResult>` (logging, validation, transactions, etc.)
- Optionally expose use cases as HTTP endpoints via `Fluxo.AspNetCore`

## Packages

- `Fluxo` – core primitives (attributes, pipeline, scanning).
- `Fluxo.AspNetCore` – ASP.NET Core integration (DI + Minimal API endpoint mapping).

## Quick Start

1. Install packages:

```bash
dotnet add package Fluxo
dotnet add package Fluxo.AspNetCore
