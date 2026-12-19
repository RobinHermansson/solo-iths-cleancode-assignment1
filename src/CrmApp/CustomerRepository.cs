namespace CrmApp;

public class CustomerRepository : ICustomerRepository
{
    public void Add(Customer customer)
    {
        if (Store.Customers.Any(x => x.Email == customer.Email))
            throw new InvalidOperationException("E-post finns redan");
        customer.Id = Store.Customers.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
        Store.Customers.Add(customer);
    }

    public void Delete(int id)
    {
        Store.Customers.RemoveAll(c => c.Id == id);
    }

    public List<Customer> GetAll()
    {
        return Store.Customers;
    }

    public Customer? GetById(int id)
    {
        return Store.Customers.FirstOrDefault(c => c.Id == id);
    }

    public List<Customer> Search(string input)
    {
        return Store.Customers
            .Where(c => c.Name.Contains(input, StringComparison.InvariantCultureIgnoreCase) || c.Company.Contains(input, StringComparison.InvariantCultureIgnoreCase))
            .ToList();
    }
}
