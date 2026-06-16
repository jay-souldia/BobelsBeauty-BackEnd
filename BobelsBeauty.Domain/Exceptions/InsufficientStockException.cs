namespace BobelsBeauty.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string productName, int requested, int available)
        : base($"Stock insuffisant pour '{productName}'. Demandé: {requested}, Disponible: {available}.") { }
}
