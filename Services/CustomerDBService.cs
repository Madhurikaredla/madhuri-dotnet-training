using SampleApp.Api.Repositories;
using SampleApp.Api.Services;

namespace SampleApp.Api.Models;
public class CustomerDBService : ICustomerServiceDB
{
    private readonly ICustomerDBRepository _customerDBRepository;

    public CustomerDBService(ICustomerDBRepository customerDBRepository)
    {
        _customerDBRepository = customerDBRepository;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _customerDBRepository.GetAllCustomersAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _customerDBRepository.GetCustomerByIdAsync(id);
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        return await _customerDBRepository.CreateCustomerAsync(customer);
    }

    public async Task<Customer?> UpdateCustomerAsync(int id, Customer customer)
    {
        return await _customerDBRepository.UpdateCustomerAsync(id, customer);
    }
    public async Task<Customer?> DeleteCustomerAsync(int id)
    {
        return await _customerDBRepository.DeleteCustomerAsync(id);
    }
    public async Task<bool> CustomerExistsAsync(int id)
    {
        return await _customerDBRepository.CustomerExistsAsync(id);
    }
}