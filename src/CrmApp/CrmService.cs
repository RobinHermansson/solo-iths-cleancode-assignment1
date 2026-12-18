namespace CrmApp;

public interface ICrmService
{
    void Archive(int id);
}

public class CrmService : ICrmService
{

    private readonly ICustomerRepository _customerRepository;
    public CrmService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public void Archive(int id)
    {
        _customerRepository.GetById(id)?.Archive();
    }

}
