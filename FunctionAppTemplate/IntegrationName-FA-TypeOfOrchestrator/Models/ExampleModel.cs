namespace IntegrationName_FA_TypeOfOrchestrator.Models;

public record ExampleModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public ExampleModel(
        string firstName, 
        string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public ExampleModel InternalizeFirstName()
        => new(FirstName.ToUpper(), LastName);

    public ExampleModel InternalizeLastName()
        => new(FirstName, LastName.ToUpper());
}
