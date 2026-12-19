using System.Net.Mail;

namespace CrmApp;

public class ValidationService
{
    public bool IsEmailValid(string input)
    {
        return MailAddress.TryCreate(input, out MailAddress? email) && email.Host.Contains(".");
    }
}
