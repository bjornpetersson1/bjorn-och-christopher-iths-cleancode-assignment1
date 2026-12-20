using System;
using CrmApp.Data;

namespace CrmApp.Tests;

[Collection("Store")]
public class CrmServiceCharacterizationTests
{
    private readonly CrmService _svc = new CrmService(new CustomerRepository(), new NoteRepository());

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

    [Fact]
    public void Add_customer_with_existing_email_throws_Exception()
    {
        var customerToAdd = new Customer {Id = 3, Name = "Björn", Email = "anna@example.test"};

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Add(customerToAdd));
        Assert.Equal("E-post finns redan", excep.Message);
        Assert.Equal(2, Store.Customers.Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    public void Add_customer_changes_id_to_count_plus_one(int idInput)
    {
        var customerToAdd = new Customer {Id = idInput, Name = "Björn", Email = "bjorn@example.test"};

        _svc.Add(customerToAdd);

        Assert.Equal(3, customerToAdd.Id);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Add_customer_after_deleting_not_the_customer_with_the_highest_id_causes_several_customers_with_same_id()
    {
        var customerToAdd = new Customer {Id = 0, Name = "Björn", Email = "bjorn@example.test"};

        _svc.Delete(1);
        _svc.Add(customerToAdd);

        var customersWithIdTwo = Store.Customers.Where(c => c.Id == 2).ToList();
        Assert.Equal(2, customersWithIdTwo.Count);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Add_duplicate_email_check_is_case_sensitive()
    {
        var customerToAdd = new Customer { Name = "Björn", Email = "ANNA@example.test" };

        _svc.Add(customerToAdd);

        Assert.Equal(3, Store.Customers.Count);
        Assert.Equal("ANNA@example.test", _svc.GetById(3)!.Email);
    }

    [Theory]
    [InlineData("Björn", "utan-snabel-a", "Ogiltig e-post")]
    [InlineData("", "bjorn@example.test", "Namn saknas")]
    [InlineData("", "", "Namn saknas")]
    public void Add_rejects_invalid_name_or_email(string name, string email, string expectedMessage)
    {
        var customerToAdd = new Customer { Name = name, Email = email };

        var excep = Assert.Throws<InvalidOperationException>(() => _svc.Add(customerToAdd));

        Assert.Equal(expectedMessage, excep.Message);
        Assert.Equal(2, Store.Customers.Count);
    }

    [Fact]
    public void Delete_removes_customer_if_id_exists()
    {
        _svc.Delete(1);

        Assert.Equal(new[] { 2 }, Store.Customers.Select(c => c.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Delete_with_unknown_id_does_nothing_silently()
    {
        _svc.Delete(99);

        Assert.Equal(new[] { 1, 2 }, Store.Customers.Select(c => c.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Delete_removes_all_customers_sharing_the_same_id()
    {
        Store.Customers.Add(new Customer { Id = 2, Name = "Cecilia Dubblett", Email = "cecilia@example.test" });

        _svc.Delete(2);

        Assert.Equal(new[] { 1 }, Store.Customers.Select(c => c.Id));
    }

    [Fact]
    public void Archive_standard_customer_sets_status_to_arkiverad()
    {
        _svc.Archive(1);

        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
        Assert.Equal("Lead", _svc.GetById(2)!.Status);
    }

    // karakterisering: nuvarande beteende, misstänkt (LSP-brott).
    [Fact]
    public void Archive_premium_customer_throws_and_keeps_status()
    {
        var excep = Assert.Throws<NotSupportedException>(() => _svc.Archive(2));

        Assert.Equal("Premiumkunder kan inte arkiveras", excep.Message);
        Assert.Equal("Lead", _svc.GetById(2)!.Status);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Archive_with_unknown_id_does_nothing_silently()
    {
        var excep = Record.Exception(() => _svc.Archive(99));

        Assert.Null(excep);
        Assert.Equal("Lead", _svc.GetById(1)!.Status);
        Assert.Equal("Lead", _svc.GetById(2)!.Status);
    }

    [Fact]
    public void GetById_with_unknown_id_returns_null()
    {
        var customer = _svc.GetById(99);

        Assert.Null(customer);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void GetById_with_duplicate_ids_returns_the_first_customer()
    {
        Store.Customers.Add(new Customer { Id = 2, Name = "Cecilia Dubblett", Email = "cecilia@example.test" });

        var customer = _svc.GetById(2)!;

        Assert.Equal("Bo Testsson", customer.Name);
    }

    [Fact]
    public void AddNote_sets_id_to_count_plus_one_and_ignores_given_id()
    {
        var first = new Note { Id = 42, CustomerId = 1, Text = "Första" };
        var second = new Note { Id = 42, CustomerId = 1, Text = "Andra" };

        _svc.AddNote(first);
        _svc.AddNote(second);

        Assert.Equal(new[] { 1, 2 }, Store.Notes.Select(n => n.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void AddNote_after_DeleteNote_gives_duplicate_ids()
    {
        _svc.AddNote(new Note { CustomerId = 1, Text = "Första" });
        _svc.AddNote(new Note { CustomerId = 2, Text = "Andra" });
        _svc.DeleteNote(1);

        _svc.AddNote(new Note { CustomerId = 1, Text = "Tredje" });

        Assert.Equal(new[] { 2, 2 }, Store.Notes.Select(n => n.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void AddNote_does_not_check_that_customer_exists()
    {
        _svc.AddNote(new Note { CustomerId = 99, Text = "Till ingen" });

        var note = Assert.Single(Store.Notes);
        Assert.Equal(99, note.CustomerId);
    }

    [Fact]
    public void DeleteNote_removes_only_the_note_with_given_id()
    {
        Store.Notes.Add(new Note { Id = 1, CustomerId = 1, Text = "Ett" });
        Store.Notes.Add(new Note { Id = 2, CustomerId = 2, Text = "Två" });

        _svc.DeleteNote(1);

        Assert.Equal(new[] { 2 }, Store.Notes.Select(n => n.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void DeleteNote_with_unknown_id_does_nothing_silently()
    {
        Store.Notes.Add(new Note { Id = 1, CustomerId = 1, Text = "Ett" });

        var exception = Record.Exception(() => _svc.DeleteNote(99));

        Assert.Null(exception);
        Assert.Equal(new[] { 1 }, Store.Notes.Select(n => n.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void DeleteNote_removes_all_notes_sharing_the_same_id()
    {
        Store.Notes.Add(new Note { Id = 1, CustomerId = 1, Text = "Ett" });
        Store.Notes.Add(new Note { Id = 2, CustomerId = 1, Text = "Två" });
        Store.Notes.Add(new Note { Id = 2, CustomerId = 2, Text = "Också två" });

        _svc.DeleteNote(2);

        Assert.Equal(new[] { 1 }, Store.Notes.Select(n => n.Id));
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void GetNotes_returns_the_store_list_itself_so_changes_leak_into_store()
    {
        var notes = _svc.GetNotes();

        notes.Add(new Note { Id = 7, CustomerId = 1, Text = "Bakvägen" });

        var stored = Assert.Single(Store.Notes);
        Assert.Equal("Bakvägen", stored.Text);
    }

    [Fact]
    public void Stats_gives_count_and_average_per_status()
    {
        Store.Customers[0].Status = "Active";
        Store.Customers[0].DealValue = 100;
        Store.Customers[1].Status = "Lead";
        Store.Customers[1].DealValue = 200;

        var result = _svc.Stats();

        Assert.Equal("Active: 1 st, snitt 100\nLead: 1 st, snitt 200\n", result);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void Stats_ignores_archived_customers()
    {
        Store.Customers[0].Status = "Arkiverad";
        Store.Customers[0].DealValue = 100;
        Store.Customers[1].Status = "Lead";
        Store.Customers[1].DealValue = 200;

        var result = _svc.Stats();

        Assert.Equal("Lead: 1 st, snitt 200\n", result);
    }

    [Fact]
    public void Stats_with_no_customers_returns_empty_string()
    {
        Store.Customers.Clear();

        var result = _svc.Stats();

        Assert.Equal("", result);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Theory]
    [InlineData("sv-SE", "Active: 2 st, snitt 12,5\n")]
    [InlineData("en-US", "Active: 2 st, snitt 12.5\n")]
    public void Stats_average_is_formatted_with_current_culture(string culture, string expected)
    {
        Store.Customers[0].Status = "Active";
        Store.Customers[0].DealValue = 10;
        Store.Customers[1].Status = "Active";
        Store.Customers[1].DealValue = 15;
        var originalCulture = System.Globalization.CultureInfo.CurrentCulture;

        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(culture);

            var result = _svc.Stats();

            Assert.Equal(expected, result);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void ExportCsv_writes_header_and_id_name_email_per_customer()
    {
        var result = _svc.ExportCsv();

        Assert.Equal("id;namn;epost\n1;Anna Exempel;anna@example.test\n2;Bo Testsson;bo@example.test\n", result);
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void ExportCsv_does_not_escape_semicolon_in_name()
    {
        Store.Customers[0].Name = "Anna; VD";

        var result = _svc.ExportCsv();

        var annaRow = result.Split('\n')[1];
        Assert.Equal("1;Anna; VD;anna@example.test", annaRow);
        Assert.Equal(4, annaRow.Split(';').Length);
    }

    [Fact]
    public void ExportCsv_with_no_customers_returns_only_header()
    {
        Store.Customers.Clear();

        var result = _svc.ExportCsv();

        Assert.Equal("id;namn;epost\n", result);
    }

    [Fact]
    public void SendWelcomeMail_writes_message_to_console()
    {
        var originalOut = Console.Out;
        var output = new StringWriter();

        try
        {
            Console.SetOut(output);

            _svc.SendWelcomeMail(Store.Customers[0]);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        Assert.Equal("Skickar mejl till anna@example.test: Välkommen Anna Exempel" + Environment.NewLine, output.ToString());
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void SendWelcomeMail_does_not_validate_email()
    {
        var customer = new Customer { Name = "Ogiltig Adress", Email = "inte-en-adress" };
        var originalOut = Console.Out;
        var output = new StringWriter();

        try
        {
            Console.SetOut(output);

            _svc.SendWelcomeMail(customer);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        Assert.Equal("Skickar mejl till inte-en-adress: Välkommen Ogiltig Adress" + Environment.NewLine, output.ToString());
    }

    // karakterisering: nuvarande beteende, misstänkt.
    [Fact]
    public void SendWelcomeMail_with_null_customer_unintentionally_throws_NullReferenceException()
    {
        Assert.Throws<NullReferenceException>(() => _svc.SendWelcomeMail(null!));
    }
}
