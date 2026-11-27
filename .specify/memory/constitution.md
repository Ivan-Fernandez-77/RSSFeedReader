<!--
Sync Impact Report
- Version change: none (initial constitution) -> 1.0.0
- Modified principles: none
- Added principles:
  - I. Security by Default
  - II. Maintainable Architecture
  - III. Testable Behavior and Automated Verification
  - IV. Quality and Incremental Delivery
  - V. Data and Configuration Integrity
- Added sections: Security and Dependency Standards; Engineering Workflow
- Removed sections: none
- Follow-up TODOs: none
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Default

The application MUST prevent unsafe content, data, and network operations at trust boundaries.
User-provided URLs MUST be validated before use; outbound HTTP requests MUST enforce
timeouts and reject or surface failures predictably. Rich feed content MUST be HTML-encoded or
sanitized before rendering, and secrets MUST not be stored in source, client configuration,
logs, or browser-accessible storage. CORS MUST allow only the explicitly configured frontend
origin. Security implications, including SSRF exposure for future feed fetching, MUST be
reviewed before extending network features.

### II. Maintainable Architecture

Backend and frontend responsibilities MUST remain separated: ASP.NET Core Web API owns APIs,
data access, and feed operations, while Blazor WebAssembly owns presentation and user
interaction. Business rules MUST be isolated from framework and UI code where reuse or testing
requires them. New classes and services MUST have a single clear purpose, and public contracts
MUST use explicit C# models rather than anonymous or implementation-specific payloads.
Architecture extensions MUST prefer ASP.NET Core, Blazor, EF Core, and SQLite patterns already
selected for the project instead of introducing competing frameworks.

### III. Testable Behavior and Automated Verification

Behavioral requirements MUST be accompanied by focused automated tests before implementation
is considered complete. Unit tests MUST cover business rules and validation, integration tests
MUST cover API contracts and frontend/backend communication, and routing or startup changes
MUST be build-verified. A change MUST pass the relevant tests and clean builds for affected
projects. Known external feeds MAY be used for integration verification, but tests MUST remain
deterministic and MUST NOT depend on live network behavior.

### IV. Quality and Incremental Delivery

Delivery MUST follow the documented MVP scope: subscription management first, feed fetching and
item display second, and persistence or advanced capabilities only after prior scope succeeds.
Code MUST be simple, readable, strongly typed, and free of dead demo pages or unused
configuration. Every pull request MUST include only coherent changes, pass formatting and build
checks, and document deliberate deviations or migration steps. Performance optimizations and
abstraction MUST be added only when a measured requirement or existing reuse justifies them.

### V. Data and Configuration Integrity

Subscription and feed data MUST be kept consistent across API responses and UI state. MVP
in-memory storage MUST be documented as non-persistent and MUST not be presented as durable.
Configuration for API base URLs, backend ports, and frontend CORS origins MUST come from
configuration rather than conflicting hard-coded values. Configuration changes MUST be verified
for both local development hosts and deployed environments. No content or metadata MUST be
deduplicated, cached, or persisted without an explicit lifecycle and removal strategy.

## Security and Dependency Standards

Dependencies MUST be added only when they provide a needed capability that an existing
framework, standard library, or project dependency cannot provide. Every dependency change
MUST identify its purpose, compatibility, license, and maintenance impact. NuGet packages and
their transitive dependencies MUST be free of known critical or high-severity vulnerabilities
at delivery time. HTTP clients MUST use cancellation and bounded retries; feed parsing MUST
handle malformed or untrusted input without crashes or excessive resource use.

## Engineering Workflow

Implementation work MUST begin from documented scope and acceptance criteria. Before feature
work begins, Blazor template demo pages MUST be removed, routes MUST be unique, and a clean
frontend build and startup verification MUST succeed. Before merge, contributors MUST run
targeted tests and builds for affected projects, verify the API base URL and CORS configuration,
and remove debug-only diagnostics. Reviews MUST verify compliance with this constitution,
identify unresolved security risks, and require correction of test, accessibility, or contract
issues before approval.

## Governance

This constitution defines the minimum engineering rules for the RSS Feed Reader and supersedes
ad hoc project practices. Amendments require a written rationale, a documented impact assessment,
and updates to dependent plans or specifications where behavior changes. Semantic versioning
applies: MAJOR removes or redefines a principle, MINOR adds a principle or materially expands
governance, and PATCH clarifies existing guidance. Compliance MUST be reviewed for every feature
plan and pull request, with violations documented and resolved or explicitly justified.

**Version**: 1.0.0 | **Ratified**: 2026-11-27 | **Last Amended**: 2026-11-27
