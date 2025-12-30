using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects.Contact;

public sealed class PhoneEntry(string number, PhoneType type) : ValueObject
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Number { get; } = number;
    public PhoneType Type { get; } = type;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Number;
        yield return Type;
    }
}