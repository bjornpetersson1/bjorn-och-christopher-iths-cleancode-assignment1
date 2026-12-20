namespace CrmApp;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Company { get; set; } = "";
    public string Type { get; set; } = "Standard";
    public string Status { get; set; } = "Lead";
    public double DealValue { get; set; }

    public virtual bool CanArchive => true;

    public virtual void Archive()
    {
        Status = "Arkiverad";
    }
}

public class PremiumCustomer : Customer
{
    public override bool CanArchive => false;

    public override void Archive()
    {
        throw new NotSupportedException("Premiumkunder kan inte arkiveras");
    }
}

public class Note
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = "";
    public DateTime Due { get; set; }
    public bool Done { get; set; }
}
