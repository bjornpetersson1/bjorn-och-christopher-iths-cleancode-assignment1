using CrmApp.Data;

namespace CrmApp.Tests;

[Collection("Store")]
public class RepositoryTests
{
    [Fact]
    public void Two_customer_repositories_do_not_share_customers()
    {
        var first = new CustomerRepository();
        var second = new CustomerRepository();

        first.Add(new Customer { Name = "Bara i första" });

        Assert.DoesNotContain(second.GetAll(), c => c.Name == "Bara i första");
    }

    [Fact]
    public void Two_note_repositories_do_not_share_notes()
    {
        var first = new NoteRepository();
        var second = new NoteRepository();

        first.Add(new Note { Text = "Bara i första" });

        Assert.DoesNotContain(second.GetAll(), n => n.Text == "Bara i första");
    }
}
