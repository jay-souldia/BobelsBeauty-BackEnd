namespace BobelsBeauty.Domain.ValueObjects;

public record PhoneNumber
{
    public string Value { get; init; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le numéro de téléphone ne peut pas être vide.");
        Value = value.Trim();
    }

    public static implicit operator string(PhoneNumber phone) => phone.Value;
    public override string ToString() => Value;
}
