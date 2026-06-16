using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.Review;

public class ReviewDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public ReviewEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public Guid? AppointmentId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public ReviewStatus Status { get; set; }
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDto
{
    public Guid CustomerId { get; set; }
    public ReviewEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public Guid? AppointmentId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
