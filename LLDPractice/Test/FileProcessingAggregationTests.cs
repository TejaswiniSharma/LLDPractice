namespace LLDPractice;

public static class FileProcessingAggregationTests
{
    public static void Run()
    {
        string csvPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../ExpenseReport.csv"));
        var aggregation = new FileProcessingAggregation(csvPath);

        aggregation.PrintReport();

        decimal total = aggregation.TotalByCustomerInDateRange("CUST001", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        Console.WriteLine($"\nCUST001 spend (Jan–Mar 2026): ${total:F2}");
    }
}
