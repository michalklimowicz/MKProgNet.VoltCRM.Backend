using VoltCRM.Domain.Common;
using VoltCRM.Domain.Customers.Events;
using VoltCRM.Domain.Customers.ValueObjects;
using VoltCRM.Domain.Customers.ValueObjects.Contact;

namespace VoltCRM.Domain.Customers;

public sealed class Customer : AggregateRoot
{
    public CustomerId Id { get; }
    public CustomerType Type { get; }
    
    public PersonData? Person { get; private set; }
    public CompanyData? Company { get; private set; }
    public ContactData Contact { get; private set; }

    private Customer(
        CustomerId id,
        CustomerType type,
        PersonData? person,
        CompanyData? company,
        ContactData contact)
    {
        Id = id;
        Type = type;
        Person = person;
        Company = company;
        Contact = contact;
    }

    public static Customer CreatePerson(
        PersonData person,
        ContactData contact)
    {
        var customer = new Customer(
            CustomerId.CreateUnique(),
            CustomerType.Person,
            person,
            null,
            contact);
        
        customer.AddDomainEvent(new CustomerCreatedEvent(customer));
        
        return customer;
    }

    public static Customer CreateCompany(
        CompanyData company,
        ContactData contact)
    {
        var customer = new Customer(
            CustomerId.CreateUnique(),
            CustomerType.Company,
            null,
            company,
            contact
        );
        
        customer.AddDomainEvent(new CustomerCreatedEvent(customer));

        return customer;
    }

    public void UpdatePerson(PersonData person, ContactData contact)
    {
        Person = person;
        Contact = contact;
        AddDomainEvent(new CustomerUpdatedEvent(this));
    }

    public void UpdateCompany(CompanyData company, ContactData contact)
    {
        Company = company;
        Contact = contact;
        AddDomainEvent(new CustomerUpdatedEvent(this));
    }

    public void Delete()
    {
        AddDomainEvent(new CustomerDeletedEvent(this));
    }
}