using SampleApp.Api.DTOs;
using System.Collections.Generic;

namespace SampleApp.Api.Services
{
    public interface ICustomerService
    {
        IEnumerable<CustomerDto> GetAllCustomers();

        CustomerDto? GetCustomerById(int id);

        CustomerDto CreateCustomer(CreateCustomerDto createCustomerDto);

        CustomerDto? UpdateCustomer(int id, UpdateCustomerDto updateCustomerDto);

        CustomerDto? DeleteCustomer(int id);
    }
}