# 🏛️ Architectural Constitution: API Layer Blueprint

## 1. Executive Summary & Layer Purpose

The API / Presentation Layer is the absolute outermost boundary of our Clean Architecture. It is the "bilingual translator" of our system. Its sole, fundamental purpose is to accept requests from the hostile outside world (via HTTP/REST, SignalR WebSockets, or Blazor UI interactions), translate those diverse payloads into rigid Application Commands/Queries, push them into MediatR, and then seamlessly translate the internal Domain results back into appropriate HTTP status codes or visual render states.

It is absolutely devoid of business logic, database querying logic, and authentication cryptography. The API layer is completely "dumb"; it relies entirely on the Application layer to perform the actual orchestration of the system. If business rules change, this layer should theoretically remain completely untouched.

---

## 2. Dependency Rules & Boundaries

### Inward Pointing Dependencies

The API Layer depends on exactly three internal rings, adhering strictly to the Dependency Inversion Principle:

1. **Contracts Layer:** To understand the shape of incoming JSON requests (e.g., `CreateCustomerRequest`) and outgoing responses (`CustomerDto`).
2. **Application Layer:** To instantiate system operations (Commands, Queries) and resolve bridging interfaces like cross-cutting `IUser`.
3. **Infrastructure Layer:** **ONLY** strictly at the composition root (`Program.cs`) to invoke `services.AddInfrastructure(configuration)` and establish the systemic pipeline. Controllers and Endpoints MUST NEVER reference Infrastructure classes or Data Contexts directly.

### Outward Pointing Dependencies

**Nothing.** The API Layer is the absolute terminus of the application. No other layer in the solution references the API Layer. It is purely an execution host.

---

## 3. Directory Structure & Anatomy

Through Forensic Analysis of the codebase, the Presentation layer maintains a complex, highly-segregated directory structure supporting both native UI and dual-HTTP protocols.

```text
src/ECommerce.Api/
├── Components/         # Blazor Server/WebAssembly UI shell implementations (App.razor)
├── Controllers/        # Legacy / MVC-based API routing (Dual-Routing Strategy)
│   ├── ApiController.cs
│   ├── CustomersController.cs
│   ├── DashboardController.cs
│   └── ...
├── Endpoints/          # Modern Minimal API routing (Dual-Routing Strategy)
│   ├── CustomerEndpoints.cs
│   ├── IdentityEndpoints.cs
│   └── ...
├── Extensions/         # Extension methods for HTTP Result mapping (ProblemExtensions.cs)
├── Infrastructure/     # Cross-cutting API Middlewares (RequestLogContextMiddleware.cs)
├── OpenApi/
│   └── Transformers/   # OpenAPI configuration transformers
├── Properties/
│   └── launchSettings.json # Multi-environment startup configurations
├── Services/           # Context resolution (CurrentUser.cs)
├── wwwroot/            # Static Web Assets (CSS, JS)
├── appsettings.json    # Application configuration (Serilog, Caching, JWT Params)
├── ECommerce.Api.http  # Native IDE REST testing endpoints
├── DependencyInjection.cs
└── Program.cs          # The Absolute Composition Root
```

---

## 4. Core Architectural Mechanics

Based on microscopic, file-by-file analysis of the ingested codebase, the following advanced, enterprise-grade mechanics govern our API surface.

### 4.1. Hybrid UI & API Hosting (Blazor Integration)

Unlike traditional pure-REST architectures that isolate frontends (e.g., React/Angular/Flutter) into completely disjointed servers, this API project acts as a **Hybrid Host**. It simultaneously exposes JSON endpoints _and_ renders WebAssembly interactable components via Microsoft Blazor natively.

**The Strategy:**
In `Program.cs`, the API registers:

```csharp
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
```

And in the pipeline mapping, it mounts the root application component:

```csharp
app.MapRazorComponents<App>().AllowAnonymous()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ECommerce.Client._Imports).Assembly);
```

By inspecting `Components/App.razor`, we observe the `Routes` component utilizing the `InteractiveWebAssemblyRenderMode`. This architectural decision allows the application to directly serve a highly interactive frontend from the exact same server that holds the API, maintaining shared Domain logic (via the `Contracts` project) while eliminating cross-origin configuration overhead and connection latency during initial loads.

### 4.2. Dual-Routing Standard (Controllers + Minimal APIs)

This system adopts a highly specific **Dual-Routing Standard**, deliberately supporting both traditional MVC Controllers and highly optimized Minimal APIs natively side-by-side using `Asp.Versioning`.

**The Rule of Coexistence:**

- **MVC Controllers** (`[ApiController]`) are utilized for complex endpoints. The ingested architecture provides dedicated controllers for `Customers`, `Dashboard`, `Identity`, `Invoices`, `Labors`, `RepairTasks`, `Settings`, and `WorkOrders`. All of these inherit from a proprietary `ApiController.cs` base class which overrides validation handling natively.
- **Minimal APIs** (`app.MapGroup()`) represent the modernization trajectory. The architecture mirrors the MVC tree entirely with `CustomerEndpoints`, `IdentityEndpoints`, `WorkOrderEndpoints`, etc. Minimal APIs are perfectly suited for high-throughput, microservice-style domain commands (e.g., standard CRUD operations) with drastically reduced memory allocation overhead.

Both routing strategies enforce rigid API versioning natively, demonstrating an enterprise migration away from MVC towards static Minimal APIs without dropping legacy consumer support.

**Example Minimal API Registration (`IdentityEndpoints.cs`):**

```csharp
public static void MapTokenEndpoints(this IEndpointRouteBuilder app, Asp.Versioning.Builder.ApiVersionSet apiVersionSet)
{
    var endpoints = app.MapGroup("/identity");

    endpoints.MapPost("/token/generate", GenerateToken)
        .WithName("GenerateToken")
        .Produces<TokenResponse>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
}
```

### 4.3. Deep OpenAPI Customization (Transformers)

Configuring Swagger dynamically via nested lambdas inside `Program.cs` pollutes the composition root terribly. Instead, this architecture heavily leverages native `IOpenApiDocumentTransformer` and `IOpenApiOperationTransformer` implementations inside the `OpenApi/Transformers` directory to manipulate the generated JSON definitions securely.

1. **`VersionInfoTransformer.cs`**: Injected natively to rewrite the document title and version parameters gracefully.
2. **`BearerSecuritySchemeTransformer.cs`**: Programmatically adds the "Bearer / JWT" HTTP specification globally into the OpenAPI Component scheme without relying on third-party Swashbuckle options.
3. **`BearerSecurityOperationTransformer.cs`** (CRITICAL MECHANIC):
   This transformer utilizes advanced Reflection to inspect endpoint metadata natively:

```csharp
var hasAuthorize = metadata.OfType<AuthorizeAttribute>().Any();
var hasAllowAnonymous = metadata.OfType<AllowAnonymousAttribute>().Any();

if (!hasAuthorize || hasAllowAnonymous) return Task.CompletedTask;

operation.Security.Add(new OpenApiSecurityRequirement { ... });
```

This forces the Swagger UI to render the "Lock" padlock icon ONLY on endpoints that actively require JWTs!

### 4.4. Identity Resolution (The `CurrentUser` Service)

The inner Application Layer defines an `IUser` interface to retrieve the currently authenticated actor's Identity, but the Application Layer has absolute zero knowledge of HTTP Contexts, Headers, or JSON Web Tokens.

**The Mechanics:**
The API layer fulfills this crucial contract by implementing a proxy `CurrentUser` service inside the `Services/` directory. It statically injects `IHttpContextAccessor` to bridge the gap, parsing the decoded JWT natively attached to the Context by the ASP.NET Authentication middleware.

```csharp
using System.Security.Claims;
using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Api.Services;

// This service is registered as Scoped in DependencyInjection.cs
public class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
{
    // Extracts the user ID securely from the JWT payload
    // eliminating the need to pass 'UserId' redundantly in every JSON request payload
    public string? Id => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
}
```

### 4.5. Universal Error Mapping (The Domain-to-HTTP Translator)

The Application Layer never throws exceptions for business logic; it returns a generic `Result<T>` containing a strong `Error` record mapping to an `ErrorKind`. The API Layer uses powerful extension methods (`ProblemExtensions.cs` and `ApiController.cs`) to dynamically map these domain states into perfect, RFC 7807 compliant `application/problem+json` envelopes.

```csharp
public static class ProblemExtensions
{
    public static IResult ToProblem(this List<Error> errors)
    {
        if (errors.All(error => error.Type == ErrorKind.Validation))
        {
            var errorsDict = errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            // Maps to standard 400 Bad Request with a dictionary of failing inputs
            return Results.Json(new ValidationProblemDetails(errorsDict) { Status = 400 }, statusCode: 400);
        }

        var statusCode = errors[0].Type switch
        {
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Unauthorized => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError,
        };

        return Results.Problem(statusCode: statusCode, title: errors[0].Description);
    }
}
```

### 4.6. Exception Handling (`GlobalExceptionHandler`) & Context Middlewares

For strictly unhandled system panics (out of memory, database connection dropped, null reference exceptions), we implement ASP.NET Core 8's native `IExceptionHandler` via `Infrastructure/GlobalExceptionHandler.cs`. This ensures fatal crashes return sterile `application/problem+json` formatting rather than HTML stack traces, shielding server intervals from exposure.

Furthermore, we utilize `RequestLogContextMiddleware` to inject the unique HTTP request `TraceIdentifier` directly into the Serilog `LogContext`, ensuring every log emitted during a request lifecycle is centrally traceable.

```csharp
public class RequestLogContextMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext httpContext)
    {
        // Pushes TraceIdentifier into context so Serilog attaches it to all inner logs
        using (LogContext.PushProperty("CorrelationId", httpContext.TraceIdentifier))
        {
            return next(httpContext);
        }
    }
}
```

### 4.7. AppSettings & Multi-Environment Configuration

Forensic analysis of `appsettings.json` and `launchSettings.json` reveals deep configuration hooks:

- **Serilog Definitions**: Logging overrides natively writing to both `Console` and external remote telemetry servers (e.g., `Seq` at `http://ops.seq:5341`) utilizing `WithMachineName` and `WithThreadId` enrichers.
- **Launch Profiles**: The IDE relies on complex profiles handling `https`, `http`, `IIS Express`, and fully detached `Docker` orchestrations, ensuring immediate cross-platform developer readiness.
- **Cache Directives**: `LocalCacheExpirationInMins`, `DistributedCacheExpirationMins` strictly controlled via remote configuration without hardcoding constants.

### 4.8. HTTP (.http) Native Testing Files

The repository strictly rejects total reliance on heavy, out-of-band testing environments like Postman. Instead, it relies natively on `.http` files (e.g., `Identity.http`, `ECommerce.Api.http`) located precisely next to the API host tree.

**Architectural Rule:**
All new endpoints MUST be verifiable via the native IDE `.http` clients. This ensures testing suites are version-controlled strictly alongside the codebase branch state. Developers can mock headers (`POST {{baseUrl}}/token/generate`), inject payloads natively, and debug seamlessly.

### 4.9. Advanced Middleware Pipeline Ordering (`DependencyInjection.cs`)

Security, Telemetry, and Stability dictate the exact chronological execution of middlewares. The API layer implements an incredibly explicit, unchangeable sequence via the `UseCoreMiddlewares()` extension block:

1. `UseExceptionHandler()` - Must literally catch unhandled panics first before rendering responses.
2. `UseStatusCodePages()` - Traps standard status code fallbacks.
3. `UseHttpsRedirection()` - Bounces insecure connections before processing logic.
4. `UseSerilogRequestLogging()` - Early trap to track total request cycle duration exactly.
5. `UseCors()` - Must execute before Authentication to process preflight OPTIONS requests natively.
6. `UseRateLimiter()` - Pre-Authentication. Protects against DDOS attacks and brute-force Auth looping using the `SlidingWindowLimiter` (max 100 reqs/min).
7. `UseAuthentication()` - Decodes JWT payload.
8. `UseAuthorization()` - Examines Role allocations.
9. `UseOutputCache()` - Post-Authorization caching to prevent cross-tenant data leaks in centralized caches.

---

## 5. Anti-Patterns & Rejection Criteria

### Immediate PR Rejection Checklist for the API Layer

1. 🚨 **Business Logic / Conditions:**
   - **The Wrong Way:** Checking `if(dto.Price < 0)` or iterating lists inside the Controller/Endpoint.
   - **Why it's rejected:** The API handles protocol translation exclusively. Universal model verification strictly belongs in the Application layer `ValidationBehavior<T>`.
2. 🚨 **Direct Infrastructure Interactions:**
   - **The Wrong Way:** Injecting `AppDbContext` or `SignInManager<AppUser>` directly into a Controller/Endpoint.
   - **Why it's rejected:** Bypasses Application Layer CQRS Pipelines, Interceptors, Telemetry, and invalidates architectural decoupling.
3. 🚨 **Returning Raw Domain Entities:**
   - **The Wrong Way:** Returning a Domain `Customer` entity directly via `Results.Ok(Customer)`.
   - **Why it's rejected:** Openly exposes total internal database schemas and relational navigation properties. You must ALWAYS map to and return a `Contracts` layer DTO to shelter internal refactoring from external clients.
4. 🚨 **Swallowing Exceptions:**
   - **The Wrong Way:** using `try { } catch { return StatusCode(500); }` arbitrarily inside Endpoints.
   - **Why it's rejected:** The Global `IExceptionHandler` catches infrastructural failures automatically. Do not write localized catch blocks. Ensure the Domain returns proper `Error` structs natively.

---

## 6. The Composition Root & DI Registration (Program.cs)

The `Program.cs` file is the sole Composition Root of the entire distributed architecture. It is entirely stripped of proprietary logic, simply connecting the sprawling Dependency Injection registrations from the three inner rings recursively.

```csharp
var builder = WebApplication.CreateBuilder(args);

// The Full Clean Architecture Registration Stack
builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// Overrides the .NET default logger with Serilog entirely.
builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Registers the manipulated OpenApi payload
    app.MapOpenApi();
    app.UseSwaggerUI(...);

    // An alternative High-Performance API interface
    app.MapScalarApiReference();

    // Secure Migrations execution, abstracting Entity Framework hooks
    await app.InitialiseDatabaseAsync();
if (app.Environment.IsDevelopment())
{
    // Registers the manipulated OpenApi payload
    app.MapOpenApi();
    app.UseSwaggerUI(...);

    // An alternative High-Performance API interface
    app.MapScalarApiReference();

    // Secure Migrations execution, abstracting Entity Framework hooks
    await app.InitialiseDatabaseAsync();
}

// Executes exact chronological security & routing pipe mapped previously
app.UseCoreMiddlewares(builder.Configuration);

app.MapControllers(); // Wires up MVC

// Mounts Blazor Components natively into the DOM
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ECommerce.Client._Imports).Assembly);

// Maps native SignalR Websocket pipelines
app.MapHub<OrderHub>("/hubs/orders");

app.Run();
```
