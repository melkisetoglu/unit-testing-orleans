using System.Collections.Concurrent;
using Sample.Grains;

namespace Sample.Tests;

public sealed class RecordingNotificationPublisher : INotificationPublisher
{
    public ConcurrentBag<MilestoneReached> Milestones { get; } = new();

    public Task PublishAsync(MilestoneReached milestone, CancellationToken ct = default)
    {
        Milestones.Add(milestone);
        return Task.CompletedTask;
    }
}
