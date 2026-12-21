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

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customerType = new VipCustomerType();

        var result = customerType.CalculatePrice(100);

        Assert.Equal(105, result);
    }

    [Fact]
    public void Standard_customer_can_be_archived()
    {
        var customer = new Customer();

        Assert.True(customer.CanArchive);
    }

    [Fact]
    public void Premium_customer_cannot_be_archived()
    {
        Customer customer = new PremiumCustomer();

        Assert.False(customer.CanArchive);
    }

    [Fact]
    public void Reseller_pays_thirty_percent_less_before_vat()
    {
        var customerType = new ResellerCustomerType();

        var result = customerType.CalculatePrice(100);

        Assert.Equal(87.5, result);
    }
}
