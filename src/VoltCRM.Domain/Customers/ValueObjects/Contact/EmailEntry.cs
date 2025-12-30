using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects.Contact;

public sealed class EmailEntry(string email, EmailType type) : ValueObject
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Email { get; } = email;
    public EmailType Type { get; } = type;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Email;
        yield return Type;
    }
}