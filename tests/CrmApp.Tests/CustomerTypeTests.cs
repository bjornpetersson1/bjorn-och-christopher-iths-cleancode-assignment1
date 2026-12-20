using CrmApp;
namespace CrmApp.Tests;

public class CustomerTypeTests
{
    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customerType = new StandardCustomerType();

        var result = customerType.CalculatePrice(100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customerType = new PremiumCustomerType();

        var result = customerType.CalculatePrice(100);

        Assert.Equal(112.5, result);
    }
}
