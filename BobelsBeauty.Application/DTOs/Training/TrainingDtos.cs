using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.Training;

public class TrainingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Programme { get; set; }
    public TrainingType Type { get; set; }
    public int? DurationHours { get; set; }
    public decimal? Price { get; set; }
    public string? Prerequisites { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public List<TrainingDateDto> TrainingDates { get; set; } = new();
}

public class TrainingDateDto
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AvailableSpots { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTrainingDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Programme { get; set; }
    public TrainingType Type { get; set; }
    public int? DurationHours { get; set; }
    public decimal? Price { get; set; }
    public string? Prerequisites { get; set; }
    public string? ImageUrl { get; set; }
}

public class UpdateTrainingDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Programme { get; set; }
    public TrainingType Type { get; set; }
    public int? DurationHours { get; set; }
    public decimal? Price { get; set; }
    public string? Prerequisites { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
}
