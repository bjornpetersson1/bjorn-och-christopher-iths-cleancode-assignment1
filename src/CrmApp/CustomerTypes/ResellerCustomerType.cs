namespace CrmApp;

public class ResellerCustomerType : ICustomerType
{
    public double CalculatePrice(double price)
    {
        return (price - price * 0.3) * 1.25;
    }
}
