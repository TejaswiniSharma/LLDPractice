public interface IProductFilter
{
    bool Apply(Product product);
}

public class CategoryFilter(string category) : IProductFilter
{
    public bool Apply(Product p) => p.Category == category;
}

public class BrandFilter(string brand) : IProductFilter
{
    public bool Apply(Product p) => p.Brand == brand;
}

public class PriceRangeFilter(double min, double max) : IProductFilter
{
    public bool Apply(Product p) => p.Price >= min && p.Price <= max;
}

public class MinRatingFilter(double minRating) : IProductFilter
{
    public bool Apply(Product p) => p.Rating >= minRating;
}

public class OnSaleFilter : IProductFilter
{
    public bool Apply(Product p) => p.IsOnSale;
}

public class ProductFetcher
{
    private readonly Dictionary<string, Product> _products;

    public ProductFetcher(Dictionary<string, Product> products)
    {
        _products = products;
    }

    public Product GetProduct(string productId)
    {
        return _products[productId];
    }

    public List<Product> GetProductsOnSale()
    {
        return _products.Values.Where(p => p.IsOnSale).ToList();
    }

    public List<Product> Filter(params IProductFilter[] filters)
        => _products.Values.Where(p => filters.All(f => f.Apply(p))).ToList();
}

public class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public double Rating { get; set; }
    public string Brand { get; set; }
    public string Image { get; set; }
    public string ImageUrl { get; set; }
    public bool IsOnSale { get; set; }
    public double DiscountPercentage { get; set; }
}
