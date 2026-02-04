using Microsoft.AspNetCore.Mvc; // Required for ControllerBase and IActionResult
using SampleApp.Api.DTOs;
using SampleApp.Api.Services;

// IActionResult is an interface that defines a contract for the result of an action method in ASP.NET Core MVC.

namespace SampleApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
      private readonly ICustomerService _customerService;
      public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }   

        [HttpGet]
        public IActionResult GetAllCustomers()
        {
            var customers = _customerService.GetAllCustomers();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public IActionResult GetCustomerById(int id)
        {
            var customerByIdResp = _customerService.GetCustomerById(id);
            if (customerByIdResp is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(customerByIdResp);
            }
        }

        [HttpPost]
        public IActionResult CreateCustomer([FromBody] CreateCustomerDto createCustomerDto)
        {
            CustomerDto createdCustomer = _customerService.CreateCustomer(createCustomerDto);

            return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, [FromBody] UpdateCustomerDto updateCustomerDto)
        {
            var updatedCustomer = _customerService.UpdateCustomer(id, updateCustomerDto);
            if (updatedCustomer is null)
            {
                return NotFound();
            }
            return Ok(updatedCustomer);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {

            var deletedCustomer = _customerService.DeleteCustomer(id);
            if (deletedCustomer is null)
            {
                return NotFound();
            }
            
            return NoContent();
        }
    }
}