namespace CrmApp;

public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Delete(int id);
    List<Customer> Search(string input);
}
