namespace Sample.Grains;

[GenerateSerializer]
public sealed record LoyaltySnapshot(
    [property: Id(0)] int TotalPoints,
    [property: Id(1)] DateTimeOffset? LastEventAt,
    [property: Id(2)] IReadOnlyCollection<string> EarnedMilestones);
