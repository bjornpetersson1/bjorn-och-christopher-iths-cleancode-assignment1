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
        
        var customerAnna = _svc.GetById(1)!;
        Assert.Equal("Ogiltig e-post", excep.Message);
        Assert.Equal("anna@example.test", customerAnna.Email);        
    }

    [Fact]
    public void Update_name_with_empty_string_throws_exception_and_doesnt_alter_existing_customer()
    {
        var updateCustomerWith = new Customer { Id = 1, Name = "", Email = "anna@newemail.com"};

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Update(updateCustomerWith));

        var customerAnna = _svc.GetById(1)!;
        Assert.Equal("Namn saknas", excep.Message);
        Assert.Equal("Anna Exempel", customerAnna.Name);
        Assert.Equal("anna@example.test", customerAnna.Email);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Theory]
    [InlineData(null)]
    [InlineData("     ")]
    public void Update_saves_null_or_whitespace_name(string? name)
    {
        var updateCustomerWith = new Customer { Id = 1, Name = name!, Email = "anna@newemail.com"};

        _svc.Update(updateCustomerWith);

        var updatedCustomer = _svc.GetById(1)!;
        Assert.Equal(name, updatedCustomer.Name);
    }
    
    [Fact]
    public void Update_customer_saves_four_fields()
    {
        var updateCustomerWith = new Customer { Id = 1, Name = "Björn", Email = "bjorn@email.se", Company = "Björns El AB", DealValue = 124.78};

        _svc.Update(updateCustomerWith);

        var updatedCustomer = _svc.GetById(1)!;
        Assert.Equal("Björn", updatedCustomer.Name);
        Assert.Equal("bjorn@email.se", updatedCustomer.Email);
        Assert.Equal("Björns El AB", updatedCustomer.Company);
        Assert.Equal(124.78, updatedCustomer.DealValue);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Update_type_and_status_doesnt_alter_the_customer()
    {
        var updateCustomerWith = new Customer { Id = 1, 
                                                Name = "Anna", 
                                                Email = "email@email.se", 
                                                Type = "NotPremium", 
                                                Status = "IceCold"};

        _svc.Update(updateCustomerWith);

        var updatedCustomer = _svc.GetById(1)!;
        Assert.Equal("Standard", updatedCustomer.Type);
        Assert.Equal("Lead", updatedCustomer.Status);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Theory]
    [InlineData("Anna", new[] { 1 })]  
    [InlineData("anna", new int[] { })]
    [InlineData("ANNA", new int[] { })]
    [InlineData("Testsson", new[] { 2 })]
    [InlineData("testsson", new int[] { })]
    public void Search_is_case_sensitive_for_name(string query, int[] expectedResultIds)
    {
        var result = _svc.Search(query);
        var ids = result.Select(c => c.Id).ToArray();

        Assert.Equal(expectedResultIds, ids);
    }

    [Theory]
    [InlineData("Testbolaget", new[] { 2 })]
    [InlineData("testbolaget", new[] { 2 })]
    [InlineData("TESTBOLAGET", new[] { 2 })]
    [InlineData("exempel ab", new[] { 1 })]
    public void Search_is_case_insensitive_for_company(string query, int[] expectedResultIds)
    {
        var result = _svc.Search(query);
        var ids = result.Select(c => c.Id).ToArray();

        Assert.Equal(expectedResultIds, ids);
    }

    [Fact]
    public void Search_matching_both_name_and_company_returns_customer_once()
    {
        var result = _svc.Search("Exempel");
        var ids = result.Select(c => c.Id).ToArray();

        Assert.Equal(new[] { 1 }, ids);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Search_with_empty_query_returns_all_customers()
    {
        var result = _svc.Search("");
        var ids = result.Select(c => c.Id).ToArray();

        Assert.Equal(new int[] { 1, 2 }, ids);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Search_query_is_null_throws_exception()
    {
        Assert.Throws<ArgumentNullException>(() => _svc.Search(null!));
    }
    //Fortsätt med Search och Add sen
}   
