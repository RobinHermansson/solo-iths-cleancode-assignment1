namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
}

public class CrmService : ICrmService
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer c)
    {
        if (Store.Customers.Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        c.Id = Store.Customers.Count + 1;
        Store.Customers.Add(c);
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

}
