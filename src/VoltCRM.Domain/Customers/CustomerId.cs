using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers;

public sealed class CustomerId(Guid value) : ValueObject
{
    public Guid Value { get; } = value;

    public static CustomerId CreateUnique() => new(Guid.NewGuid());
    
    public static CustomerId FromGuid(Guid value) => new(value);
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}