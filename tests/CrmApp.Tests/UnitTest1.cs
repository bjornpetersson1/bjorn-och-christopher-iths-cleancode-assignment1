using System.Globalization;
using CrmApp;
using CrmApp.Data;

namespace CrmApp.Tests;
//Christopher tar PricingTests
//Bra: Beskrivande namn
//Dåligt:
//Hårdkodat pris.
//Bara ett värde per typ.
//VIP förklarar inte varför VIP betalar 105.
//Bode använda decimal när det handlar om pengar.
public class PricingTests
{
    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Standard" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Premium" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(105, result);
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Fact]
    public void Unknown_types_pays_as_standard_types()
    {
        var customer = new Customer { Type = "" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Fact]
    public void Lowercase_vip_pays_as_standard_type()
    {
        var customer = new Customer { Type = "vip" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Fact]
    public void Standard_customer_returning_minus_125_for_the_price_of_minus_100()
    {
        var customer = new Customer { Type = "Standard" };

        var result = Pricing.Calc(customer, -100);

        Assert.Equal(-125, result);
    }

    [Fact]
    public void Standard_customer_pays_0_for_the_price_of_0()
    {
        var customer = new Customer { Type = "Standard" };

        var result = Pricing.Calc(customer, 0);

        Assert.Equal(0, result);
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Fact]
    public void VIP_price_with_decimals_has_rounding_error()
    {
        var customer = new Customer { Type = "VIP" };

        var result = Pricing.Calc(customer, 19.99);

        Assert.Equal(20.989499999999996, result);
    }

}

public class HelpersTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        //Kontrollerar enbart om email innehåller "@", fattas "." efter "@". Samt whitespace och min length
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }

    [Fact]
    public void Email_with_only_at_sign_is_accepted()
    {
        //Varför ett test på detta? Den godkänner något som är fel.
        Assert.True(Helpers.IsValidEmail("@"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        //Borde vara en theory och testa med och utan domän:
        //[Theory]
        // [InlineData("anna@example.test", true)]
        // [InlineData("anna@", false)]
        // [InlineData("anna", false)]
        Assert.False(Helpers.IsValidEmail("anna@"));
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Theory]
    [InlineData("anna@")]
    [InlineData(" @ ")]
    [InlineData("@@")]
    public void At_is_always_an_accepted_email(string email)
    {
        var result = Helpers.IsValidEmail(email);

        Assert.True(result);
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Theory]
    [InlineData(100.50, "100,5 kr")]
    [InlineData(100.59, "100,59 kr")]
    [InlineData(00.005, "0,005 kr")]
    public void Money_does_not_get_rounded(double cash, string expected)
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");

            var result = Helpers.Money(cash);

            Assert.Equal(expected, result);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    //karakterisering: nuvarande beteende = misstänkt
    [Theory]
    [InlineData("VIP", "** Anna (Firman)")]
    [InlineData("vip", "Anna (Firman)")]
    [InlineData("Premium", "* Anna (Firman)")]
    [InlineData("premium", "Anna (Firman)")]
    public void Lower_or_upper_case_type_matters(string customerType, string expected)
    {
        var customer = new Customer {Name = "Anna", Company = "Firman", Type = customerType};

        var result = Helpers.Fmt(customer);

        Assert.Equal(expected, result);
    }
}

[Collection("Store")]
public class CrmServiceTests
{
    private readonly CrmService _svc = new CrmService(new CustomerRepository(), new NoteRepository());

    public CrmServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
        Store.Notes = new List<Note>();
    }
//Christopher
//Dåligt: Kontrollerar bara om svaret är en single, inte om single stämmer.
    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }
//Christopher
// Dåligt: Resultatet anna kan komma från namn eller email.
// Vad händer om någon heter Johanna?
// Testa med stora och små bokstäver
    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _svc.Search("anna");

        Assert.Single(result);
    }
//Christopher
// Dåligt: Cecilia är ID 3 om varje ny Customer är count + 1 så David får också ID 3.
// Namnet på testet beskriver resultatet och inte regeln.
    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_3()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        //Krockar med Add_after_delete_gives_the_new_customer_id_3() testet.
        //Om Add inte fungerar så går testet genom eftersom ett id alltid är unikt.
        //Namnet på testet kan vara tydligare, tex "Add_After_Delete_Does_Not_Reuse_Existing_Id"
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _svc.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Archiving_a_premium_customer_is_not_supported()
    {
        //Testar inte motsatsen
        //Bo är PremiumCustomer och Type premium, vilken testas?
        Assert.Throws<NotSupportedException>(() => _svc.Archive(2));
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        //Valute bör vara decimal
        //Svaret kommer från ingenstans
        //Borde vara fler testfall
        var total = _svc.GetTotalValue();

        Assert.Equal(2230.3, total);
    }
}
