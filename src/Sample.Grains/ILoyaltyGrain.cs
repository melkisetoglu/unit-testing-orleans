namespace Sample.Grains;

public interface ILoyaltyGrain : IGrainWithStringKey
{
    Task AddPointsAsync(LoyaltyEvent evt);
    Task<LoyaltySnapshot> GetSnapshotAsync();
    Task ResetIfStaleAsync(DateTimeOffset asOf, TimeSpan staleAfter);
}
