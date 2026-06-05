using System.Collections.Concurrent;

namespace LLDPractice;

//1.Number of requests per user per time
//2.What happens if user has used all tokens?
//3.Capacity of bucket, refill rate. 
//Lazy time-based computation (rate limiter)
//4.Whenever user makes a request, I need to check if we have to refill, user(capacity, currTokenCount, lastRefillTime) 
//5.If yes, refill - curr-lastRefillTime - 2mins : 1min-5, 2mins*refillRate- 10 tokens.
//6.if token count >= 1, allow request, reduce token count; , if not return false; Future add into queue

public class TokenBucket
{
    public double currentCount { get; set; }
    public long lastRefillTimeMS { get; set; }
    public readonly object Gate = new();
    public TokenBucket(double count, long refillTimeMs = 0)
    {
        currentCount = count;
        lastRefillTimeMS = refillTimeMs;
    }
}
public class RateLimiter
{
    //Assuming these two are same for all users
    public double refillRate { get; set; }
    public double maxCapacity { get; set; }
    public double refillRateMS { get; set; }
    ConcurrentDictionary<int, TokenBucket> _buckets = new ConcurrentDictionary<int, TokenBucket>();
    
    public RateLimiter(int cap, double rate)
    {
        refillRate = rate;
        maxCapacity = cap;
        refillRateMS = refillRate / 1000.0;
    }

    public bool IsValidRequest(int userId)
    {
        var userBucket = _buckets.GetOrAdd(userId, _ => new TokenBucket(maxCapacity, 
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
        
        lock (userBucket.Gate)
        {
           Refill(userBucket);
            if (userBucket.currentCount >= 1)
            {
                userBucket.currentCount -= 1;
                return true;
            }
            return false; 
        }
    }

    private void Refill(TokenBucket currTokenBucket)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); 
        var diff = now - currTokenBucket.lastRefillTimeMS;
        if (diff <= 0)
        { 
            return;
        } 
        double update = diff * refillRateMS; 
        currTokenBucket.currentCount = Math.Min(maxCapacity, currTokenBucket.currentCount + update); 
        currTokenBucket.lastRefillTimeMS = now;
    }
}