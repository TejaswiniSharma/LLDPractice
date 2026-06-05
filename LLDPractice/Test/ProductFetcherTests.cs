namespace LLDPractice;

public static class ProductFetcherTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== Product Fetcher ===");

        var products = new Dictionary<string, Product>
        {
            ["P001"] = new Product { Name = "Wireless Headphones", Price = 99.99,  Brand = "Sony",     Category = "Electronics", Rating = 4.5, IsOnSale = true,  DiscountPercentage = 20 },
            ["P002"] = new Product { Name = "Running Shoes",       Price = 120.00, Brand = "Nike",     Category = "Footwear",    Rating = 4.2, IsOnSale = false, DiscountPercentage = 0  },
            ["P003"] = new Product { Name = "Coffee Maker",        Price = 49.99,  Brand = "Breville", Category = "Appliances",  Rating = 4.7, IsOnSale = true,  DiscountPercentage = 15 },
            ["P004"] = new Product { Name = "Yoga Mat",            Price = 35.00,  Brand = "Lululemon",Category = "Fitness",     Rating = 4.3, IsOnSale = false, DiscountPercentage = 0  },
            ["P005"] = new Product { Name = "Sunglasses",          Price = 199.99, Brand = "RayBan",   Category = "Accessories", Rating = 4.6, IsOnSale = true,  DiscountPercentage = 30 },
        };

        var fetcher = new ProductFetcher(products);

        Print("On Sale", fetcher.GetProductsOnSale());
        Print("Electronics (single filter)", fetcher.Filter(new CategoryFilter("Electronics")));
        Print("On Sale + Rating >= 4.5 (multi filter)", fetcher.Filter(new OnSaleFilter(), new MinRatingFilter(4.5)));
        Print("Sony under $150 (multi filter)", fetcher.Filter(new PriceRangeFilter(0, 150), new BrandFilter("Sony")));
    }

    private static void Print(string label, List<Product> products)
    {
        Console.WriteLine($"\n  -- {label} --");
        foreach (var p in products)
            Console.WriteLine($"    {p.Name,-25} ${p.Price:F2}  Rating:{p.Rating}  [{p.Brand}]");
    }
}
