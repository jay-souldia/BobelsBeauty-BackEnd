using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.TrainingRequest;

public class TrainingRequestDto
{
    public Guid Id { get; set; }
    public Guid TrainingId { get; set; }
    public string TrainingName { get; set; } = string.Empty;
    public Guid? TrainingDateId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Message { get; set; }
    public TrainingRequestStatus Status { get; set; }
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTrainingRequestDto
{
    public Guid TrainingId { get; set; }
    public Guid? TrainingDateId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Message { get; set; }
}

public class UpdateTrainingRequestStatusDto
{
    public TrainingRequestStatus Status { get; set; }
    public string? AdminResponse { get; set; }
}
