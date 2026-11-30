# Quickstart: Manage RSS Subscriptions

## Prerequisites

- A supported .NET 8 or later LTS SDK
- A modern browser
- Backend and frontend ports configured consistently

## Start the Applications

1. Start the backend API:

   ```powershell
   dotnet run --project backend/RSSFeedReader.Api
   ```

2. Start the Blazor frontend:

   ```powershell
   dotnet run --project frontend/RSSFeedReader.UI
   ```

3. Open the frontend URL printed by the development server.

## Validate the MVP

### Add and view a subscription

1. Confirm the page shows an empty subscription state.
2. Enter `https://devblogs.microsoft.com/dotnet/feed/`.
3. Submit the address.
4. Confirm the address appears once in the list and success feedback is visible.

### Reject invalid input

1. Submit an empty address.
2. Confirm the list does not change and a validation message is shown.
3. Submit `not-a-valid-address`.
4. Confirm the list does not change and a validation message is shown.

### Prevent duplicates

1. Add `https://devblogs.microsoft.com/dotnet/feed/`.
2. Submit the exact same address again.
3. Confirm the list still contains one entry and a duplicate warning is shown.

### Verify session-only behavior

1. Add at least one subscription.
2. Stop and restart the backend.
3. Refresh or reopen the frontend.
4. Confirm the subscription list is empty.

## Verification Builds

Run the relevant clean builds and tests from the repository root:

```powershell
dotnet clean backend/RSSFeedReader.Api
dotnet build backend/RSSFeedReader.Api
dotnet clean frontend/RSSFeedReader.UI
dotnet build frontend/RSSFeedReader.UI
dotnet test tests/RSSFeedReader.Api.Tests
```

## API HTTP Requests

Use `backend/RSSFeedReader.Api/RSSFeedReader.Api.http` in Visual Studio or VS Code to test the API.
The file contains:

- A `GET /api/subscriptions` request for the current list.
- A valid `POST /api/subscriptions` request.
- An invalid-address `POST` request expected to return `400`.
- A duplicate `POST` request expected to return `409`.
