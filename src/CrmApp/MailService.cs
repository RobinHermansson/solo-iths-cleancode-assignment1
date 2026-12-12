namespace CrmApp;

public class MailService : IMailService
{
    public void SendWelcomeMail(Customer customer)
    {
        // Not yet implemented, so simply prints a log to console that an email was sent.
        Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }
}
