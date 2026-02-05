using Microsoft.EntityFrameworkCore;
using SampleApp.Api.Data;
using SampleApp.Api.Models;

namespace SampleApp.Api.Repositories;

public class CustomerDBRepository : ICustomerDBRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerDBRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _context.Customers.OrderBy(c => c.Id).ToListAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return null;
        }
        return customer;
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> UpdateCustomerAsync(int id , Customer customer)
    {
        var existingCustomer = await _context.Customers.FindAsync(id);
        if (existingCustomer is null)
        {
            return null;
        }
        existingCustomer.Name = customer.Name;
        existingCustomer.Email = customer.Email;
        existingCustomer.Phone = customer.Phone;

        await _context.SaveChangesAsync();
        return existingCustomer;
    }

    public async Task<Customer?> DeleteCustomerAsync(int id)
    {
        var existingCustomer = await _context.Customers.FindAsync(id);
        if (existingCustomer is null)
        {
            return null;
        }
        _context.Customers.Remove(existingCustomer);
        await _context.SaveChangesAsync();
        return existingCustomer;
    }

    public async Task<bool> CustomerExistsAsync(int id)
    {
        return await _context.Customers.AnyAsync(c => c.Id == id);
    }

}