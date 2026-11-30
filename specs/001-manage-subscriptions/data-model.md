# Data Model: Manage RSS Subscriptions

## Subscription

Represents one user-selected feed address.

| Field | Type | Required | Rules |
| --- | --- | --- | --- |
| address | string | Yes | Non-empty absolute HTTP or HTTPS address; exact duplicate prohibited |

## Subscription List

Represents all subscriptions held during the active backend process.

| Field | Type | Required | Rules |
| --- | --- | --- | --- |
| subscriptions | ordered collection of Subscription | Yes | Empty at process start; entries remain until process restart |

## Validation Rules

- The address MUST be non-empty after surrounding whitespace is removed.
- The address MUST use the HTTP or HTTPS scheme.
- The address MUST be syntactically well formed.
- The address MUST NOT create an exact duplicate already in the list.
- The address MUST NOT be fetched or parsed during validation.
- The original address text MUST be preserved in the subscription list.

## State Transitions

1. Initial state: the list contains no subscriptions.
2. Add requested with invalid input: state is unchanged and an error is returned.
3. Add requested with exact duplicate: state is unchanged and a duplicate response is returned.
4. Add requested with valid unique input: the subscription is appended and list state is updated.
5. Process restarted: the list returns to initial state.

## Relationships

No relationships are required by the MVP. Persistence entities, feed items, folders, read state,
and identity are outside scope.
