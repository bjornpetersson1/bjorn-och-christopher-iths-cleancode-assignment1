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
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        if (c.Email == "")
            throw new InvalidOperationException("E-post saknas");
        if (!c.Email.Contains("@") || !Helpers.IsValidEmail(c.Email))
            throw new InvalidOperationException("Ogiltig e-post");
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
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in _customers.GetAll())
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
        foreach (var c in _customers.GetAll())
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }

    public List<Customer> GetPage(List<Customer> customers, int page, int pageSize)
    {
        return customers.Skip(page * pageSize).Take(pageSize - 1).ToList();
    }

    public SaveResult SaveNewCustomer(string name, string email, string company, string type, double dealValue)
    {
        if (name != "")
        {
            if (email != "")
            {
                if (email.Contains("@"))
                {
                    if (Helpers.IsValidEmail(email))
                    {
                        try
                        {
                            Customer tmp;
                            if (type == "Premium") tmp = new PremiumCustomer();
                            else tmp = new Customer();
                            tmp.Name = name;
                            tmp.Email = email;
                            tmp.Company = company;
                            tmp.Type = type;
                            tmp.Status = "Lead";
                            tmp.DealValue = dealValue;
                            Add(tmp);
                            SendWelcomeMail(tmp);
                        }
                        catch { }
                        return new SaveResult(true, "Sparat!");
                    }
                    else { return new SaveResult(false, "Ogiltig e-post"); }
                }
                else { return new SaveResult(false, "Ogiltig e-post"); }
            }
            else { return new SaveResult(false, "E-post saknas"); }
        }
        else { return new SaveResult(false, "Namn saknas"); }
    }

    public string GetCustomerName(int customerId)
    {
        return GetById(customerId).Name;
    }
}
