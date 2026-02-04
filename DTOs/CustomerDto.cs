namespace SampleApp.Api.DTOs;
public class CustomerDto
{
    public int Id {get; set;}

    public string Name {get; set; } = string.Empty;

    public string Email {get; set; } = string.Empty;

    public string? PhoneNumber {get; set; }

    public DateTime CreatedAt {get; set; }

}