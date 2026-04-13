namespace AuthService.Common.Cache;

public interface IStaticDataCache<TKey, TValue> where TKey : notnull
{
    public TValue Get(TKey key);

    public TValue? GetOrDefault(TKey key);

    public IReadOnlyCollection<TValue> GetAll();

    Task RefreshAsync(CancellationToken ct = default);

}
