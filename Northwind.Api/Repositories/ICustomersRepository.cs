using Northwind.Api.Entities;

namespace Northwind.Api.Repositories;

public interface ICustomersRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(string id);
    Task<Customer> CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}