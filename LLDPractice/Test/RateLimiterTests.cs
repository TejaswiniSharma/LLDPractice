namespace LLDPractice;

public static class RateLimiterTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== Rate Limiter ===");

        RateLimiter rl = new RateLimiter(5, 1.0);
        Console.WriteLine($"User 1 request 1: {rl.IsValidRequest(1)}");
        for (int i = 2; i <= 7; i++)
            Console.WriteLine($"User 1 request {i}: {rl.IsValidRequest(1)}");
        Console.WriteLine($"User 2 request 1: {rl.IsValidRequest(2)}");
    }
}
