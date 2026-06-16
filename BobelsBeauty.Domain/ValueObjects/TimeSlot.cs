namespace BobelsBeauty.Domain.ValueObjects;

public record TimeSlot
{
    public TimeOnly StartTime { get; init; }
    public TimeOnly EndTime { get; init; }

    public TimeSlot(TimeOnly startTime, TimeOnly endTime)
    {
        if (endTime <= startTime)
            throw new ArgumentException("L'heure de fin doit être après l'heure de début.");
        StartTime = startTime;
        EndTime = endTime;
    }

    public bool OverlapsWith(TimeSlot other)
        => StartTime < other.EndTime && EndTime > other.StartTime;

    public int DurationMinutes => (int)(EndTime - StartTime).TotalMinutes;
}
