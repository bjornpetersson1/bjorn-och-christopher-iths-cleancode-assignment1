namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        if (email.Contains(' ')) return false;

        var parts = email.Split('@');
        if (parts.Length != 2) return false;

        var localPart = parts[0];
        var domain = parts[1];
        if (localPart == "") return false;

        var dotIndex = domain.IndexOf('.');
        return dotIndex > 0 && !domain.EndsWith('.');
    }

    public static string Money(double v)
    {
        return v + " kr";
    }

    // public static string Money2(double v) { return v.ToString("N2") + " SEK"; }

    public static string Fmt(Customer x)
    {
        string r = x.Name + " (" + x.Company + ")";
        if (x.Type == "VIP") r = "** " + r;
        if (x.Type == "Premium") r = "* " + r;
        return r;
    }

    public static double OldCalc(double a, int t)
    {
        // gammal prisberäkning, används inte längre
        if (t == 1) return a * 1.25;
        if (t == 2) return a * 1.125;
        return a * 1.05;
    }
}

public static class Pricing
{
    private static readonly ICustomerType DefaultType = new StandardCustomerType();

    private static readonly Dictionary<string, ICustomerType> Types = new()
    {
        ["Standard"] = DefaultType,
        ["Premium"] = new PremiumCustomerType(),
        ["VIP"] = new VipCustomerType(),
        ["Reseller"] = new ResellerCustomerType(),
    };

    public static double Calc(Customer c, double price)
    {
        if (!Types.TryGetValue(c.Type, out var customerType))
        {
            customerType = DefaultType;
        }
        return RoundingToOre(customerType.CalculatePrice(price));
    }

    private static double RoundingToOre(double price)
    {
        var decimalPrice = ((decimal)price);
        return (double)Math.Round(decimalPrice, 2, MidpointRounding.ToEven);
    }
}
