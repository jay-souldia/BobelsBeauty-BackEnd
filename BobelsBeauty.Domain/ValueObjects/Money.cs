namespace BobelsBeauty.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "EUR";

    public Money(decimal amount, string currency = "EUR")
    {
        if (amount < 0) throw new ArgumentException("Le montant ne peut pas être négatif.");
        Amount = amount;
        Currency = currency;
    }

    public static Money Zero => new(0);
    public static Money FromEuros(decimal amount) => new(amount);

    public Money Add(Money other) => new(Amount + other.Amount, Currency);
    public Money Multiply(int quantity) => new(Amount * quantity, Currency);
}
