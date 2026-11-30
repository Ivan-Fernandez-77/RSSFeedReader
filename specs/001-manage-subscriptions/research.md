# Phase 0 Research: Manage RSS Subscriptions

## Decision: ASP.NET Core Web API with Blazor WebAssembly

**Rationale**: This is the selected project architecture and provides a direct, cross-platform
path for the MVP. It separates API/data ownership from UI behavior while keeping both sides in C#.

**Alternatives considered**:

- Blazor Server: rejected because the selected stakeholder architecture is Blazor WebAssembly.
- Single Blazor application: rejected because the project requires a separate backend API.
- Database persistence: rejected because MVP scope explicitly requires in-memory storage.

## Decision: In-memory subscription collection

**Rationale**: A process-local collection is the simplest implementation for a single-user proof
of concept and matches the documented MVP behavior. The collection loses all entries at restart,
which is communicated to the user and never presented as durable storage.

**Alternatives considered**:

- SQLite or EF Core: deferred until persistence is in scope.
- Browser local storage: rejected because the application backend owns subscription state and
  persistence is outside MVP scope.

## Decision: Validate address shape only

**Rationale**: The MVP must reject empty and malformed addresses but must not fetch or verify
whether an address is a live feed. Validation accepts absolute HTTP/HTTPS addresses and performs
no network request.

**Alternatives considered**:

- Accept every string: rejected because it conflicts with the specification's malformed-address
  rejection requirement.
- Fetch or parse the feed: rejected because feed operations are outside MVP scope and add avoidable
  network risk.

## Decision: Prevent exact duplicate address text

**Rationale**: Exact comparison is deterministic, implementable without URL canonicalization, and
matches the specification. Host casing and equivalent URL representations are not normalized.

**Alternatives considered**:

- Canonicalize URLs: rejected because it adds behavior not required by the MVP and may change
  user-visible address text.
- Allow duplicates: rejected because the specification requires prevention.

## Decision: API contract and local verification

**Rationale**: A small REST contract gives the browser a stable interface for listing and adding
subscriptions. Contract tests and local integration tests can verify behavior without live feeds.

**Alternatives considered**:

- Frontend-only state: rejected because stakeholder architecture assigns data management to the
  backend.
- External feed integration: rejected for this MVP.
