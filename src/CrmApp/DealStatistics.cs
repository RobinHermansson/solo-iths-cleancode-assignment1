namespace CrmApp;

public class DealStatistics
{
    public double GetTotalValue(IEnumerable<Customer> customers)
    {
        return customers.Sum(c => c.DealValue);
    }
    private double GetAverage(IEnumerable<Customer> customers)
    {
        return GetTotalValue(customers) / customers.Count();
    }

    public string GetDealSummary(IEnumerable<Customer> customers)
    {

        IEnumerable<Customer> activeCustomers = customers.Where(c => c.Status == "Active");
        IEnumerable<Customer> leadCustomers = customers.Where(c => c.Status == "Lead");
        IEnumerable<Customer> lostCustomers = customers.Where(c => c.Status == "Lost");
        string summary = "";
        if (activeCustomers.Count() > 0) summary += $"Active: {activeCustomers.Count()} st, snitt {GetAverage(activeCustomers)}\n";
        if (leadCustomers.Count() > 0) summary += $"Lead: {leadCustomers.Count()} st, snitt {GetAverage(leadCustomers)}\n";
        if (lostCustomers.Count() > 0) summary += $"Lost: {lostCustomers.Count()} st, snitt {GetAverage(lostCustomers)}\n";
        Console.WriteLine(summary);
        return summary;
    }
}
