namespace CrmApp;

public class VipPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "VIP";
    public double Calculate(double dealValue) => dealValue * 1.25 - dealValue * 0.2;
}
