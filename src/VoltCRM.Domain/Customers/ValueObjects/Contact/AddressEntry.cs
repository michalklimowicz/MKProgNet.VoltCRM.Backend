using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects.Contact;

public sealed class AddressEntry(string street, string city, string postalCode, string country, AddressType type)
    : ValueObject
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Street { get; } = street;
    public string City { get; } = city;
    public string PostalCode { get; } = postalCode;
    public string Country { get; } = country;
    public AddressType Type { get; } = type;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return PostalCode;
        yield return Country;
        yield return Type;
    }
}