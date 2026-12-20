namespace CrmApp.Data;

public class CustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;
    private int _nextId;

    public CustomerRepository() : this(SeedData.Customers()) { }

    public CustomerRepository(List<Customer> customers)
    {
        _customers = customers;
        _nextId = customers.Count == 0 ? 1 : customers.Max(c => c.Id) + 1;
    }

    public List<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);
    public void Add(Customer c)
    {
        c.Id = _nextId++;
        _customers.Add(c);
    }
    public void Update(Customer c)
    {
        var old = GetById(c.Id);

        if (old == null) return;

        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }
    public void Delete(int id) => _customers.RemoveAll(c => c.Id == id);
}
