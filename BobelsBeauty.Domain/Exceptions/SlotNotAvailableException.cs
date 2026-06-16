namespace BobelsBeauty.Domain.Exceptions;

public class SlotNotAvailableException : DomainException
{
    public SlotNotAvailableException()
        : base("Le créneau sélectionné n'est plus disponible.") { }

    public SlotNotAvailableException(string message) : base(message) { }
}
