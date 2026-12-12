namespace CrmApp;

public class PremiumPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "Premium";
    public double Calculate(double dealValue) => (dealValue - dealValue * 0.1) * 1.25;
}
