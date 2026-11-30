# Tasks: Manage RSS Subscriptions

**Input**: Design documents from `/specs/001-manage-subscriptions/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md,
data-model.md, contracts/

**Tests**: Test tasks are included because project constitution requires automated verification
of behavioral requirements.

**Organization**: Tasks are grouped by user story to support independently testable delivery.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1 or US2)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the backend, frontend, test projects, and solution structure

- [X] T001 Create backend ASP.NET Core API project in `backend/RSSFeedReader.Api/`
- [X] T002 Create Blazor WebAssembly frontend project in `frontend/RSSFeedReader.UI/`
- [X] T003 [P] Create API test project in `tests/RSSFeedReader.Api.Tests/`
- [X] T004 [P] Create frontend test project in `tests/RSSFeedReader.UI.Tests/`
- [X] T005 Add all four projects to a solution file at `RSSFeedReader.sln`
- [X] T006 Configure shared formatting settings in `.editorconfig`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure required before either user story can start

**CRITICAL**: No user story work can begin until this phase is complete

- [X] T007 Create subscription API model for `Subscription.address` in
  `backend/RSSFeedReader.Api/Models/Subscription.cs`, preserving the required field rules from
  [data-model.md](./data-model.md) `Subscription.address`
- [X] T008 Create an in-memory subscription store initialized as an empty collection in
  `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`, implementing
  [data-model.md](./data-model.md) `Subscription List.subscriptions`
- [X] T009 Register the subscription store and API services in
  `backend/RSSFeedReader.Api/Program.cs`
- [X] T010 Configure the API CORS policy for the frontend origin in
  `backend/RSSFeedReader.Api/Program.cs`
- [X] T011 Configure the frontend API base address from configuration in
  `frontend/RSSFeedReader.UI/Program.cs`
- [X] T012 Create frontend API configuration in
  `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [X] T013 Remove Blazor template demo pages `Home.razor`, `Counter.razor`, and `Weather.razor`
  from `frontend/RSSFeedReader.UI/Pages/`
- [X] T014 Remove demo-page navigation links from
  `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`
- [X] T015 Add a root subscription page route in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T016 Build both projects and verify there is exactly one root route

**Checkpoint**: Foundation ready; US1 and US2 can proceed independently

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: Let a local user enter a valid HTTP/HTTPS address and add it once to the in-memory list

**Independent Test**: Start empty, submit valid and invalid addresses, and verify the API and UI
accept unique valid addresses while rejecting empty, malformed, and duplicate addresses

### Tests for User Story 1

- [X] T017 [P] [US1] Add contract tests for `POST /api/subscriptions` success, invalid address,
  and duplicate responses in `tests/RSSFeedReader.Api.Tests/SubscriptionsContractTests.cs`
- [X] T018 [P] [US1] Add in-memory store tests for add, duplicate, and restart state behavior in
  `tests/RSSFeedReader.Api.Tests/SubscriptionStoreTests.cs`
- [X] T019 [P] [US1] Add frontend interaction tests for valid add, invalid input, and duplicate
  feedback in `tests/RSSFeedReader.UI.Tests/SubscriptionEntryTests.cs`

### Implementation for User Story 1

- [X] T020 [P] [US1] Implement HTTP/HTTPS shape validation for
  [data-model.md](./data-model.md) `Subscription.address` in
  `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`
- [X] T021 [P] [US1] Implement exact duplicate detection and ordered append behavior for
  [data-model.md](./data-model.md) `Subscription.address` and
  [data-model.md](./data-model.md) `Subscription List.subscriptions` in
  `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`
- [X] T022 [US1] Implement `POST /api/subscriptions` according to
  `specs/001-manage-subscriptions/contracts/subscriptions.openapi.yaml` in
  `backend/RSSFeedReader.Api/Endpoints/SubscriptionEndpoints.cs`
- [X] T023 [US1] Add frontend address entry and submission behavior in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T024 [US1] Create a frontend subscription API service in
  `frontend/RSSFeedReader.UI/Services/SubscriptionApi.cs`
- [X] T025 [US1] Add success, invalid-address, and duplicate feedback in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: US1 is fully functional and testable independently

---

## Phase 4: User Story 2 - View Subscriptions (Priority: P1)

**Goal**: Display the current unique subscription list and an empty state immediately

**Independent Test**: Load the page with no subscriptions, add entries, and verify the rendered
list updates immediately and remains accurate until backend restart

### Tests for User Story 2

- [X] T026 [P] [US2] Add contract test coverage for `GET /api/subscriptions` empty and populated
  states in `tests/RSSFeedReader.Api.Tests/SubscriptionsContractTests.cs`
- [X] T027 [P] [US2] Add frontend rendering tests for empty, populated, and post-add states in
  `tests/RSSFeedReader.UI.Tests/SubscriptionListTests.cs`

### Implementation for User Story 2

- [X] T028 [P] [US2] Implement `GET /api/subscriptions` for
  [data-model.md](./data-model.md) `Subscription List.subscriptions` in
  `backend/RSSFeedReader.Api/Endpoints/SubscriptionEndpoints.cs`
- [X] T029 [US2] Display an empty-state message and the ordered subscription list in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T030 [US2] Refresh the frontend list after a successful add through
  `frontend/RSSFeedReader.UI/Services/SubscriptionApi.cs`
- [X] T031 [US2] Ensure no removal, persistence, feed fetching, or item-rendering behavior is
  exposed in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: US1 and US2 both work independently and together

---

## Phase N: Polish & Cross-Cutting Concerns

**Purpose**: Final consistency, verification, and documentation

- [X] T032 [P] Run a clean backend build and API tests in
  `backend/RSSFeedReader.Api/` and `tests/RSSFeedReader.Api.Tests/`
- [X] T033 [P] Run a clean frontend build and frontend tests in
  `frontend/RSSFeedReader.UI/` and `tests/RSSFeedReader.UI.Tests/`
- [X] T034 Verify launch port, API base URL, CORS origin, and one-root-route configuration across
  `backend/RSSFeedReader.Api/Properties/launchSettings.json`,
  `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`, and
  `backend/RSSFeedReader.Api/Program.cs`
- [X] T035 Execute the manual scenarios in
  `specs/001-manage-subscriptions/quickstart.md`
- [X] T036 Review implementation against
  `.specify/memory/constitution.md` and remove debug-only code or unused demo artifacts
- [X] T037 [P] Remove the default `UnitTest1.cs`/`Test1` scaffold from both test projects:
  `tests/RSSFeedReader.Api.Tests/UnitTest1.cs` and
  `tests/RSSFeedReader.UI.Tests/UnitTest1.cs`
- [X] T038 [P] Replace the weather forecast example in
  `backend/RSSFeedReader.Api/RSSFeedReader.Api.http` with list, valid-add, invalid-add, and
  duplicate-add entries for `/api/subscriptions`

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup (Phase 1): No dependencies
- Foundational (Phase 2): Depends on Setup and blocks both user stories
- User Story 1 (Phase 3): Depends on Foundational
- User Story 2 (Phase 4): Depends on Foundational and may integrate with US1 after it exists
- Polish (Final Phase): Depends on the desired user stories being complete

### User Story Dependencies

- **US1 (P1)**: Can start after Foundational; no dependency on US2
- **US2 (P1)**: Can start after Foundational; uses the shared store but remains independently
  testable

### Within Each User Story

- Tests should be written and verified failing before implementation
- Models and store work before services
- Services before endpoints
- Backend contract work before frontend integration
- Each story should be complete before its checkpoint is declared

---

## Parallel Opportunities

- T003 and T004 can run in parallel after project setup
- T007 and T008 can run in parallel once project structure exists
- T013 and T014 can run in parallel across separate frontend files
- US1 test tasks T017-T019 can run in parallel
- US1 model/store tasks T020-T021 can run in parallel after T007-T008
- US2 test tasks T026-T027 can run in parallel
- US1 and US2 implementation may proceed in parallel after the store foundation is complete
- T032 and T033 can run in parallel

---

## Parallel Example: User Story 1

```text
T017 Contract test for POST /api/subscriptions
T018 In-memory store tests
T019 Frontend valid, invalid, and duplicate interaction tests
T020 HTTP/HTTPS address validation
T021 Exact duplicate detection and append behavior
```

---

## Parallel Example: User Story 2

```text
T026 Contract test for GET /api/subscriptions
T027 Frontend empty and populated list rendering tests
T028 GET endpoint implementation
T029 and T030 Frontend list rendering and refresh integration
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: US1
4. Stop and validate US1 independently
5. Deploy or demo the subscription-add MVP

### Incremental Delivery

1. Complete Setup and Foundational
2. Complete US1 and validate the add flow
3. Complete US2 and validate list rendering
4. Run polish and quickstart verification

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup and Foundational together
2. Developer A implements US1 backend and tests
3. Developer B implements US1 frontend and tests
4. Developer C implements US2 list contract and rendering

---

## Notes

- [P] tasks use different files and have no dependency on an incomplete task
- [US1] and [US2] labels provide traceability to the specification
- Every user story should be independently completable and testable
- Verify tests fail before implementation
- Stop at each checkpoint to validate the current story
