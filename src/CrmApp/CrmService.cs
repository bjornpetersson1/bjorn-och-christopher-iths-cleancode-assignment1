using CrmApp.Data;

namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService
{
    private readonly ICustomerRepository _customers;

    public CrmService(ICustomerRepository customers)
    {
        _customers = customers;
    }
    public List<Customer> GetAll() => _customers.GetAll();

    public Customer? GetById(int id) => _customers.GetById(id);

    public void Add(Customer c)
    {
        if (_customers.GetAll().Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");

        _customers.Add(c);
    }

    public void Update(Customer c)
    {
        var old = _customers.GetById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");

        _customers.Update(c);
    }

    public void Delete(int id)
    {
        Store.Customers.RemoveAll(c => c.Id == id);
    }

    public void Archive(int id)
    {
        GetById(id)?.Archive();
    }

    public List<Customer> Search(string q)
    {
        return Store.Customers
            .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
            .ToList();
    }

    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note n)
    {
        n.Id = Store.Notes.Count + 1;
        Store.Notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }

    public double GetTotalValue() => Store.Customers.Sum(c => c.DealValue);

    public void SendWelcomeMail(Customer c)
    {
        Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
    }

    public string Stats()
    {
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in Store.Customers)
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        Console.WriteLine(r);
        return r;
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in Store.Customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}
