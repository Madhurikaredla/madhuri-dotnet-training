using System.ComponentModel.DataAnnotations;
namespace SampleApp.Api.DTOs;
public class UpdateCustomerDto
{
    // in update dto we can update name, email and phone number any of these fields all are optional
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? PhoneNumber { get; set; }
}   