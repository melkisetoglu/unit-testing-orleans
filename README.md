# testing-orleans

Small Orleans 9 sample showing a testing setup that actually works. Small enough to read in one sitting, real enough to copy into a project.

## What this shows

- **In-process `TestCluster`** as the seam — no mocking the grain itself, since grains only exist once a silo activates them.
- **In-memory persistence** swapped in for `IPersistentState<T>` so tests don't need a storage provider.
- **`RecordingNotificationPublisher`** — a hand-rolled recorder for outbound side-effects, captured per test instead of asserted via mocks.
- **Idempotency by event id** — `AddPointsAsync` dedupes on `LoyaltyEvent.EventId` so retries are safe.
- **Time injection without mocking the clock** — `ResetIfStaleAsync(asOf, staleAfter)` takes the moment as a parameter; production passes `DateTimeOffset.UtcNow`, tests pass whatever they need.
- **Milestone notifications** at 100 / 500 / 1000 points (`bronze`, `silver`, `gold`), published exactly once per threshold.

## Layout

```
src/Sample.Grains/   ILoyaltyGrain + LoyaltyGrain + INotificationPublisher + records
tests/Sample.Tests/  TestSiloConfigurator, RecordingNotificationPublisher, LoyaltyGrainTests
```

## Run

```sh
dotnet test
```

Expect 4 passing tests in ~45s (most of that is the in-process Orleans cluster booting once per class).

## Pinned versions

- .NET SDK 9.0.101 (via `global.json`)
- Microsoft.Orleans.* 9.0.1
- xunit 2.9.2
