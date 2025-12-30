using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects;

public sealed class PersonData(string firstName, string lastName) : ValueObject
{
    public string FirstName { get; } = firstName;
    public string LastName { get; } = lastName;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }
}