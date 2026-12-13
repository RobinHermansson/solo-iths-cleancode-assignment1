namespace CrmApp;

public class DealStatistics
{
    public double GetTotalValue(IEnumerable<Customer> customers)
    {
        return customers.Sum(c => c.DealValue);
    }

    public string GetAverageValue()
    {
        return "";
    }
}
