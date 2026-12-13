namespace CrmApp;

public class DealStatistics
{
    public double GetTotalValue(IEnumerable<Customer> customers)
    {
        return customers.Sum(c => c.DealValue);
    }

    public string GetDealSummary(IEnumerable<Customer> customers)
    {

        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in customers)
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        Console.WriteLine(r);
        return r;

    }
}
