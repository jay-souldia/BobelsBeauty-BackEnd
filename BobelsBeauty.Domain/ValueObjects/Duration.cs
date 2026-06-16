namespace BobelsBeauty.Domain.ValueObjects;

public record Duration
{
    public int Minutes { get; init; }

    public Duration(int minutes)
    {
        if (minutes <= 0) throw new ArgumentException("La durée doit être positive.");
        Minutes = minutes;
    }

    public TimeSpan ToTimeSpan() => TimeSpan.FromMinutes(Minutes);
    public override string ToString() => Minutes >= 60
        ? $"{Minutes / 60}h{(Minutes % 60 > 0 ? $"{Minutes % 60:D2}" : "")}"
        : $"{Minutes} min";
}
