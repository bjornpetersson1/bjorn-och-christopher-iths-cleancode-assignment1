namespace CrmApp.Data;
public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);

}
