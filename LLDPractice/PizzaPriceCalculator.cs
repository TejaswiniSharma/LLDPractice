using Microsoft.Extensions.Configuration;

public enum CrustType { Thin, Thick, Regular }

public enum SauceType { Tomato, Alfredo, BBQ }

public enum ToppingType { Cheese, Pepperoni, Mushroom, Onion, Pineapple }

public enum SizeType { Small, Medium, Large }

public class PizzaPricingConfig
{
    private readonly IConfigurationRoot _config;

    public PizzaPricingConfig(IConfigurationRoot config)
    {
        _config = config;
    }

    public int Get(CrustType crust)     => _config.GetValue<int>($"PizzaPricing:Crust:{crust}");
    public int Get(SauceType sauce)     => _config.GetValue<int>($"PizzaPricing:Sauce:{sauce}");
    public int Get(ToppingType topping) => _config.GetValue<int>($"PizzaPricing:Topping:{topping}");
    public int Get(SizeType size)       => _config.GetValue<int>($"PizzaPricing:Size:{size}");
}

public class Pizza
{
    public CrustType Crust { get; set; }
    public SauceType Sauce { get; set; }
    public List<ToppingType> Toppings { get; set; } = new();
    public SizeType Size { get; set; }
}

public class PizzaPriceCalculator
{
    private readonly PizzaPricingConfig _pricing;

    public PizzaPriceCalculator(PizzaPricingConfig pricing)
    {
        _pricing = pricing;
    }

    public int GetPrice(Pizza pizza)
    {
        return _pricing.Get(pizza.Crust) + _pricing.Get(pizza.Sauce) + _pricing.Get(pizza.Size)
               + pizza.Toppings.Sum(t => _pricing.Get(t));
    }
}
