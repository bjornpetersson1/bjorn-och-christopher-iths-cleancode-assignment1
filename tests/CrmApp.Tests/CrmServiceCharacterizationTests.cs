using System;

namespace CrmApp.Tests;

[Collection("Store")]
public class CrmServiceCharacterizationTests
{
    private readonly CrmService _svc = new();

    public CrmServiceCharacterizationTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
        Store.Notes = new List<Note>();
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Update_with_unknown_id_falls_through_silently()
    {
        var unkownCustomer = new Customer { Id = 99, Name = "Unknownid Example", Email = "example@test.se" };
        
        _svc.Update(unkownCustomer);
        
        var names = Store.Customers.Select(c => c.Name);
        Assert.Equal(2, Store.Customers.Count);
        Assert.DoesNotContain(unkownCustomer.Name, names);
    }

    [Fact]
    public void Update_with_invalid_email_throws_exception_and_doesnt_alter_existing_customer()
    {
        var updateCustomerWith = new Customer { Id = 1,Name = "New Anna", Email = "annas-nya-email"};

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Update(updateCustomerWith));
        
        var customerAnna = _svc.GetById(1);
        Assert.Equal("Ogiltig e-post", excep.Message);
        Assert.Equal("anna@example.test", customerAnna.Email);        
    }
}
