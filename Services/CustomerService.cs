using SampleApp.Api.DTOs;
using SampleApp.Api.Services;

namespace SampleApp.Api.Services
{
    public class CustomerService : ICustomerService
    {
        public static List<CustomerDto> _customers = new()
        {
            new CustomerDto
            {
                Id = 1,
                Name = "Madhuri",
                Email = "madhuri@example.com",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow
            },
            new CustomerDto
            {
                Id = 2,
                Name = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "0987654321",
                CreatedAt = DateTime.UtcNow
            }
        };

        public IEnumerable<CustomerDto> GetAllCustomers()
        {
            return _customers;
        }

        public CustomerDto? GetCustomerById(int id)
        {
             CustomerDto? customerFound = _customers.FirstOrDefault( customer => customer.Id == id);
             return customerFound;
        }

        public CustomerDto CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            var newCustomer = new CustomerDto
            {
                Id = _customers.Max(c => c.Id) + 1,
                Name = createCustomerDto.Name,
                Email = createCustomerDto.Email,
                PhoneNumber = createCustomerDto.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            _customers.Add(newCustomer);
            return newCustomer;
        }

        public CustomerDto? UpdateCustomer(int id, UpdateCustomerDto updateCustomerDto)
        {
            var customer = _customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return null;
            }

            // Update only the fields that are provided in the DTO
            if (!string.IsNullOrEmpty(updateCustomerDto.Name))
            {
                customer.Name = updateCustomerDto.Name;
            }

            if (!string.IsNullOrEmpty(updateCustomerDto.Email))
            {
                customer.Email = updateCustomerDto.Email;
            }

            if (!string.IsNullOrEmpty(updateCustomerDto.PhoneNumber))
            {
                customer.PhoneNumber = updateCustomerDto.PhoneNumber;
            }

            return customer;
        }

        public CustomerDto? DeleteCustomer(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return null;
            }
            _customers.Remove(customer);
            return customer;
        }
    }
}