


using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Serilog;

namespace AuthService.Common.Cache;

public class StaticDataCache<TKey, TValue> : IStaticDataCache<TKey, TValue>, IDisposable where TKey : notnull
{
    private readonly Func<IServiceProvider, Task<IEnumerable<TValue>> > _loader;
    private readonly Func<TValue, TKey> _keySelector;
    private readonly TimeSpan _refreshInterval;
    private ConcurrentDictionary<TKey, TValue> _cache = new();
    private volatile bool _loaded = false;
    private readonly Timer _timer;
    private IServiceProvider _serviceProvider;

    public StaticDataCache(
        Func<IServiceProvider, Task<IEnumerable<TValue>>> loader,
        Func<TValue, TKey> keySelector,
        IServiceProvider serviceProvider,
        TimeSpan? refershInterval = null
    )
    {
        _loader = loader;
        _keySelector = keySelector;
        _serviceProvider = serviceProvider;
        _refreshInterval = refershInterval ?? TimeSpan.FromHours(24);
        _timer = new Timer(async _ => await RefreshAsync(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }
    public TValue Get(TKey key)
    {
        EnsureLoaded();
        return _cache.TryGetValue(key, out var value) ? value 
        : throw new KeyNotFoundException($"Static cache miss: {typeof(TValue).Name} with key '{key}' not found");
    }

    public IReadOnlyCollection<TValue> GetAll()
    {
        EnsureLoaded();
        return _cache.Values.ToList().AsReadOnly();
    }

    public TValue? GetOrDefault(TKey key)
    {
        EnsureLoaded();
        return _cache.TryGetValue(key, out var value) ? value : default;
    }

    public async Task RefreshAsync(CancellationToken ct = default)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var items = await _loader(scope.ServiceProvider);
            var newCache = new ConcurrentDictionary<TKey, TValue>(
                items.Select(item => new KeyValuePair<TKey, TValue>(_keySelector(item), item))
            );
            _cache = newCache;
            _loaded = true;

            Log.Information("Cache refreshed: {Type} loaded {Count} items", typeof(TValue).Name, newCache.Count);
            _timer.Change(_refreshInterval, Timeout.InfiniteTimeSpan);
        } catch (Exception ex)
        {
            Log.Error(ex.Message, "Failed to refresh cache type {Type", typeof(TValue).Name);
            if (!_loaded) throw;
        }
    }

    private void EnsureLoaded()
    {
        if (!_loaded) throw new InvalidOperationException($"Static cache for {typeof(TValue).Name} not initialized. " +
                "Ensure WarmupAsync is called on startup.");
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }


}