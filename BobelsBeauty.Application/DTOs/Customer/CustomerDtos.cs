namespace BobelsBeauty.Application.DTOs.Customer;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public int AppointmentCount { get; set; }
    public int OrderCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
