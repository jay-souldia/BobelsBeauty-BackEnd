using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class Service : BaseEntity
{
    public Guid ServiceCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ServiceCategory ServiceCategory { get; set; } = null!;
    public ICollection<ServiceImage> Images { get; set; } = new List<ServiceImage>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
