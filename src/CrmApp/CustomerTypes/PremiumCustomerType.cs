namespace CrmApp;

public class PremiumCustomerType : ICustomerType
{
    public double CalculatePrice(double price)
    {
        return (price - price * 0.1) * 1.25;
    }
}
