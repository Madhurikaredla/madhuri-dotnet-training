using SampleApp.Api.Services;
using SampleApp.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SampleApp.Api.Models;
using SampleApp.Api.DTOs;

namespace SampleApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerWithDBController : ControllerBase
{
    private readonly ICustomerServiceDB _customerServiceDB;
    public CustomerWithDBController(ICustomerServiceDB customerServiceDB)
    {
        _customerServiceDB = customerServiceDB;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _customerServiceDB.GetAllCustomersAsync();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _customerServiceDB.GetCustomerByIdAsync(id);
        if (customer is null)
        {
            return NotFound();
        }
        return Ok(customer);    
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CreateCustomerDto createDto)
    {
        var customer = new Customer
        {
            Name = createDto.Name,
            Email = createDto.Email,
            Phone = createDto.PhoneNumber,
            CreatedAt = DateTime.UtcNow
        };
        
        var createdCustomer = await _customerServiceDB.CreateCustomerAsync(customer);
        return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id },
            createdCustomer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, UpdateCustomerDto updateDto)
    {
        var existingCustomer = await _customerServiceDB.GetCustomerByIdAsync(id);
        if (existingCustomer is null)
        {
            return NotFound();
        }

        // Update only the fields that are provided
        if (updateDto.Name != null)
            existingCustomer.Name = updateDto.Name;
        if (updateDto.Email != null)
            existingCustomer.Email = updateDto.Email;
        if (updateDto.PhoneNumber != null)
            existingCustomer.Phone = updateDto.PhoneNumber;

        var updatedCustomer = await _customerServiceDB.UpdateCustomerAsync(id, existingCustomer);
        return Ok(updatedCustomer);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var deletedCustomer = await _customerServiceDB.DeleteCustomerAsync(id);
        if (deletedCustomer is null)
        {
            return NotFound();
        }
        return Ok(deletedCustomer);
    } 
    
}


