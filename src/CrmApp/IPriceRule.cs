namespace CrmApp;

public interface IPriceRule
{
    bool AppliesTo(Customer customer);
    double Calculate(double dealValue);
}
