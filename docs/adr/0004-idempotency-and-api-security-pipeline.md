# ADR-0004: Idempotency and API Security Pipeline

- **Status:** Accepted
- **Date:** 2026-12-13
- **Scope:** `Finex.API`, `Finex.Application`, `Finex.Infrastructure`, `HmacSignatureHelper`

## Context

The Finex API exposes two distinct mutating workloads with different trust and retry semantics:
1. **Plant-to-WMS Machine Ingestion (`POST /api/production-shifts/reports`):** Automated production lines and external callers submit shift reports containing SSCC pallet/carton hierarchies (`ShiftProductionReportDto`). Without cryptographic payload verification, bounded streaming, clock-skew bounds, and nonce tracking, an attacker or misconfigured client could tamper with quantities, replay shift submissions, or exhaust server memory.
2. **Client-Driven Master-Data & Topology Creation (`ProductsController.Create`, `WarehousesController.Create`, `CreateZone`, `CreateAisle`, `CreateRack`, `BulkGenerateBins`):** Interactive or retried HTTP `POST` calls can arrive twice during network timeouts or race against SQL Server unique indexes (`UX_Products_Sku`, `UX_Warehouses_Code`), requiring deterministic idempotent replay (`Idempotency-Key`) rather than duplicate `409 Conflict` failures.

## Decision

The API combines an ordered ASP.NET Core middleware pipeline in `backend/Finex/Finex.API/Program.cs` with two specialized idempotency/replay mechanisms:

### 1. Exact HTTP Pipeline Execution Order (`Program.cs`)

1. `HardenFinexServerHost()` (`SecurityHeadersExtensions.cs`): Disables Kestrel `Server` response header (`options.AddServerHeader = false`).
2. `UseFinexSecurityHeaders(allowCrossSiteFrontend: false)`: Injects `Cache-Control: no-store, no-cache, must-revalidate` and `Pragma: no-cache` on response starting, applies `NetEscapades.AspNetCore.SecurityHeaders` (`1.3.1`) default API security headers, strips `X-Powered-By`, `X-AspNet-Version`, `X-AspNetMvc-Version`, sets `Cross-Origin-Resource-Policy: same-site`, adds 2-year HSTS in non-Development environments, and applies a relaxed CSP for `/scalar` and `/openapi` in Development.
3. `UseExceptionHandler()` -> `GlobalExceptionHandler` (`Finex.API/Middlewares/GlobalExceptionHandler.cs`): Maps client-aborted `OperationCanceledException` to `499`, `BadHttpRequestException` to its `4xx` status, `TimeoutException` to `504`, and unhandled exceptions to `500` RFC 7807 `ProblemDetails` enriched with `traceId` (`ProblemDetailsExtensions.cs`) and stripped of `exception`/`stackTrace` outside Development.
4. `UseHttpsRedirection()`
5. `UseStatusCodePages()`
6. `UseFinexRequestLogging()` (`RequestLoggingExtensions.cs`): Serilog request logging with `RemoteIpClass` (`/24` masked IPv4) and `IdempotencyKeyPresent` enrichment on `>= 400` responses.
7. `[Development only]` `MapOpenApi()` and `MapScalarApiReference()`
8. `UseRouting()`
9. `UseAuthorization()` (no authentication scheme or `[Authorize]` policy is currently configured; `ProductionShiftsController.cs` line 182 contains a pending `TODO` for JWT RBAC)
10. `UseWhen(context => context.GetEndpoint()?.Metadata.GetMetadata<RequireHmacSignatureAttribute>() is not null, branch => branch.UseMiddleware<ApiSecurityMiddleware>())`
11. `MapControllers()` (registers global `FluentValidationActionFilter` returning `400 Bad Request` `ValidationProblemDetails`)

### 2. Transport-Level HMAC-SHA256 & Replay Protection (`ApiSecurityMiddleware`)

Endpoints decorated with `[RequireHmacSignature]` (`Finex.API/Security/RequireHmacSignatureAttribute.cs`) pass through `ApiSecurityMiddleware` (`Finex.API/Middlewares/ApiSecurityMiddleware.cs`):
- Rejects non-`POST` requests with `405 Method Not Allowed` (`Allow: POST`).
- Requires single non-empty `X-Timestamp`, `X-Signature`, and `X-Idempotency-Key` (strictly hyphenated `Guid` format `"D"`), rejecting missing/malformed headers with `401 Unauthorized`.
- Enforces timestamp drift within `ApiSecurityOptions.AllowedClockSkewSeconds` (`60s` in `Finex.API/appsettings.json`; code default `180s`, `[Range(10, 600)]`), rejecting expired timestamps with `408 Request Timeout`.
- Enforces `MaxPayloadBytes` (`1,048,576` bytes in `appsettings.json`; code default `5 MiB`) using `EnableBuffering` and `ReadBoundedStreamAsync`, rejecting oversized payloads with `413 Payload Too Large`.
- Verifies constant-time HMAC-SHA256 (`CryptographicOperations.FixedTimeEquals` in `HmacSignatureUtility.TryVerifyDualKey`) against `CurrentSecret` and optional `PreviousSecret` (validated on startup by `ApiSecurityOptionsValidator` to be `>= 32` chars) over `{method}\n{pathAndQuery}\n{timestamp}\n{idempotencyKey}\n` + raw `bodyBytes`.
- Claims the nonce via `FusionCacheReplayProtectionStore.TryConsumeNonceAsync` under key `hmac_nonce:{normalizedIdempotencyKey}` with TTL `AllowedClockSkewSeconds * 2` (`120s` under `appsettings.json`) and `SetFailSafe(false)`. Duplicate or concurrent nonces return `401 Unauthorized`.
- Buffers the downstream response in `BoundedMemoryStream(MaxResponseBytes)` (code default `5 MiB`, returning `500` on overflow) and writes `X-Response-Signature` over `{timestamp}\n{idempotencyKey}\n{statusCode}\n` + `responseBodyBytes`.

### 3. Application-Level Payload Idempotency (`Idempotency-Key`)

`ProductsController.Create` (`POST /api/catalog/products`) and five write actions on `WarehousesController` (`POST /api/warehouses`, `zones`, `aisles`, `racks`, `bins/bulk-generate`) accept an optional `Idempotency-Key` header (`<= 128` chars matching `[A-Za-z0-9._-]`; invalid keys return `400 Bad Request`). `ProductService` (`ProductFingerprintService`) and `WarehouseService` hash the caller's actor scope (`ClaimTypes.NameIdentifier` or `"anonymous"`) and canonical request payload using SHA-256, then check `FusionCache` (`*:idem:{actorScope}:{key}`, `24h` TTL):
- Matching key + matching SHA-256 fingerprint returns the cached DTO (`200`/`201`).
- Matching key + mismatched SHA-256 fingerprint returns `409 Conflict` (`*.IdempotencyKeyReused`).
- Concurrent `DbUpdateException` unique-constraint races re-query the idempotency cache before returning `409 Conflict`.

```mermaid
sequenceDiagram
    participant C as "Plant / Client"
    participant M as "ApiSecurityMiddleware"
    participant R as "FusionCacheReplayProtectionStore"
    participant F as "FluentValidationActionFilter"
    participant S as "ProductionShiftService"
    C->>M: "POST /api/production-shifts/reports (X-Timestamp, X-Signature, X-Idempotency-Key)"
    M->>M: "Check POST, Headers, ClockSkew (<=60s), MaxPayloadBytes (<=1MB), Dual-Key HMAC"
    alt "Invalid Header or Bad Signature"
        M-->>C: "401 Unauthorized / 408 / 413 ProblemDetails"
    else "Signature Valid"
        M->>R: "TryConsumeNonceAsync(hmac_nonce:{key}, TTL 120s, FailSafe=false)"
        alt "Nonce Already Exists"
            R-->>M: "false"
            M-->>C: "401 Unauthorized (ReplayBlocked)"
        else "First Nonce Claim"
            R-->>M: "true"
            M->>F: "Forward Buffered Body"
            F->>S: "Validated ShiftProductionReportDto"
            S-->>M: "Result(int) -> 200 OK ApiResponse"
            M->>M: "Buffer Response + Compute X-Response-Signature"
            M-->>C: "200 OK + X-Response-Signature"
        end
    end
```

## Alternatives Considered

1. **ASP.NET Core Built-In `OutputCache` or Global `IEndpointFilter` Idempotency Middleware:** Rejected because `ProductionShiftsController` requires strict single-use replay rejection (`401 Unauthorized`) coupled with HMAC signature authentication, whereas `ProductsController` and `WarehousesController` require canonical domain-normalized payload fingerprinting (for example, case-normalized SKUs and decimal `G29` formatting) to support safe client retries.
2. **JWT Bearer Authentication Without Request Signing for Plant Ingestion:** Rejected for machine-to-machine shift ingestion because shared-secret HMAC signing (`CurrentSecret` / `PreviousSecret` rotation) verifies body integrity and prevents in-flight payload tampering without an external identity provider roundtrip.
3. **Database-Backed `IdempotencyRecords` Table:** Deferred in favor of `FusionCache` (`24h` TTL) to avoid schema migrations and synchronous row locks on every `CreateProduct` and `BulkGenerateBins` call.

## Consequences

### Positive Outcomes

- **Zero-Downtime Key Rotation & Tamper Evidence:** `HmacSignatureUtility.TryVerifyDualKey` accepts `PreviousSecret` while logging `RotatedKeyUsed` warnings and computing `X-Response-Signature`, allowing plant callers to rotate secrets without downtime and verify response authenticity.
- **Deterministic Validation & Fault Isolation:** `FluentValidationActionFilter` blocks invalid DTOs with `400` `ValidationProblemDetails` before hitting `FinexDbContext`, and `GlobalExceptionHandler` masks internal exceptions behind `traceId` references outside Development.
- **Race-Tolerant Application Retries:** `ProductService` and `WarehouseService` recover from concurrent unique-constraint races by checking the `24h` `Idempotency-Key` entry in `DbUpdateException` catch blocks.

### Negative Trade-offs & Operational Friction

- **Volatile In-Memory Replay & Idempotency Store:** Because `Program.cs` wires `FusionCache` only in-memory, API restarts wipe all `120s` replay nonces and `24h` `Idempotency-Key` records, and horizontal scaling across multiple API instances allows replay or duplicate submission against a different node.
- **Split Idempotency Protocols:** Callers must remember two incompatible header contracts: `X-Idempotency-Key` (required GUID `"D"`, duplicates rejected with `401`) on `[RequireHmacSignature]` routes versus `Idempotency-Key` (optional string, duplicates replayed with `200`/`201` or `409` on mismatch) on Catalog and Warehouse routes.
- **Unprotected Non-HMAC Routes & Missing Rate Limiting:** Neither `AddAuthentication`, `AddRateLimiter`, nor `AddCors` is registered in `Program.cs`. Administrative endpoints (`ApproveShiftReport`, `RejectShiftReport`, `CategoriesController`, `ProductsController`, and `WarehousesController`) currently execute without authentication or rate-limiting quotas.
- **Full Request/Response Memory Buffering:** `ApiSecurityMiddleware` buffers up to `MaxPayloadBytes` (`1 MB` in `appsettings.json`, `5 MB` default) and `MaxResponseBytes` (`5 MB`) in memory for every HMAC-signed call, increasing GC allocation pressure and precluding streaming responses.
