namespace CrmApp;

public class PremiumPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Premium";
    public decimal Calculate(decimal dealValue) => (dealValue - dealValue * 0.1m) * 1.25m;
}
