namespace CrmApp.Tests;

public class PricingTests
{
    private readonly Pricing _pricecalc;
    public PricingTests()
    {
        _pricecalc = new Pricing(new StandardPriceRule(), new List<IPriceRule>() { new StandardPriceRule(), new VipPriceRule(), new PremiumPriceRule(), new PlusPriceRule() });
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

        Assert.Equal(112.5m, result);
    }
    [Fact]
    public void Plus_customer_gets_20_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Plus" };

        var result = _pricecalc.CalculatePrice(customer, 100);

        Assert.Equal(100, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = _pricecalc.CalculatePrice(customer, 100);

        Assert.Equal(105, result);
    }
    [Fact]
    public void Calculating_PremiumCustomer_Price_With_Awkward_Numbers_Is_Exact()
    {
        var customer = new Customer { Type = "Premium" };
        var result = _pricecalc.CalculatePrice(customer, 980.20m);
        Assert.Equal(1102.725m, result);
    }
    [Theory]
    [InlineData("premium")]
    [InlineData("vip")]
    // This issue is currently acceptable as there is a guard in place where the Customer Type can only be selected through the frontend dropdown that always provides the correct Customer Type.
    // When the dropdown in Customers.razor is no longer used or when a database is in place this test needs to be looked at to confirm no other ways of adding customer types is possible.
    public void CalculatePrice_Is_Case_Sensitive_Causing_Fallback_To_Standard_Pricing(string input)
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
    private readonly CustomerRepository _repo = new();
    private readonly NoteRepository _noteRepository = new();
    private readonly CrmService _svc;

    public CrmServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10m },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20m },
        };
        Store.Notes = new List<Note>
        {
            new Note() {Id=1, CustomerId = 1},
            new Note() {Id=2, CustomerId = 2}
        };
        _svc = new(_repo, _noteRepository);
    }
    [Fact]
    public void Deleting_Customer_Deletes_That_Customers_Notes_And_Leaves_The_Rest_Untouched()
    {
        _noteRepository.Add(new Note() { CustomerId = 1 });
        _svc.DeleteCustomer(1);
        var customer = _repo.GetById(1);
        Assert.Null(customer);
        var notes = _noteRepository.GetAll().Where(note => note.CustomerId == 1).ToList();
        Assert.Empty(notes);

        Assert.Single(_noteRepository.GetAll().Where(n => n.CustomerId == 2).ToList());
    }
    [Fact]
    public void Archiving_a_premium_customer_does_not_throw_exception_and_does_not_set_status_to_archived()
    {
        var exception = Record.Exception(() => _svc.Archive(2));
        Assert.Null(exception);
        var customer = _repo.GetById(2);
        Assert.NotNull(customer);
        Assert.NotEqual("Arkiverad", customer.Status);
    }
    [Fact]
    public void Known_Code_Smell_Archiving_A_Customer_Sets_Status_To_String_Arkiverad()
    {
        _svc.Archive(1);
        var customer = _repo.GetById(1);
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

        var archivedCustomers = _repo.GetAll().Where(customer => customer.Status == "Arkiverad");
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
        customers.Add(new Customer { Status = "Lead", DealValue = 1250.10m });
        customers.Add(new Customer { Status = "Lead", DealValue = 980.20m });
        customers.Add(new Customer { Status = "Active", DealValue = 1250.10m });
        customers.Add(new Customer { Status = "Lost", DealValue = 1150.20m });
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal("Active: 1 st, snitt 1250,10\nLead: 2 st, snitt 1115,15\nLost: 1 st, snitt 1150,20\n", stats);
    }
    [Fact]
    public void GetDealSummary_Excludes_Archived_Customers_In_Calculations()
    {
        var customers = new List<Customer>() {
            new Customer() { Status = "Arkiverad", DealValue=99},
            new Customer() {Status = "Lead", DealValue=980.20m }
        };
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal("Lead: 1 st, snitt 980,20\n", stats);
    }
    [Fact]
    public void GetDealSummary_Can_Handle_Zero_Customers_And_Returns_Empty_String()
    {
        var customers = new List<Customer>();
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal("", stats);
    }
    [Fact]
    public void GetDealSummary_Handles_Rounding_Correctly_Where_Double_Datatype_Does_Not()
    {
        double doubleValue1 = 111.20;
        double doubleValue2 = 221.20;
        double doubleValue3 = 331.20;

        var doubleSum = doubleValue1 + doubleValue2 + doubleValue3;
        var doubleAverage = doubleSum / 3;
        Assert.Equal(221.19999999999996, doubleAverage);

        var customers = new List<Customer>() {
            new Customer() { DealValue = 111.20m} ,
            new Customer() { DealValue = 221.20m} ,
            new Customer() { DealValue = 331.20m}
        };
        var stats = _dealStatistics.GetDealSummary(customers);

        Assert.Equal("Lead: 3 st, snitt 221,20\n", stats);
    }
    [Fact]
    public void GetDealSummary_Rounds_Average_Half_Away_From_Zero()
    {
        var customers = new List<Customer>() {
            new Customer() { DealValue = 0.12m} ,
            new Customer() { DealValue = 0.13m} ,
        };
        var stats = _dealStatistics.GetDealSummary(customers);
        Assert.Equal("Lead: 2 st, snitt 0,13\n", stats);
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

    [Theory]
    [InlineData("")]
    [InlineData("@anna")]
    [InlineData("anna@example")]
    public void Malformed_email_is_invalid(string input)
    {
        Assert.False(_sut.IsEmailValid(input));
    }

    [Theory]
    [InlineData("a@e.e")]
    [InlineData("a_e@e_a.swiss")]
    [InlineData("Anna <anna@example.com>")] // is deliberately allowed.
    [InlineData(" anna@example.com ")] // Is trimmed in the Frontend.
    public void Wellformed_email_is_valid(string input)
    {
        Assert.True(_sut.IsEmailValid(input));
    }

    [Fact]
    public void Email_with_only_at_sign_is_not_accepted()
    {
        Assert.False(_sut.IsEmailValid("@"));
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
    public NoteRepositoryTests()
    {
        // The following is just temporary until CustomerRepository is added.
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10m },
        };
        Store.Notes = new List<Note>();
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
    public void Add_Only_Adds_Unique_Ids_After_Delete()
    {
        _sut.Add(new Note());
        _sut.Add(new Note());

        _sut.Delete(1);
        _sut.Add(new Note());

        var ids = _sut.GetAll().Select(n => n.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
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
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10m },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20m },
        };
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _sut.Search("testbolaget");
        Assert.Single(result);
        Assert.Equal("Testbolaget", result[0].Company);
    }

    [Theory]
    [InlineData("Ett Exempelnamn")]
    [InlineData("KoNsTiGtNaMn")]
    public void Search_finds_customer_by_name_in_any_case(string input)
    {
        _sut.Add(new Customer() { Name = input });
        var result = _sut.Search(input.ToUpperInvariant());

        Assert.Single(result);
        Assert.Equal(input, result[0].Name);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_the_highest_existing_unique_id()
    {
        _sut.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _sut.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _sut.Add(newCustomer);

        Assert.Equal(4, newCustomer.Id);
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
}
