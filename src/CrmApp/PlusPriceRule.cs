namespace CrmApp;

public class PlusPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Plus";

    public double Calculate(double dealValue)  => (dealValue - dealValue * 0.2) * 1.25;
}
