using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.ValueObjects;

public sealed class CompanyData(string name, string nip, string regon) : ValueObject
{
    public string Name { get; } = name;
    public string Nip { get; } = nip;
    public string Regon {get; } = regon;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Nip;
        yield return Regon;
    }
    
}