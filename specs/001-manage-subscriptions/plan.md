# Implementation Plan: Manage RSS Subscriptions

**Branch**: `001-manage-subscriptions` | **Date**: 2026-11-27 | **Spec**:
[Manage RSS Subscriptions](./spec.md)

**Input**: Feature specification from `/specs/001-manage-subscriptions/spec.md`

## Summary

Implement a local MVP with an ASP.NET Core Web API backend and Blazor WebAssembly frontend.
The backend exposes two subscription operations backed by an in-memory collection. The frontend
provides an address entry field, empty state, success feedback, validation feedback, and the
current subscription list. Feed fetching, parsing, persistence, removal, and all feed-content
features remain out of scope.

## Technical Context

**Language/Version**: C# on a supported .NET 8 or later LTS SDK

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly

**Storage**: In-memory process collection; no database or browser persistence

**Testing**: xUnit for unit and integration coverage; clean builds for both projects

**Target Platform**: Blazor WebAssembly in a modern browser; ASP.NET Core locally on Windows,
macOS, or Linux

**Project Type**: Web application with separate frontend and backend projects

**Performance Goals**: Submit and display a valid subscription immediately with no network-feed
operations

**Constraints**: Local single-user MVP; HTTP/HTTPS input only; exact duplicate prevention;
frontend API URL and backend CORS origin must agree; no feed HTTP client

**Scale/Scope**: One user, a small in-process subscription list, two API operations, and one UI
page

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Pre-design gate**: PASS

- MVP scope and incremental delivery are respected.
- Security-sensitive URL validation is included even though the original MVP notes waived feed
  validation.
- Separation of frontend presentation and backend API/data responsibility is preserved.
- In-memory storage is explicitly non-persistent.
- Testing and clean routing/build verification are included.
- No persistence, parsing, polling, sanitization, or production-hardening work is introduced.

**Post-design gate**: PASS

- The API contract exposes only list and add operations.
- The data model contains only subscription address and in-memory collection state.
- The quickstart verifies invalid input, duplicate prevention, and session-only storage.
- No implementation artifact adds dependencies or capabilities outside the MVP.

## Project Structure

### Documentation (this feature)

```text
specs/001-manage-subscriptions/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── subscriptions.openapi.yaml
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
backend/
└── RSSFeedReader.Api/
    ├── Models/
    ├── Services/
    ├── Controllers/ or Endpoints/
    ├── Program.cs
    └── Properties/launchSettings.json

frontend/
└── RSSFeedReader.UI/
    ├── Pages/
    ├── Layout/
    ├── Services/
    ├── Program.cs
    └── wwwroot/appsettings.json

tests/
├── RSSFeedReader.Api.Tests/
└── RSSFeedReader.UI.Tests/
```

**Structure Decision**: Use the documented two-project web application layout. The backend owns
subscription storage and API contracts; the frontend owns presentation and API communication.
Separate test projects cover API behavior and UI/user-flow behavior.

## Complexity Tracking

No constitution violations require complexity exceptions. The two-project structure is the
stakeholder-selected architecture and is not added solely for implementation complexity.
