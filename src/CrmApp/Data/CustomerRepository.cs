namespace CrmApp.Data;

public class CustomerRepository : ICustomerRepository
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);
    public void Add(Customer c)
    {
        c.Id = Store.Customers.Count + 1;
        Store.Customers.Add(c);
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
    public void Delete(int id) => Store.Customers.RemoveAll(c => c.Id == id);
}
