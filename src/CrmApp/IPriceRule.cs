namespace CrmApp;

public interface IPriceRule
{
    bool AppliesTo(Customer customer);
    decimal Calculate(decimal dealValue);
}
