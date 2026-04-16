---
agent: agent
description: Scaffold a new ASP.NET Core API endpoint following project conventions.
model: GPT-4o (copilot)
tools: [execute, read, edit, search, web, agent, todo]
---

# Add API Endpoint

Scaffold a complete, production-ready ASP.NET Core API endpoint for the feature described below.

## What to create

Given the endpoint description: **${input:endpointDescription}**

Generate all of the following:

### 1. Request / Response Models
- Create a request DTO and a response DTO in `src/api/Models/` (or the models folder for the API project).
- Use `record` types with init-only properties.
- Annotate required fields with `[Required]` and add `[StringLength]` / `[Range]` where appropriate.
- Do not reuse domain model types as DTOs.

### 2. Endpoint / Controller
- Prefer **minimal API** route handlers registered in a dedicated extension method (`MapXxxEndpoints()`).
- If the project uses controllers, create a new `[ApiController]` class in `src/api/Controllers/`.
- Use the correct HTTP verb and a RESTful route (`GET /resource`, `POST /resource`, `PUT /resource/{id}`, `DELETE /resource/{id}`).
- Return typed `Results<T1, T2>` (minimal API) or `ActionResult<T>` (controller) — never return `object` or untyped `IActionResult` alone.
- Include `[ProducesResponseType]` annotations (or `TypedResults`) for all response codes (200/201, 400, 404, etc.).

### 3. Service Interface & Implementation
- Define an `I<Feature>Service` interface and a concrete implementation.
- Register the service with the DI container (`builder.Services.AddScoped<I<Feature>Service, <Feature>Service>()`).
- Keep business logic in the service; keep the endpoint/controller thin.

### 4. xUnit Tests
- Create `src/test/<Feature>EndpointTests.cs` (or `<Feature>ControllerTests.cs`).
- Use a fake/stub implementation of `I<Feature>Service` — do **not** use a mocking framework.
- Cover: happy path, validation failure (400), not-found (404), and any edge cases relevant to the feature.
- Follow the `MethodUnderTest_Scenario_ExpectedResult` naming convention.

## Constraints
- Target framework: **net10.0**
- Do not suppress nullable warnings.
- Follow C# naming conventions: PascalCase for types/members, camelCase for locals.
- Do not add logging, caching, or auth unless explicitly requested.
