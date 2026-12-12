namespace CrmApp;

public class StandardPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Standard";
    public double Calculate(double dealValue) => dealValue * 1.25;
}
