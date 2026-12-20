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
}
