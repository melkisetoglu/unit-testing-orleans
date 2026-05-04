namespace Sample.Grains;

[GenerateSerializer]
public sealed class LoyaltyState
{
    [Id(0)] public int TotalPoints { get; set; }
    [Id(1)] public DateTimeOffset? LastEventAt { get; set; }
    [Id(2)] public HashSet<string> SeenEventIds { get; set; } = new();
    [Id(3)] public HashSet<string> EarnedMilestones { get; set; } = new();
}
