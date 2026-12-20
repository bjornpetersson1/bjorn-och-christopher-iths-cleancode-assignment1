namespace CrmApp;

public class VipCustomerType : ICustomerType
{
    public double CalculatePrice(double price)
    {
        return price * 1.25 - price * 0.2;
    }
}
