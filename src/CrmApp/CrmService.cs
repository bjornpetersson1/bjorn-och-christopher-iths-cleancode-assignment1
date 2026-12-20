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
    List<Customer> GetPage(List<Customer> customers, int page, int pageSize);
    SaveResult SaveNewCustomer(string name, string email, string company, string type, double dealValue);
    string GetCustomerName(int customerId);
}

public record SaveResult(bool Success, string Message);

public class CrmService : ICrmService
{
    private readonly ICustomerRepository _customers;
    private readonly INoteRepository _notes;

    public CrmService(ICustomerRepository customers, INoteRepository notes)
    {
        _customers = customers;
        _notes = notes;
    }

    public List<Customer> GetAll() => _customers.GetAll();

    public Customer? GetById(int id) => _customers.GetById(id);

    public void Add(Customer c)
    {
        Validate(c);

        if (_customers.GetAll().Any(x => x.Email.ToLower() == c.Email.ToLower()))
            throw new InvalidOperationException("E-post finns redan");

        _customers.Add(c);
    }

    private static void Validate(Customer c)
    {
        if (string.IsNullOrWhiteSpace(c.Name))
            throw new InvalidOperationException("Namn saknas");
        if (c.Email == "")
            throw new InvalidOperationException("E-post saknas");
        if (!c.Email.Contains("@") || !Helpers.IsValidEmail(c.Email))
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.DealValue < 0)
            throw new InvalidOperationException("Dealvärdet kan inte vara negativt");
    }

    public void Update(Customer c)
    {
        var old = _customers.GetById(c.Id);
        if (old == null) return;

        Validate(c);

        _customers.Update(c);
    }

    public void Delete(int id)
    {
        _customers.Delete(id);
    }

    public void Archive(int id)
    {
        GetById(id)?.Archive();
    }

    public List<Customer> Search(string q)
    {
        ArgumentNullException.ThrowIfNull(q);

        return _customers.GetAll()
            .Where(c => c.Name.ToLower().Contains(q.ToLower()) || c.Company.ToLower().Contains(q.ToLower()))
            .ToList();
    }

    public List<Note> GetNotes() => _notes.GetAll();

    public void AddNote(Note n)
    {
        _notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        _notes.Delete(id);
    }

    public double GetTotalValue() => _customers.GetAll().Sum(c => c.DealValue);

    public void SendWelcomeMail(Customer c)
    {
        Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
    }

    public string Stats()
    {
        int a = 0, b = 0, d = 0, e = 0;
        double sa = 0, sb = 0, sd = 0, se = 0;
        foreach (var x in _customers.GetAll())
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
            else if (x.Status == "Arkiverad") { e++; se += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        if (e > 0) r += "Arkiverad: " + e + " st, snitt " + se / e + "\n";
        Console.WriteLine(r);
        return r;
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in _customers.GetAll())
            s += c.Id + ";" + CsvField(c.Name) + ";" + CsvField(c.Email) + "\n";
        return s;
    }

    private static string CsvField(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    public List<Customer> GetPage(List<Customer> customers, int page, int pageSize)
    {
        return customers.Skip(page * pageSize).Take(pageSize).ToList();
    }

    public SaveResult SaveNewCustomer(string name, string email, string company, string type, double dealValue)
    {
        if (string.IsNullOrWhiteSpace(company))
            return new SaveResult(false, "Företag saknas");
        Customer customer = type == "Premium" ? new PremiumCustomer() : new Customer();
        customer.Name = name;
        customer.Email = email;
        customer.Company = company;
        customer.Type = type;
        customer.Status = "Lead";
        customer.DealValue = dealValue;

        try
        {
            Add(customer);
        }
        catch (InvalidOperationException ex)
        {
            return new SaveResult(false, ex.Message);
        }

        SendWelcomeMail(customer);
        return new SaveResult(true, "Sparat!");
    }

    public string GetCustomerName(int customerId)
    {
        return GetById(customerId)?.Name ?? "(raderad kund)";
    }
}
