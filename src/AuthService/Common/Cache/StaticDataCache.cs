using System.Collections.Concurrent;

namespace AuthService.Common.Cache;
public class StaticDataCache<TKey, TValue> : IStaticDataCache<TKey, TValue>, IDisposable where TKey : notnull
{
    private readonly Func<IServiceProvider, Task<IEnumerable<TValue>>> _loader;
    private readonly Func<TValue, TKey> _keySelector;
    private readonly IServiceProvider _serviceProvider;
    private ConcurrentDictionary<TKey, TValue> _cache = new();
    private volatile bool _loaded = false;
    private  readonly TimeSpan _refreshInterval;
    private readonly Timer _timer;
    private readonly ILogger<StaticDataCache<TKey, TValue>> _logger;

    public StaticDataCache(
        Func<IServiceProvider, Task<IEnumerable<TValue>>> Loader,
        Func<TValue, TKey> KeySelector,
        IServiceProvider ServiceProvider,
         TimeSpan RefreshInterval,
        ILogger<StaticDataCache<TKey, TValue>> Logger
    )
    {
        _loader = Loader;
        _keySelector = KeySelector;
        _serviceProvider = ServiceProvider;
        _refreshInterval = RefreshInterval;
        _timer = new Timer(async (_)  => await RefreshAsync(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _logger = Logger;
    }
    public TValue Get(TKey key)
    {
        EnsureLoaded();
        return _cache.TryGetValue(key, out var value) ? value : throw new KeyNotFoundException($"Key {key.ToString()} not found");
    }
    public TValue? GetOrDefault(TKey key)
    {
        EnsureLoaded();
        return _cache.TryGetValue(key, out var value) ? value : default;
    }

    public IReadOnlyCollection<TValue> GetAll()
    {
        EnsureLoaded();
        return _cache.Values.ToList().AsReadOnly();
    }

    public async Task RefreshAsync(CancellationToken ct = default)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var values = await _loader(scope.ServiceProvider);
            _cache = new ConcurrentDictionary<TKey, TValue>(
                values.Select((value) => new KeyValuePair<TKey, TValue> (_keySelector(value), value))
            );
            _loaded = true;

        } catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cache type {type}", typeof(TValue));
            if (!_loaded) throw;
        } finally
        {
            _timer.Change(_refreshInterval, Timeout.InfiniteTimeSpan);
        }
    }

    public void EnsureLoaded()
    {
        if (!_loaded) throw new InvalidOperationException($"Cache of key type {typeof(TKey)} is not loaded");

    }

    public void Dispose()
    {
        _timer.Dispose();
    }
}