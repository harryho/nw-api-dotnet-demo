using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Auth;
using Northwind.Api.Entities;
using Northwind.Api.Repositories;

namespace Northwind.Api.Endpoints;

public static class CustomersEndpoints
{
    const string GetCustomerEndpointName = "GetCustomer";

    public static RouteGroupBuilder MapCustomersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("customers")
            .WithTags("Customers");

        group.MapGet("/", GetAllCustomers)
            .WithName("GetAllCustomers")
            .RequireAuthorization(Policies.ReadAccess);

        group.MapGet("/{id}", GetCustomer)
            .WithName(GetCustomerEndpointName)
            .RequireAuthorization(Policies.ReadAccess);

        group.MapPost("/", CreateCustomer)
            .RequireAuthorization(Policies.WriteAccess);

        group.MapPut("/{id}", UpdateCustomer)
            .RequireAuthorization(Policies.WriteAccess);

        group.MapDelete("/{id}", DeleteCustomer)
            .RequireAuthorization(Policies.WriteAccess);

        return group;
    }

    public static async Task<Ok<IEnumerable<CustomerDto>>> GetAllCustomers(
        ICustomersRepository repository)
    {
        var customers = await repository.GetAllAsync();
        return TypedResults.Ok(customers.Select(c => c.AsDto()));
    }

    public static async Task<Results<Ok<CustomerDto>, NotFound>> GetCustomer(
        string id,
        ICustomersRepository repository)
    {
        var customer = await repository.GetByIdAsync(id);
        return customer is not null
            ? TypedResults.Ok(customer.AsDto())
            : TypedResults.NotFound();
    }

    public static async Task<Results<Created<CustomerDto>, Conflict<string>>> CreateCustomer(
        CreateCustomerDto createDto,
        ICustomersRepository repository)
    {
        var customer = new Customer
        {
            CustomerID = createDto.CustomerID,
            CompanyName = createDto.CompanyName,
            ContactName = createDto.ContactName,
            ContactTitle = createDto.ContactTitle,
            Address = createDto.Address,
            City = createDto.City,
            Region = createDto.Region,
            PostalCode = createDto.PostalCode,
            Country = createDto.Country,
            Phone = createDto.Phone,
            Fax = createDto.Fax
        };

        try
        {
            await repository.CreateAsync(customer);
            return TypedResults.Created($"/{GetCustomerEndpointName}/{customer.CustomerID}", customer.AsDto());
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2627)
        {
            // 2627 = Unique constraint violation (PRIMARY KEY, UNIQUE constraint)
            return TypedResults.Conflict($"A customer with ID '{createDto.CustomerID}' already exists.");
        }
    }

    public static async Task<Results<NoContent, NotFound, Conflict<string>>> UpdateCustomer(
        string id,
        UpdateCustomerDto updateDto,
        ICustomersRepository repository)
    {
        var existingCustomer = await repository.GetByIdAsync(id);

        if (existingCustomer is null)
        {
            return TypedResults.NotFound();
        }

        existingCustomer.CompanyName = updateDto.CompanyName;
        existingCustomer.ContactName = updateDto.ContactName;
        existingCustomer.ContactTitle = updateDto.ContactTitle;
        existingCustomer.Address = updateDto.Address;
        existingCustomer.City = updateDto.City;
        existingCustomer.Region = updateDto.Region;
        existingCustomer.PostalCode = updateDto.PostalCode;
        existingCustomer.Country = updateDto.Country;
        existingCustomer.Phone = updateDto.Phone;
        existingCustomer.Fax = updateDto.Fax;

        try
        {
            await repository.UpdateAsync(existingCustomer);
            return TypedResults.NoContent();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2627)
        {
            // 2627 = Unique constraint violation (PRIMARY KEY, UNIQUE constraint)
            return TypedResults.Conflict($"A constraint violation occurred while updating customer '{id}'.");
        }
    }

    public static async Task<Results<NoContent, NotFound>> DeleteCustomer(
        string id,
        ICustomersRepository repository)
    {
        var exists = await repository.ExistsAsync(id);

        if (!exists)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteAsync(id);

        return TypedResults.NoContent();
    }
}