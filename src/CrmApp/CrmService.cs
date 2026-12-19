namespace CrmApp;

public interface ICrmService
{
    void Archive(int id);
    void DeleteCustomer(int id);
}

public class CrmService : ICrmService
{

    private readonly ICustomerRepository _customerRepository;
    private readonly INoteRepository _noteRepository;
    public CrmService(ICustomerRepository customerRepository, INoteRepository noteRepository)
    {
        _customerRepository = customerRepository;
        _noteRepository = noteRepository;
    }
    public void Archive(int id)
    {
        _customerRepository.GetById(id)?.Archive();
    }

    public void DeleteCustomer(int id)
    {
        _noteRepository.DeleteAllForCustomer(id);
        _customerRepository.Delete(id);
    }
}
