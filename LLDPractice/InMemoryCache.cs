using System.Collections.Concurrent;

namespace LLDPractice;
//Assume up to ~1M keys, ~10K writes/sec, ~50K reads/sec.
//1;If item is not in cache, add it to cache with a TTL. 
//2.Next time when you are trying to retrive that element from cache, check if ttl-now > 0. 
//If yes return that element from cache and also update expiry += TTL;
//If not delete element from cache and return false(item not available);
//Count - return current cache count
//Lazy but also have an active scheduler - cleaning up often
//For this, simpler way is to use a minHeap

public class CacheItem
{
    public int key { get; set; }
    public int value { get; set; }
    public long expiration {get;set;}
    public CacheItem(int key, int value, long expiration)
    {
        this.key = key;
        this.value = value;
        this.expiration = expiration;
    }
}

public class InMemoryCache : IDisposable
{
    public ConcurrentDictionary<int, CacheItem> Cache { get; set; }

    public PriorityQueue<CacheItem, long> MinHeap; 

    private readonly object heapLock = new();
    private readonly Timer sweeper;
    
    public InMemoryCache()
    {
        Cache = new ConcurrentDictionary<int, CacheItem>();
        MinHeap = new PriorityQueue<CacheItem, long>();
        sweeper = new Timer(_ => Sweep(100), null, (long)100, 100);
    }

    public long NowMs()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); 
    }
    
    public void Set(int key, int value, long ttl)
    {
        long expiresAt = NowMs() + ttl;
        var entry = new CacheItem(key, value, expiresAt);  // atomic replace, no mutation
        Cache.TryAdd(key, entry);
        lock (heapLock) { MinHeap.Enqueue(entry, expiresAt); }
    }

    public int Get(int key)
    {
        if (Cache.TryGetValue(key, out CacheItem cacheItem))
        {
            if (cacheItem.expiration > NowMs())
            {
                return cacheItem.value; 
            }
            Remove(key);
        }
        return -1;
    }

    public void Remove(int key)
    {
        Cache.TryRemove(key, out CacheItem cacheItem);
    }
    
    public int GetCount()
    {
        return Cache.Count;
    }
    
    private void Sweep(int maxEvictions)
    {
        long now = NowMs();
        int evicted = 0;
        lock (heapLock)
        {
            while (evicted < maxEvictions &&  MinHeap.Count > 0
                   && MinHeap.TryPeek(out var top, out long expiresAt)
                   && expiresAt <= now)
            {
                MinHeap.Dequeue();
                if (Cache.TryGetValue(top.key, out var current)
                    && current.expiration == expiresAt)
                {
                    Cache.TryRemove(current.key, out _);    
                }
                evicted++;
            }
        }
    } public void Dispose() => sweeper.Dispose();
}