using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects.Contact;

public sealed class PreferredContactMethod(ContactChannel channel, Guid? emailId, Guid? phoneId) : ValueObject
{
    public ContactChannel Channel { get; } = channel;
    public Guid? EmailId { get; } = emailId;
    public Guid? PhoneId { get; } = phoneId;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Channel;
        yield return EmailId;
        yield return PhoneId;
    }
}