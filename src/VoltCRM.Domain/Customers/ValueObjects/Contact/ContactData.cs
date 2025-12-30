using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects.Contact;

public sealed class ContactData(
    IEnumerable<EmailEntry> emails,
    IEnumerable<PhoneEntry> phones,
    IEnumerable<AddressEntry> addresses,
    PreferredContactMethod? preferred)
    : ValueObject
{
    public IReadOnlyList<EmailEntry> Emails { get; } = emails.ToList();
    public IReadOnlyList<PhoneEntry> Phones { get; } = phones.ToList();
    public IReadOnlyList<AddressEntry> Addresses { get; } = addresses.ToList();
    public PreferredContactMethod? Preferred { get; } = preferred;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Emails;
        yield return Phones;
        yield return Addresses;
        yield return Preferred;
    }
}