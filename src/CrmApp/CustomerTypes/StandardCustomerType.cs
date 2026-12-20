namespace CrmApp;

public class StandardCustomerType : ICustomerType
{
    public double CalculatePrice(double price)
    {
        return price * 1.25;
    }
}
