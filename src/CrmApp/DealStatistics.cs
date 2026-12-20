using System.Globalization;

namespace CrmApp;

public class DealStatistics
{
    public decimal GetTotalValue(IEnumerable<Customer> customers)
    {
        return customers.Where(c => c.Status != "Arkiverad").Sum(c => c.DealValue);
    }
    private decimal GetAverage(IEnumerable<Customer> customers)
    {
        return customers.Sum(c => c.DealValue) / customers.Count();
    }

    private string FormatPriceToSwedishCultureString(decimal input)
    {
        return Math.Round(input, 2, MidpointRounding.AwayFromZero).ToString("F2", CultureInfo.GetCultureInfo("sv-SE"));
    }
    public string GetDealSummary(IEnumerable<Customer> customers)
    {

        IEnumerable<Customer> activeCustomers = customers.Where(c => c.Status == "Active");
        IEnumerable<Customer> leadCustomers = customers.Where(c => c.Status == "Lead");
        IEnumerable<Customer> lostCustomers = customers.Where(c => c.Status == "Lost");
        string summary = "";
        if (activeCustomers.Count() > 0) summary += $"Active: {activeCustomers.Count()} st, snitt {FormatPriceToSwedishCultureString(GetAverage(activeCustomers))}\n";
        if (leadCustomers.Count() > 0) summary += $"Lead: {leadCustomers.Count()} st, snitt {FormatPriceToSwedishCultureString(GetAverage(leadCustomers))}\n";
        if (lostCustomers.Count() > 0) summary += $"Lost: {lostCustomers.Count()} st, snitt {FormatPriceToSwedishCultureString(GetAverage(lostCustomers))}\n";
        Console.WriteLine(summary);
        return summary;
    }
}
