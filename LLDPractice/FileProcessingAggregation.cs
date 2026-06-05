namespace LLDPractice;

public class ExpenseRecord
{
    public string CustomerId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly DateSpent { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class FileProcessingAggregation
{
    private readonly List<ExpenseRecord> _records;

    public FileProcessingAggregation(string filePath)
    {
        _records = File.ReadAllLines(filePath)
            .Skip(1)
            .Select(line =>
            {
                var parts = line.Split(',');
                return new ExpenseRecord
                {
                    CustomerId = parts[0],
                    Amount = decimal.Parse(parts[1]),
                    DateSpent = DateOnly.Parse(parts[2]),
                    Category = parts[3]
                };
            })
            .ToList();
    }

    public Dictionary<string, decimal> TotalByCustomer()
        => _records
            .GroupBy(r => r.CustomerId)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));

    public Dictionary<string, decimal> TotalByCategory()
        => _records
            .GroupBy(r => r.Category)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));

    public Dictionary<string, decimal> TotalByMonth()
        => _records
            .GroupBy(r => r.DateSpent.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));

    public Dictionary<string, decimal> AverageByCategory()
        => _records
            .GroupBy(r => r.Category)
            .ToDictionary(g => g.Key, g => Math.Round(g.Average(r => r.Amount), 2));

    public (string CustomerId, decimal Amount) TopSpender()
    {
        var top = TotalByCustomer().MaxBy(kv => kv.Value);
        return (top.Key, top.Value);
    }

    public decimal TotalByCustomerInDateRange(string customerId, DateOnly startDate, DateOnly endDate)
        => _records
            .Where(r => r.CustomerId == customerId && r.DateSpent >= startDate && r.DateSpent <= endDate)
            .Sum(r => r.Amount);

    public void PrintReport()
    {
        Console.WriteLine("\n=== Expense Report Aggregation ===");

        Console.WriteLine("\n-- Total Spent by Customer --");
        foreach (var (id, total) in TotalByCustomer().OrderBy(kv => kv.Key))
            Console.WriteLine($"  {id}: ${total:F2}");

        Console.WriteLine("\n-- Total Spent by Category --");
        foreach (var (cat, total) in TotalByCategory().OrderByDescending(kv => kv.Value))
            Console.WriteLine($"  {cat}: ${total:F2}");

        Console.WriteLine("\n-- Total Spent by Month --");
        foreach (var (month, total) in TotalByMonth())
            Console.WriteLine($"  {month}: ${total:F2}");

        Console.WriteLine("\n-- Average Spend per Category --");
        foreach (var (cat, avg) in AverageByCategory())
            Console.WriteLine($"  {cat}: ${avg:F2}");

        var (topId, topAmount) = TopSpender();
        Console.WriteLine($"\n-- Top Spender --");
        Console.WriteLine($"  {topId}: ${topAmount:F2}");
    }
}
