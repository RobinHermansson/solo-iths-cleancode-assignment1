namespace CrmApp;

public static class Store
{
    public static List<Customer> Customers = new()
    {
        new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 1250.10m },
        new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", Status = "Active", DealValue = 980.20m },
        new Customer { Id = 3, Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Type = "VIP", Status = "Lead", DealValue = 5000 },
        new Customer { Id = 4, Name = "David Fiktiv", Email = "david@example.test", Company = "Fiktiv Data AB", Type = "Standard", Status = "Lost", DealValue = 300.5m },
        new Customer { Id = 5, Name = "Åsa Demo", Email = "asa@example.test", Company = "Demo Sverige", Type = "Standard", Status = "Active", DealValue = 750 },
        new PremiumCustomer { Id = 6, Name = "Erik Prov", Email = "erik@example.test", Company = "Provet AB", Type = "Premium", Status = "Lead", DealValue = 2100.75m },
        new Customer { Id = 7, Name = "Frida Mock", Email = "frida@example.test", Company = "Mockup Handel", Type = "Standard", Status = "Active", DealValue = 410 },
        new Customer { Id = 8, Name = "Gustav Fake", Email = "gustav@example.test", Company = "Fake Fabriker", Type = "VIP", Status = "Active", DealValue = 12000 },
        new Customer { Id = 9, Name = "Hanna Syntet", Email = "hanna@example.test", Company = "Syntet Tjänster", Type = "Standard", Status = "Lead", DealValue = 99.9m },
        new Customer { Id = 10, Name = "Ivar Dummy", Email = "ivar@example.test", Company = "Dummy Design", Type = "Standard", Status = "Active", DealValue = 640 },
        new Customer { Id = 11, Name = "Johanna Tänkt", Email = "johanna@example.test", Company = "Tänkt Konsult", Type = "Premium", Status = "Lead", DealValue = 1800 },
    };

    public static List<Note> Notes = new()
    {
        new Note { Id = 1, CustomerId = 1, Text = "Ring om offerten", Due = DateTime.Today.AddDays(-2) },
        new Note { Id = 2, CustomerId = 3, Text = "Skicka avtal", Due = DateTime.Today },
        new Note { Id = 3, CustomerId = 8, Text = "Boka möte", Due = DateTime.Today.AddDays(3) },
        new Note { Id = 4, CustomerId = 2, Text = "Följ upp faktura", Due = DateTime.Today.AddDays(1) },
    };
}
