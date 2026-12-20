namespace CrmApp;

public class StandardPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Standard";
    public decimal Calculate(decimal dealValue) => dealValue * 1.25m;
}
