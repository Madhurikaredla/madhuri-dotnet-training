using SampleApp.Api.Models;

namespace SampleApp.Api.Repositories;

public interface ICustomerDBRepository
{
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);

    Task<Customer> CreateCustomerAsync(Customer customer);

    Task<Customer?> UpdateCustomerAsync(int id, Customer customer);

    Task<Customer?> DeleteCustomerAsync(int id);

    Task<bool> CustomerExistsAsync(int id);
}