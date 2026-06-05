namespace LLDPractice;

public static class LRUPracticeTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== LRU Practice ===");

        LRUPractice lru = new LRUPractice(5);
        lru.Put(1, 1);
        lru.Put(2, 2);
        lru.Put(3, 3);
        lru.Put(4, 4);
        lru.Put(5, 5);
        lru.Put(6, 6);
        lru.Put(7, 7);
        lru.Get(3);
        lru.Put(8, 8);
    }
}
