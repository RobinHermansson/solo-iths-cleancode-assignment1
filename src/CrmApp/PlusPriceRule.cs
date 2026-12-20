namespace CrmApp;

public class PlusPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Plus";

    public decimal Calculate(decimal dealValue)  => (dealValue - dealValue * 0.2m) * 1.25m;
}
