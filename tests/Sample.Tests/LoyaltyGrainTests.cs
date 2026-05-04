using Orleans.TestingHost;
using Sample.Grains;

namespace Sample.Tests;

// End-to-end tests for LoyaltyGrain. Each test goes through a real Orleans
// in-process silo (Orleans.TestingHost) so activation, persistence, and the
// notification publisher path are exercised — not just the grain's pure logic.
public sealed class LoyaltyGrainTests : IAsyncLifetime
{
    private TestCluster _cluster = null!;

    public async Task InitializeAsync()
    {
        var builder = new TestClusterBuilder();
        builder.AddSiloBuilderConfigurator<TestSiloConfigurator>();
        _cluster = builder.Build();
        await _cluster.DeployAsync();
    }

    public async Task DisposeAsync() => await _cluster.StopAllSilosAsync();

    [Fact]
    public async Task AddingPointsAccumulates()
    {
        const string userId = "u_alice";
        var grain = _cluster.GrainFactory.GetGrain<ILoyaltyGrain>(userId);

        var t0 = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);
        await grain.AddPointsAsync(BuildEvent(20, t0));
        await grain.AddPointsAsync(BuildEvent(30, t0.AddMinutes(5)));

        var snapshot = await grain.GetSnapshotAsync();
        Assert.Equal(50, snapshot.TotalPoints);
    }

    // Crossing 100 points awards the bronze milestone AND publishes a
    // MilestoneReached notification through the injected publisher.
    [Fact]
    public async Task CrossingHundredAwardsBronze()
    {
        const string userId = "u_bronze";
        var grain = _cluster.GrainFactory.GetGrain<ILoyaltyGrain>(userId);

        var t0 = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);
        await grain.AddPointsAsync(BuildEvent(60, t0));
        await grain.AddPointsAsync(BuildEvent(50, t0.AddHours(1)));

        var snapshot = await grain.GetSnapshotAsync();
        Assert.Contains("bronze", snapshot.EarnedMilestones);

        // The publisher accumulates across every test in the class, so always
        // filter by user id when asserting against it.
        Assert.Single(TestSiloConfigurator.SharedPublisher.Milestones,
            m => m.UserId == userId && m.MilestoneId == "bronze");
    }

    // Idempotency: the same EventId submitted twice (an SDK retry) must be a
    // no-op. The grain owns the dedupe; the test confirms it.
    [Fact]
    public async Task DuplicateEventIdIsDeduplicated()
    {
        const string userId = "u_dupe";
        var grain = _cluster.GrainFactory.GetGrain<ILoyaltyGrain>(userId);

        var evt = BuildEvent(80, new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero));
        await grain.AddPointsAsync(evt);
        await grain.AddPointsAsync(evt);

        var snapshot = await grain.GetSnapshotAsync();
        Assert.Equal(80, snapshot.TotalPoints);
    }

    // Time-without-a-clock: the grain's "stale" check takes the wall-clock
    // moment to evaluate against as a parameter. In production an Orleans
    // Reminder fires this with DateTimeOffset.UtcNow; in tests we just hand it
    // whatever moment we want — no Task.Delay, no virtual clock.
    [Fact]
    public async Task StaleAccountResets()
    {
        const string userId = "u_stale";
        var grain = _cluster.GrainFactory.GetGrain<ILoyaltyGrain>(userId);

        var t0 = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);
        await grain.AddPointsAsync(BuildEvent(150, t0));

        await grain.ResetIfStaleAsync(t0.AddDays(8), TimeSpan.FromDays(7));

        var snapshot = await grain.GetSnapshotAsync();
        Assert.Equal(0, snapshot.TotalPoints);
        Assert.Empty(snapshot.EarnedMilestones);
    }

    private static LoyaltyEvent BuildEvent(int points, DateTimeOffset at) => new()
    {
        EventId = Guid.NewGuid().ToString(),
        OccurredAt = at,
        Points = points,
        Reason = "test",
    };
}
