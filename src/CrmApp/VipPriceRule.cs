namespace CrmApp;

public class VipPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer) => customer.Type == "VIP";
    public decimal Calculate(decimal dealValue) => dealValue * 1.25m - dealValue * 0.2m;
}
