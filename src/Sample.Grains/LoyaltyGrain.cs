using Orleans.Runtime;

namespace Sample.Grains;

public sealed class LoyaltyGrain : Grain, ILoyaltyGrain
{
    private static readonly (int Threshold, string Id)[] Milestones =
    {
        (100, "bronze"),
        (500, "silver"),
        (1000, "gold"),
    };

    private readonly IPersistentState<LoyaltyState> _state;
    private readonly INotificationPublisher _publisher;

    public LoyaltyGrain(
        [PersistentState("loyalty", "loyalty")] IPersistentState<LoyaltyState> state,
        INotificationPublisher publisher)
    {
        _state = state;
        _publisher = publisher;
    }

    public async Task AddPointsAsync(LoyaltyEvent evt)
    {
        if (!_state.State.SeenEventIds.Add(evt.EventId))
            return;

        _state.State.TotalPoints += evt.Points;
        _state.State.LastEventAt = evt.OccurredAt;

        var userId = this.GetPrimaryKeyString();
        foreach (var (threshold, id) in Milestones)
        {
            if (_state.State.TotalPoints >= threshold && _state.State.EarnedMilestones.Add(id))
            {
                await _publisher.PublishAsync(new MilestoneReached(
                    userId, id, _state.State.TotalPoints, evt.OccurredAt));
            }
        }

        await _state.WriteStateAsync();
    }

    public Task<LoyaltySnapshot> GetSnapshotAsync() => Task.FromResult(new LoyaltySnapshot(
        _state.State.TotalPoints,
        _state.State.LastEventAt,
        _state.State.EarnedMilestones.ToList()));

    public async Task ResetIfStaleAsync(DateTimeOffset asOf, TimeSpan staleAfter)
    {
        if (_state.State.LastEventAt is null) return;
        if (asOf - _state.State.LastEventAt.Value < staleAfter) return;

        _state.State.TotalPoints = 0;
        _state.State.LastEventAt = null;
        _state.State.SeenEventIds.Clear();
        _state.State.EarnedMilestones.Clear();
        await _state.WriteStateAsync();
    }
}
