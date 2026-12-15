namespace CrmApp;

public class ValidationService
{
    public bool IsEmailValid(string email)
    {
        return email.Contains("@");
    }
}
