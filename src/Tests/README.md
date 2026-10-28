# Tests

> [Claude.Agent] TP-47 template. Keep this page short and true.

## Run
```bash
# Docker Desktop must be running (Testcontainers starts a throwaway Postgres).
dotnet test src/TravelPlaner.sln
```
No local database, no user-secrets, nothing to copy. CI runs the same command on every PR.

## How it works
| Piece | File | What it does |
|---|---|---|
| App + DB | `Infrastructure/TpApiFactory.cs` | Starts Postgres in Docker and boots the real `Program.cs`, which migrates `UserDbContext`, `GroupDbContext` and `TripDbContext`. |
| Shared fixture | `Infrastructure/ApiCollection.cs` | `[Collection(ApiCollection.Name)]` gives one container per run; `DbTestBase` wipes the data before each test (Respawn). |
| Users / login | `Infrastructure/TestAuth.cs` | `CreateUserAsync`, `ClientForAsync(user)` → an `HttpClient` that is already logged in. |
| Test data | `Infrastructure/TestData.cs` | `CreateGroupAsync`, `CreateTourAsync`, `CreateTripAsync`, `CreateRoomAsync`, `AssignMemberToRoomAsync`. |
| Direct DB access | `Infrastructure/DbScope.cs` | Real DbContexts; `.AsMember(groupId, memberId)` does what `GroupAuthorBehavior` does. |

## Which kind of test?
- **API test** (`ExampleApiTests`): who can do what — auth, policies, the MediatR pipeline, group rules.
- **DbContext test** (`ExampleDbContextTests`): keys, defaults, interceptors. Write in one scope, read in a new one.
- **Plain unit test**: pure logic with no DB (calculators, mappers).
- **Never** EF InMemory: it ignores unique keys, FKs and views, so tests would pass with the bug still there.

## Rules
- Bug tests are named after the ticket: `TP20_non_member_cannot_read_other_group`.
- Red, then green: write the test first and watch it fail (that proves the bug exists), then fix.
- One behaviour per test. Arrange only what the test is about.
