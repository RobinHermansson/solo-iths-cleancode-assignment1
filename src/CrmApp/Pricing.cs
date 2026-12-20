namespace CrmApp;

public class Pricing
{
    private readonly IPriceRule _defaultRule;
    private readonly IEnumerable<IPriceRule> _rules;
    
    public Pricing([FromKeyedServices("defaultRule")] IPriceRule defaultRule, IEnumerable<IPriceRule> rules)
    {
        _defaultRule = defaultRule;
        _rules = rules;
    }
    public decimal CalculatePrice(Customer customer, decimal price)
    {
        var foundRule = _rules.FirstOrDefault(r => r.AppliesTo(customer));
        if (foundRule != null) {
            return foundRule.Calculate(price);
        }
        return _defaultRule.Calculate(price);
    }
}
