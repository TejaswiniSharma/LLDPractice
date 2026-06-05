using Microsoft.Extensions.Configuration;

namespace LLDPractice;

public static class PizzaPriceCalculatorTests
{
    public static void Run()
    {
        Console.WriteLine("\n=== Pizza Price Calculator ===");

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var pricing = new PizzaPricingConfig(config);
        var calculator = new PizzaPriceCalculator(pricing);

        var pizza = new Pizza
        {
            Size = SizeType.Large,
            Crust = CrustType.Thin,
            Sauce = SauceType.BBQ,
            Toppings = [ToppingType.Cheese, ToppingType.Pepperoni, ToppingType.Mushroom]
        };
        Console.WriteLine($"Large + Thin + BBQ + Cheese + Pepperoni + Mushroom: ${calculator.GetPrice(pizza)}");

        var simplePizza = new Pizza
        {
            Size = SizeType.Small,
            Crust = CrustType.Regular,
            Sauce = SauceType.Tomato,
            Toppings = [ToppingType.Cheese]
        };
        Console.WriteLine($"Small + Regular + Tomato + Cheese: ${calculator.GetPrice(simplePizza)}");
    }
}
