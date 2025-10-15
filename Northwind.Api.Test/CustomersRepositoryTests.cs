using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;
using Northwind.Api.Entities;
using Northwind.Api.Repositories;

namespace Northwind.Api.Test;

public class CustomersRepositoryTests : IDisposable
{
    private readonly NorthwindContext _context;
    private readonly CustomersRepository _repository;

    public CustomersRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new NorthwindContext(options);
        _repository = new CustomersRepository(_context);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCustomers()
    {
        // Arrange
        await SeedTestData();

        // Act
        var customers = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, customers.Count());
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsCustomer()
    {
        // Arrange
        await SeedTestData();

        // Act
        var customer = await _repository.GetByIdAsync("TEST1");

        // Assert
        Assert.NotNull(customer);
        Assert.Equal("TEST1", customer.CustomerID);
        Assert.Equal("Test Company 1", customer.CompanyName);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        await SeedTestData();

        // Act
        var customer = await _repository.GetByIdAsync("INVALID");

        // Assert
        Assert.Null(customer);
    }

    [Fact]
    public async Task CreateAsync_AddsNewCustomer()
    {
        // Arrange
        var newCustomer = new Customer
        {
            CustomerID = "NEW01",
            CompanyName = "New Company",
            ContactName = "New Contact"
        };

        // Act
        var created = await _repository.CreateAsync(newCustomer);

        // Assert
        Assert.NotNull(created);
        Assert.Equal("NEW01", created.CustomerID);
        
        var exists = await _repository.ExistsAsync("NEW01");
        Assert.True(exists);
    }

    [Fact]
    public async Task UpdateAsync_ModifiesExistingCustomer()
    {
        // Arrange
        await SeedTestData();
        var customer = await _repository.GetByIdAsync("TEST1");
        Assert.NotNull(customer);
        
        customer.CompanyName = "Updated Company";
        customer.ContactName = "Updated Contact";

        // Act
        await _repository.UpdateAsync(customer);

        // Assert
        var updated = await _repository.GetByIdAsync("TEST1");
        Assert.NotNull(updated);
        Assert.Equal("Updated Company", updated.CompanyName);
        Assert.Equal("Updated Contact", updated.ContactName);
    }

    [Fact]
    public async Task DeleteAsync_RemovesCustomer()
    {
        // Arrange
        await SeedTestData();

        // Act
        await _repository.DeleteAsync("TEST1");

        // Assert
        var exists = await _repository.ExistsAsync("TEST1");
        Assert.False(exists);
    }

    [Fact]
    public async Task ExistsAsync_WithExistingId_ReturnsTrue()
    {
        // Arrange
        await SeedTestData();

        // Act
        var exists = await _repository.ExistsAsync("TEST1");

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_WithNonExistingId_ReturnsFalse()
    {
        // Arrange
        await SeedTestData();

        // Act
        var exists = await _repository.ExistsAsync("INVALID");

        // Assert
        Assert.False(exists);
    }

    private async Task SeedTestData()
    {
        var customers = new[]
        {
            new Customer
            {
                CustomerID = "TEST1",
                CompanyName = "Test Company 1",
                ContactName = "Contact 1",
                Country = "USA"
            },
            new Customer
            {
                CustomerID = "TEST2",
                CompanyName = "Test Company 2",
                ContactName = "Contact 2",
                Country = "UK"
            }
        };

        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}