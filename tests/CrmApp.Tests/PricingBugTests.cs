namespace CrmApp.Tests;

public class PricingBugTests
{
    [Theory]
    [InlineData("Standard", 0.01, 0.01)]
    [InlineData("Premium", 9.99, 11.24)]
    [InlineData("VIP", 19.99, 20.99)]
    public void Calc_rounds_to_whole_ore(string type, double price, double expected)
    {
        var customer = new Customer { Type = type };

        var result = Pricing.Calc(customer, price);

        Assert.Equal(expected, result);
    }
}
