namespace CrmApp.Tests;

public class PricingTests
{
    private readonly Pricing _pricecalc;
    public PricingTests()
    {
        _pricecalc = new Pricing(new StandardPriceRule(), new List<IPriceRule>() { new StandardPriceRule(), new VipPriceRule(), new PremiumPriceRule() });
    }
    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Standard" };

        var result = _pricecalc.CalculatePrice(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Premium" };

        var result = _pricecalc.CalculatePrice(customer, 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = _pricecalc.CalculatePrice(customer, 100);

        Assert.Equal(105, result);
    }
    [Fact]
    // Can't find why specifically 980.20 causes this, as other numbers I've tried seems to round well. At any rate, prices/money should be of type Decimal.
    public void Known_Bug_Calculating_PremiumCustomer_Price_Produces_Rounding_Error_With_Decimals()
    {
        var customer = new Customer { Type = "Premium" };
        var result = _pricecalc.CalculatePrice(customer, 980.20);
        Assert.Equal(1102.7250000000001, result);
    }
    [Theory]
    [InlineData("premium")]
    [InlineData("vip")]
    public void Known_Bug_VIP_And_Premium_In_Lowercase_Receive_Fallback_Pricing(string input)
    {
        var customer = new Customer() { Type = input };
        var result = _pricecalc.CalculatePrice(customer, 100);
        Assert.Equal(125, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("randomGibberish")]
    [InlineData(null)]
    // Arguably this should possibly be handled better, as now "randomGibberish" could be allowed as a status which it should not be. Types could be enums perhaps.
    public void Empty_String_Unknown_Or_Null_Customer_Types_Receive_Fallback_Pricing(string? input)
    {
        var customer = new Customer() { Type = input };
        var result = _pricecalc.CalculatePrice(customer, 100);
        Assert.Equal(125, result);
    }
}

[Collection("Console")]
public class CrmServiceTests
{
    private readonly CrmService _svc = new();

    public CrmServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _svc.Search("anna");

        Assert.Single(result);
    }
    [Fact]
    public void Known_Bug_Name_Searches_Are_Case_Sensitive()
    {
        _svc.Add(new Customer() { Name = "KoNsTiGtNaMn", Email = "asd@asd.ds" });
        var lowercaseSearchResult = _svc.Search("konstigtnamn");

        Assert.Empty(lowercaseSearchResult);

        var exactSearchResult = _svc.Search("KoNsTiGtNaMn");

        Assert.Single(exactSearchResult);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_3()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _svc.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Known_Bug_Customers_Can_Share_Id_After_Delete_And_Add()
    {
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Test", Email = "test@test.com" });

        var finds = _svc.GetAll().Where(customer => customer.Id == 2).ToList();
        Assert.Equal(2, finds.Count);
    }

    [Fact]
    public void Archiving_a_premium_customer_is_not_supported()
    {
        Assert.Throws<NotSupportedException>(() => _svc.Archive(2));
    }
    [Fact]
    public void Known_Code_Smell_Archiving_A_Customer_Sets_Status_To_String_Arkiverad()
    {
        _svc.Archive(1);
        var customer = _svc.GetById(1);
        Assert.NotNull(customer);
        Assert.Equal("Arkiverad", customer.Status);
    }

    [Fact]
    public void Known_Code_Smell_Archiving_A_CustomerId_That_Does_Not_Exist_Is_Silently_Ignored()
    {
        var exception = Record.Exception(() => _svc.Archive(-1));
        Assert.Null(exception);


        var exception2 = Record.Exception(() => _svc.Archive(int.MaxValue));
        Assert.Null(exception2);

        var archivedCustomers = _svc.GetAll().Where(customer => customer.Status == "Arkiverad");
        Assert.Empty(archivedCustomers);
    }
}
[Collection("Console")] //in case any other future tests will test console output, does then not interefere with eachother.
public class MailServiceTests
{
    private readonly MailService _mailService = new();

    [Fact]
    public void SendWelcomeMail_Prints_Expected_Text_With_Customer_Values()
    {
        var customer = new Customer() { Name = "Test", Email = "test@test.com" };
        var original = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            _mailService.SendWelcomeMail(customer);
        }
        finally
        {
            Console.SetOut(original);
        }
        Assert.Equal($"Skickar mejl till {customer.Email}: Välkommen {customer.Name}" + Environment.NewLine, writer.ToString());
    }
}
[Collection("Console")]
public class DealStatisticsTests
{
    private readonly DealStatistics _dealStatistics = new();

    [Fact]
    public void GetTotalValue_Returns_Total_Sum_Of_All_Deal_Values()
    {
        List<Customer> fromOutside = new() {
            new Customer() {Status = "Lead", DealValue=100},
            new Customer() {Status = "Active", DealValue=200},
            new Customer() {Status = "Lost", DealValue=300},
        };

        var result = _dealStatistics.GetTotalValue(fromOutside);
        Assert.Equal(600, result);
    }
    [Fact]
    public void Known_Bug_GetTotalValue_Includes_Archived_Customers_DealValue()
    {
        List<Customer> customers = new() {
            new Customer() {DealValue = 1, Status="Arkiverad"} ,
            new Customer() {DealValue = 2, Status="Arkiverad"} ,
            new Customer() {DealValue = 3, Status="Lead"}
        };
        var sum = _dealStatistics.GetTotalValue(customers);
        Assert.Equal(6, sum); // Should be 3 if the rest are archived.
    }
    [Fact]
    public void GetDealSummary_Returns_Average_Deal_Values_Per_Customer_Status()
    {
        var customers = new List<Customer>();
        customers.Add(new Customer { Status = "Lead", DealValue = 1250.10 });
        customers.Add(new Customer { Status = "Lead", DealValue = 980.20 });
        customers.Add(new Customer { Status = "Active", DealValue = 1250.10 });
        customers.Add(new Customer { Status = "Lost", DealValue = 1150.20 });
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal($"Active: 1 st, snitt {1250.10}\nLead: 2 st, snitt {1115.15}\nLost: 1 st, snitt {1150.20}\n", stats);
    }
    [Fact]
    public void GetDealSummary_Excludes_Archived_Customers_In_Calculations()
    {
        var customers = new List<Customer>() {
            new Customer() { Status = "Arkiverad", DealValue=99},
            new Customer() {Status = "Lead", DealValue=980.20 }
        };
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal($"Lead: 1 st, snitt {980.20}\n", stats);
    }
    [Fact]
    public void GetDealSummary_Can_Handle_Zero_Customers_And_Returns_Empty_String()
    {
        var customers = new List<Customer>();
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal("", stats);
    }
    [Fact]
    public void Known_Bug_GetDealSummary_And_Other_Uses_Of_Double_Causes_Rounding_Error()
    {
        var customers = new List<Customer>() {
            new Customer() { DealValue = 111.20} ,
            new Customer() { DealValue = 221.20} ,
            new Customer() { DealValue = 331.20}
        };
        var stats = _dealStatistics.GetDealSummary(customers);

        Assert.Equal($"Lead: 3 st, snitt {221.19999999999996}\n", stats);
    }
}

public class ValidationServiceTests
{
    private readonly ValidationService _sut = new();
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(_sut.IsEmailValid("anna@example.test"));
    }

    [Fact]
    public void Known_Bug_Email_with_only_at_sign_is_accepted()
    {
        Assert.True(_sut.IsEmailValid("@"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.False(_sut.IsEmailValid("anna@"));
    }
}

public class ModelsTests
{
    [Fact]
    public void Standard_Customer_CanBeArchived_Is_True()
    {
        var customer = new Customer();
        Assert.True(customer.CanBeArchived);
    }
    [Fact]
    public void PremiumCustomer_CanBeArchived_Is_False()
    {
        var customer = new PremiumCustomer();
        Assert.False(customer.CanBeArchived);
    }
}

[Collection("Console")] // Only temporary, as otherwise the global collection Store might get interfered with
public class NoteRepositoryTests
{
    private readonly NoteRepository _sut = new();
    private readonly CrmService _crmService = new CrmService();

    public NoteRepositoryTests()
    {
        // The following is just temporary until CustomerRepository is added.
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
        };
        Store.Notes = new List<Note>();
    }
    [Fact]
    public void Known_Bug_Deleting_Customer_Leaves_Orphaned_Notes()
    {
        _sut.Add(new Note() { CustomerId = 1 });
        _crmService.Delete(1); // placeholder until CustomerRepository is added.
        var customer = _crmService.GetById(1); // placeholder until CustomerRepository is added.
        Assert.Null(customer);

        var notes = _sut.GetAll().Where(note => note.CustomerId == 1).ToList();
        Assert.Single(notes);
    }
    [Fact]
    public void Add_Adds_A_Single_Note()
    {
        _sut.Add(new Note());
        Assert.Single(_sut.GetAll());
        var notes = _sut.GetAll();
        Assert.Single(notes.Where(n => n.Id == 1).ToList());
    }
    [Fact]
    public void Delete_Deletes_A_Single_Note()
    {
        _sut.Add(new Note());
        _sut.Add(new Note());
        Assert.Single(_sut.GetAll().Where(n => n.Id == 1).ToList());
        Assert.Single(_sut.GetAll().Where(n => n.Id == 2).ToList());

        _sut.Delete(1);
        Assert.Empty(_sut.GetAll().Where(n => n.Id == 1).ToList());
        Assert.Single(_sut.GetAll().Where(n => n.Id == 2).ToList());
    }
    [Fact]
    public void Delete_Does_Nothing_When_Given_A_Note_Id_That_Does_Not_Exist()
    {

        _sut.Add(new Note());
        var notes = _sut.GetAll();
        Assert.Single(notes);
        _sut.Delete(2);
        var notesAfterDelete = _sut.GetAll();
        Assert.Single(notesAfterDelete);
    }
    [Fact]
    public void Known_Bug_Add_Can_Add_NonUnique_Id_To_Note()
    {

        _sut.Add(new Note());
        _sut.Add(new Note());

        _sut.Delete(1);
        _sut.Add(new Note());

        var notes = _sut.GetAll();

        Assert.Equal(2, notes.Where(n => n.Id == 2).ToList().Count);
    }
}
[Collection("Console")] // Only temporary, as otherwise the global collection Store might get interfered with
public class CustomerRepositoryTests
{
    private readonly CustomerRepository _sut = new();
     public CustomerRepositoryTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _sut.Search("testbolaget");
        Assert.Single(result);
        Assert.Equal("Testbolaget", result[0].Company);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _sut.Search("anna");

        Assert.Single(result);
        Assert.Equal("Anna Exempel", result[0].Name);
    }
    [Fact]
    public void Known_Bug_Name_Searches_Are_Case_Sensitive()
    {
        _sut.Add(new Customer() { Name = "KoNsTiGtNaMn", Email = "asd@asd.ds" });
        var lowercaseSearchResult = _sut.Search("konstigtnamn");
        Assert.Empty(lowercaseSearchResult);
        var exactSearchResult = _sut.Search("KoNsTiGtNaMn");
        Assert.Single(exactSearchResult);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_3()
    {
        _sut.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _sut.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _sut.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }
    [Fact]
    public void Add_Throws_InvalidOperationException_When_Adding_Duplicate_Email()
    {
        _sut.Add(new Customer() { Email = "duplicate@duplicate.dup" });
        Assert.Throws<InvalidOperationException>(() => _sut.Add(new Customer() { Email = "duplicate@duplicate.dup" }));
    }
    [Fact]
    public void Delete_Does_Nothing_When_Given_A_Customer_Id_That_Does_Not_Exist()
    {
        var customers = _sut.GetAll();
        Assert.Equal(2, customers.Count);
        _sut.Delete(3);
        var customersAfterDelete = _sut.GetAll();
        Assert.Equal(2, customersAfterDelete.Count);
    }
    [Fact]
    public void Delete_Deletes_A_Single_Customer()
    {
        Assert.Single(_sut.GetAll().Where(c => c.Id == 1).ToList());
        Assert.Single(_sut.GetAll().Where(c => c.Id == 2).ToList());

        _sut.Delete(1);
        Assert.Empty(_sut.GetAll().Where(c => c.Id == 1).ToList());
        Assert.Single(_sut.GetAll().Where(c => c.Id == 2).ToList());
    }
    [Fact]
    public void GetById_Gets_Customer_With_That_Id()
    {
        var customer = _sut.GetById(2);
        Assert.NotNull(customer);
        Assert.Equal(2, customer.Id); 
    }
    [Fact]
    public void GetById_Returns_Nothing_For_Nonexistent_Id()
    {
        var customer = _sut.GetById(3);
        Assert.Null(customer); 
    }
    [Fact]
    public void GetAll_Retrieves_All_Customers()
    {
        var getAllResult = _sut.GetAll();

        Assert.Equal(2, getAllResult.Count);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _sut.Delete(1);
        _sut.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _sut.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _sut.GetAll().Select(c => c.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Known_Bug_Customers_Can_Share_Id_After_Delete_And_Add()
    {
        _sut.Delete(1);
        _sut.Add(new Customer { Name = "Test", Email = "test@test.com" });

        var finds = _sut.GetAll().Where(customer => customer.Id == 2).ToList();
        Assert.Equal(2, finds.Count);
    }
}
