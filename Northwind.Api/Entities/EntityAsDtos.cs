using Northwind.Api.Entities;

namespace Northwind.Api.Entities;

public static class EntityAsDtos
{
    public static CustomerDto AsDto(this Customer customer)
    {
        return new CustomerDto(
            customer.CustomerID,
            customer.CompanyName,
            customer.ContactName,
            customer.ContactTitle,
            customer.Address,
            customer.City,
            customer.Region,
            customer.PostalCode,
            customer.Country,
            customer.Phone,
            customer.Fax
        );
    }
}