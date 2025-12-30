using VoltCRM.Domain.Common;

namespace VoltCRM.Domain.Customers.Events;

public sealed class CustomerCreatedEvent(Customer customer) : DomainEvent
{
    public Customer Customer { get; } = customer;
}