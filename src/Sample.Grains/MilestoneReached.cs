namespace Sample.Grains;

[GenerateSerializer]
public sealed record MilestoneReached(
    [property: Id(0)] string UserId,
    [property: Id(1)] string MilestoneId,
    [property: Id(2)] int TotalPoints,
    [property: Id(3)] DateTimeOffset OccurredAt);
