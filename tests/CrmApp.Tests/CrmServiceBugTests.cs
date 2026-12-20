using CrmApp.Data;

namespace CrmApp.Tests;

[Collection("Store")]
public class CrmServiceBugTests
{
    private readonly CrmService _svc = new CrmService(new CustomerRepository(), new NoteRepository());
    private readonly List<Customer> _customers;
    private readonly List<Note> _notes;

    public CrmServiceBugTests()
    {
        _customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 100 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 200 },
        };
        _notes = new List<Note>();
        Store.Customers = _customers;
        Store.Notes = _notes;
        Store.NextCustomerId = 3;
        Store.NextNoteId = 1;
    }

    [Theory]
    [InlineData("Anna", new[] { 1 })]
    [InlineData("anna", new[] { 1 })]
    [InlineData("ANNA", new[] { 1 })]
    [InlineData("testsson", new[] { 2 })]
    public void Search_finds_name_regardless_of_case(string query, int[] expectedIds)
    {
        var result = _svc.Search(query);

        Assert.Equal(expectedIds, result.Select(c => c.Id).ToArray());
    }

    [Fact]
    public void Add_after_Delete_gives_unique_customer_ids()
    {
        _svc.Delete(1);

        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void AddNote_after_DeleteNote_gives_unique_note_ids()
    {
        _svc.AddNote(new Note { CustomerId = 1, Text = "Första" });
        _svc.AddNote(new Note { CustomerId = 2, Text = "Andra" });
        _svc.DeleteNote(1);

        _svc.AddNote(new Note { CustomerId = 1, Text = "Tredje" });

        var ids = _svc.GetNotes().Select(n => n.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Stats_counts_archived_customers()
    {
        _svc.Archive(1);

        var result = _svc.Stats();

        Assert.Contains("Arkiverad: 1 st, snitt 100\n", result);
    }

    [Fact]
    public void Update_rejects_email_that_IsValidEmail_rejects()
    {
        var update = new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@" };

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Update(update));

        Assert.Equal("Ogiltig e-post", excep.Message);
        Assert.Equal("anna@example.test", _svc.GetById(1)!.Email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Update_rejects_missing_name(string? name)
    {
        var update = new Customer { Id = 1, Name = name!, Email = "anna@example.test" };

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Update(update));

        Assert.Equal("Namn saknas", excep.Message);
        Assert.Equal("Anna Exempel", _svc.GetById(1)!.Name);
    }

    [Fact]
    public void Add_rejects_existing_email_regardless_of_case()
    {
        var customer = new Customer { Name = "Björn", Email = "ANNA@example.test" };

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Add(customer));

        Assert.Equal("E-post finns redan", excep.Message);
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void ExportCsv_quotes_field_containing_semicolon()
    {
        _svc.GetById(1)!.Name = "Anna; VD";

        var result = _svc.ExportCsv();

        var annaRow = result.Split('\n')[1];
        Assert.Equal("1;\"Anna; VD\";anna@example.test", annaRow);
    }

    [Fact]
    public void GetPage_shows_every_customer_on_some_page()
    {
        var customers = Enumerable.Range(1, 7).Select(i => new Customer { Id = i }).ToList();

        var shown = Enumerable.Range(0, 3)
            .SelectMany(page => _svc.GetPage(customers, page, 3))
            .Select(c => c.Id)
            .ToArray();

        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, shown);
    }

    [Fact]
    public void SaveNewCustomer_reports_failure_when_email_already_exists()
    {
        var result = _svc.SaveNewCustomer("Anna Två", "anna@example.test", "Exempel AB", "Standard", 0);

        Assert.False(result.Success);
        Assert.Equal("E-post finns redan", result.Message);
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void GetCustomerName_for_deleted_customer_gives_placeholder()
    {
        _svc.Delete(1);

        var result = _svc.GetCustomerName(1);

        Assert.Equal("(raderad kund)", result);
    }

    [Fact]
    public void SaveNewCustomer_rejects_negative_deal_value()
    {
        var result = _svc.SaveNewCustomer("Cecilia", "cecilia@example.test", "Cecilia AB", "Standard", -100);

        Assert.False(result.Success);
        Assert.Equal("Dealvärdet kan inte vara negativt", result.Message);
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Update_rejects_negative_deal_value()
    {
        var update = new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", DealValue = -100 };

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Update(update));

        Assert.Equal("Dealvärdet kan inte vara negativt", excep.Message);
        Assert.Equal(100, _svc.GetById(1)!.DealValue);
    }

    [Fact]
    public void SaveNewCustomer_rejects_whitespace_name()
    {
        var result = _svc.SaveNewCustomer("   ", "cecilia@example.test", "Cecilia AB", "Standard", 0);

        Assert.False(result.Success);
        Assert.Equal("Namn saknas", result.Message);
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SaveNewCustomer_rejects_missing_company(string company)
    {
        var result = _svc.SaveNewCustomer("Cecilia", "cecilia@example.test", company, "Standard", 0);

        Assert.False(result.Success);
        Assert.Equal("Företag saknas", result.Message);
        Assert.Equal(2, _svc.GetAll().Count);
    }
}
