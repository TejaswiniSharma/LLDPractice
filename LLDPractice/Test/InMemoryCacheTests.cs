namespace LLDPractice;

public static class InMemoryCacheTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== In-Memory Cache ===");

        InMemoryCache cache = new InMemoryCache();
        cache.Set(1, 1, 4);
        cache.Set(2, 2, 2);
        cache.Set(3, 3, 1);
        Console.WriteLine($"Get(1): {cache.Get(1)}");
        Console.WriteLine($"Get(2): {cache.Get(2)}");
        Console.WriteLine($"Get(3): {cache.Get(3)}");
        Console.WriteLine($"Count: {cache.GetCount()}");
    }
}
