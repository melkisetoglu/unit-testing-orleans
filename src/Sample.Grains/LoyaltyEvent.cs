namespace Sample.Grains;

[GenerateSerializer]
public sealed record LoyaltyEvent
{
    [Id(0)] public required string EventId { get; init; }
    [Id(1)] public required DateTimeOffset OccurredAt { get; init; }
    [Id(2)] public required int Points { get; init; }
    [Id(3)] public string? Reason { get; init; }
}
