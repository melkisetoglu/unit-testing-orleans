namespace Sample.Grains;

public interface INotificationPublisher
{
    Task PublishAsync(MilestoneReached milestone, CancellationToken ct = default);
}
