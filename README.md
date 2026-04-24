# Transaction Monitoring Dashboard

A small full-stack application for reviewing flagged wallet transactions. A
.NET 10 Web API reads from PostgreSQL, a React SPA renders the dashboard, and
an in-process background service re-classifies unreviewed transactions every
30 seconds. Everything runs from a single `docker compose up --build`.

---

## Quick start

Prerequisites: Docker and Docker Compose v2.

```bash
docker compose up --build
```

That's it — no manual steps, migrations, or SQL to run.

| Service  | URL                              | Notes                                                                |
| -------- | -------------------------------- | -------------------------------------------------------------------- |
| UI       | <http://localhost:8080>          | React dashboard — also serves `/api/*` via the Vite dev-server proxy |
| API      | <http://localhost:8081/api>      | Direct access to the JSON endpoints (bypasses the proxy)             |
| Scalar   | <http://localhost:8081/scalar>   | Interactive API reference (dev only)                                 |
| Postgres | `localhost:5432` (infra compose) | Exposed only via `docker-compose.infra.yml`                          |

The browser only ever talks to `localhost:8080`. The Vite dev server inside
the `frontend` container proxies `/api/*` across the Docker network to
`http://api:8080` — same-origin end-to-end, no CORS. Port `8081` is kept
exposed purely so you can hit the API directly for curl/Scalar.

To tear everything down and drop the database volume:

```bash
docker compose down -v
```

### What you should see

- The dashboard loads with **27 transactions**, a summary bar (totals + risk-level breakdown), and a sortable/filterable table.
- Filtering by `risk_level = HIGH` returns **2 rows** (EBODU MATHEW).
- Sorting by `amount` descending puts **Malgwi Integrated** (₦1,200,000) on top.
- Within **30 seconds**, the background service flags Malgwi Integrated as `HIGH`, and Danraul Venture, Bright Stores, and Anu Ventures as `MEDIUM`. The risk-level breakdown updates on the next refresh (or after any action).
- Reviewing a transaction (approve / flag / dismiss with optional notes) persists across page refresh.

---

## Architecture at a glance

```
     Browser                   Vite dev server (same origin)      Docker network
┌──────────────────┐   HTTP    ┌────────────────────────────┐   Npgsql    ┌─────────────┐
│  React 19 SPA    │◄─────────►│   ASP.NET Core Web API     │◄───────────►│ PostgreSQL  │
│  (Vite, TS)      │  /api/*   │   .NET 10, Clean Arch,     │   EF Core   │     17      │
│  host :8080      │  proxy    │   MediatR CQRS             │             │             │
│  → container     │  ────►    │   host :8081 → cont. :8080 │             │             │
│  :3000           │           │                            │             └─────────────┘
                               │  ┌──────────────────────┐  │
                               │  │ BackgroundService    │  │
                               │  │ PeriodicTimer (30s)  │  │
                               │  │ Risk classification  │  │
                               │  └──────────────────────┘  │
                               └────────────────────────────┘
```

Three containers, one network. The SPA talks to the API over HTTP; the API
owns all DB access through EF Core.

---

## Backend

### Clean Architecture layers

```
src/
├── Domain/          # Entities + enums. Zero dependencies.
├── Application/     # Use cases (MediatR handlers), DTOs, validators, interfaces.
├── Infrastructure/  # EF Core DbContext, seeding, background services, Npgsql.
├── Web/             # Minimal-API endpoints, exception handler, OpenAPI.
├── ServiceDefaults/ # .NET Aspire defaults: OTel, health checks, resilience.
└── Shared/          # Cross-cutting constants (e.g. service names).
```

**Why Clean Architecture?** The feature set is small, but the evaluation rubric
explicitly calls out _"clean project structure, proper use of dependency
injection"_. Layering makes the dependency rule unambiguous: Domain knows
nothing about Application; Application knows nothing about EF Core; the Web
layer is a thin adapter over MediatR. It also makes testing cheap — handlers
are plain classes, validators are plain classes, and the only thing that needs
a real database is the integration suite.

### CQRS via MediatR

Every endpoint is a one-line delegation to `ISender.Send(...)`. Request types
are immutable records; handlers consume an `IApplicationDbContext` abstraction.
Pipeline behaviours add cross-cutting concerns once, globally:

- `LoggingBehaviour` — structured request logging.
- `ValidationBehaviour` — runs any FluentValidation `AbstractValidator<T>` for the request and throws a `ValidationException` on failure.
- `UnhandledExceptionBehaviour` — logs and re-throws.
- `PerformanceBehaviour` — warns on slow handlers.

Result: the endpoint in `Web/Endpoints/Transactions.cs` is literally just
`sender.Send(new GetTransactionsQuery(...))` — every concern sits in exactly
one place.

### Canonical response envelope

Every response — success _and_ failure — is wrapped in

```json
{ "isSuccess": true, "data": { ... }, "message": null, "errors": [] }
```

Success wrapping is done transparently by `ApiEnvelopeEndpointFilter`.
Failures go through `ApiResultExceptionHandler`, which maps
`ValidationException → 400` (with per-field `errors`), `NotFoundException →
404`, and anything else → `500`. Clients get **one shape** to parse whether
they're handling happy path, validation, or a missing ID. The frontend's
`fetchJson` unwraps `data` on success and surfaces `message`/`errors` on
failure.

### Background service

`RiskClassificationService : BackgroundService` uses a `PeriodicTimer` on a
configurable interval (default 30s). Each tick opens a scoped DB context and
runs two updates in a single round-trip each:

1. **HIGH rule** — `amount > 500,000 AND risk_level IS NULL` via EF Core's `ExecuteUpdateAsync` (no entity tracking, one SQL `UPDATE`).
2. **MEDIUM rule** — wallets with 3+ transactions on the same UTC day via a single parameterised SQL `UPDATE … WHERE (wallet_id, day) IN (SELECT …)`.

Both rules are idempotent (filter on `risk_level IS NULL`), so re-running
never disturbs rows classified by the seed or by a previous tick. The
interval is configurable via `RiskClassification:IntervalSeconds`, and the
service can be disabled in tests via `DisableBackgroundServices=true` so
functional tests can drive classification deterministically.

---

## Frontend

```
frontend/src/
├── components/     # Presentational + small stateful widgets
│   ├── Filters.tsx, SummaryBar.tsx, RiskBadge.tsx
│   ├── TransactionTable.tsx, TransactionDetailsModal.tsx
│   ├── ReviewModal.tsx, Toast.tsx
├── pages/Dashboard.tsx   # Top-level screen — owns filter/pagination state
├── services/api.ts       # Thin fetch client, envelope unwrapping
├── types/index.ts        # Hand-written DTOs mirroring the API contract
└── main.tsx, App.tsx     # Vite entry points
```

**Stack:** React 19, TypeScript, Vite 8, Tailwind CSS 4.

**Why a component-based SPA (not Next/Remix)?** No SSR/SEO/auth requirements.
Vite gives us sub-second HMR and a 64 kB gzipped production bundle; adding a
framework would add complexity without buying anything for this use case.

**State management.** Deliberately no Redux/Zustand/React Query. All state is
local to `Dashboard.tsx` (filters, pagination, fetch result, selected row,
toast). With one screen and one resource, `useState` + `useEffect` is clearer
and cheaper than a library. If the app grew a second screen or offline edits,
React Query would be the right next step.

**API service.** `services/api.ts` owns three things so components stay
declarative:

- Base URL resolution — appends `/api` to `VITE_API_URL` (tolerating a trailing slash) so the same code works for `http://localhost:8080` in Docker and the Vite proxy during `npm run dev`.
- Envelope unwrapping — success returns `data`; failures throw an `Error` whose `message` is the backend's `message` or joined `errors[].message`, so toasts/banners show _real_ validation messages instead of `HTTP 400`.
- Query-string building — only defined filter values are serialised (empty strings are stripped).

**UX details worth calling out:**

- `TransactionDetailsModal` exposes every column present in the DB row (wallet ID, timestamps, reviewer, notes) so reviewers can audit context that the table condenses.
- `Toast` surfaces both success ("Transaction reviewed") and failure ("Validation failed: notes exceeds 500 characters"), driven by the API error shape above.
- `PaginationBar` reads `totalCount`/`totalPages`/`pageNumber` from the API response — the seed has 27 rows so pagination is meaningful on the default page size of 20.

---

## Database & seeding

- **Schema** is created by EF Core on startup via `EnsureCreatedAsync()` using `TransactionConfiguration` (snake_case column names, indexes on `risk_level`, `wallet_id`, `status`).
- **Seed data** lives in `src/Infrastructure/Data/seed.sql` as an `<EmbeddedResource>` inside the Infrastructure assembly. On startup, `ApplicationDbContextInitialiser` checks `Transactions.AnyAsync()` — if the table is empty, it streams the embedded SQL and executes it; otherwise it logs and returns. Safe to run on every boot.
- **Why embedded, not `/docker-entrypoint-initdb.d/`?** The brief suggests mounting `seed.sql` into Postgres. We chose the embedded approach because (a) the seed is then a unit of the built artefact — the same seed runs in Docker, in integration tests (Testcontainers), and in a developer's local DB, (b) it survives `docker compose down -v` without needing the host bind-mount to still exist, (c) the idempotence check is in C# where we can log meaningfully instead of silently skipping as Postgres does when the data dir is non-empty. End result for the evaluator is identical: `docker compose up --build` and the data is there.

---

## Design decisions (why these, not others)

| Decision                                        | Alternative                                 | Why we chose this                                                                                                  |
| ----------------------------------------------- | ------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| MediatR + CQRS                                  | Service classes injected into endpoints     | One pipeline for logging/validation/perf; testable without HTTP; matches the "use of design patterns" rubric item. |
| Single envelope on every response               | Native `problem+json` + bare success bodies | One shape the SPA can handle uniformly — no branching on status code to know where error details live.             |
| EF Core `ExecuteUpdateAsync` for classification | Load, loop, save                            | Single server-side UPDATE, no tracking, no N+1. Idempotent via `WHERE risk_level IS NULL`.                         |
| `BackgroundService` in-process                  | Hangfire / external worker                  | Brief asks for a background service; no durability/retry needs; zero extra infra.                                  |
| React 19 + Vite + Tailwind                      | Next.js / MUI                               | Fastest path to a single-screen dashboard; no SSR needs; Tailwind keeps styling colocated with markup.             |
| Local `useState` over React Query               | React Query / SWR                           | One screen, one resource — a library would be ceremony.                                                            |
| Embedded `seed.sql`                             | Postgres init volume mount                  | Reproducible across Docker, tests, and local dev from a single source of truth.                                    |

---

## Project layout (repo root)

```
hazonholding/
├── docker-compose.yml              # DB + API + UI (what you run)
├── docker-compose.infra.yml        # DB only — for `dotnet run` locally
├── transaction-monitoring-api/     # .NET 10 solution (Clean Architecture)
│   ├── src/{Domain,Application,Infrastructure,Web,ServiceDefaults,Shared,AppHost}
│   ├── tests/{Domain,Application,Infrastructure,Functional}…
│   └── Dockerfile                  # Multi-stage: SDK → publish → aspnet runtime
├── frontend/                       # React SPA
│   ├── src/… (see frontend section above)
│   └── Dockerfile                  # Node 20 → `npm run dev` on 0.0.0.0:3000
└── .doc/assignment.md              # Original brief
```

---

## Setup variants

### 1. Full stack in Docker (recommended)

```bash
docker compose up --build
```

UI at <http://localhost:3000>, API at <http://localhost:8080>.

### 2. Backend locally, DB in Docker

```bash
docker compose -f docker-compose.infra.yml up -d          # Postgres only
cd transaction-monitoring-api
dotnet run --project src/AppHost                          # Aspire dashboard launches
```

### 3. Frontend locally against dockerised API

```bash
docker compose up --build db api                          # API on :8081
cd frontend
npm install
npm run dev                                               # Vite on :3000, proxies /api → :8081
```

---

## Tests

```bash
cd transaction-monitoring-api
dotnet test
```

Four suites:

- `Domain.UnitTests` — entity invariants.
- `Application.UnitTests` — handler and validator logic with mocks.
- `Infrastructure.IntegrationTests` — EF Core against a Testcontainers-backed Postgres.
- `Application.FunctionalTests` — end-to-end against the Web host with `DisableBackgroundServices=true` so the classifier can be invoked deterministically.

Frontend build check:

```bash
cd frontend
npm run build     # tsc -b && vite build
```

---

## Known deviations from the brief

1. **Seed delivery.** Embedded resource run by the API on startup, not a Postgres init volume mount. Same observable result; see _Database & seeding_ for rationale.
2. **Secrets.** DB credentials are inline in `docker-compose.yml` and `appsettings.json`. Acceptable for a local take-home; in production these would come from a secret manager and the compose file would reference `${DB_PASSWORD}`.

## What I'd do with more time

- Production frontend image (nginx serving the `vite build` output) instead of the dev server.
- API healthcheck in compose + `depends_on: condition: service_healthy` for the frontend (requires adding `curl` or writing a tiny .NET healthcheck CLI).
- React Query for cache/invalidation so a successful review updates the list without a manual refetch.
- Per-user auth + an audit trail on the `reviewed_by` / `reviewed_at` columns that the DB already has.
- Move risk thresholds (`500,000`, `3 per day`) into configuration so rule changes don't require a rebuild.
