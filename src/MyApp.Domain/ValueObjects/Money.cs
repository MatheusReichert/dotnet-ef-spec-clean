using MyApp.Domain.Exceptions;

namespace MyApp.Domain.ValueObjects;

public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;

    // EF Core precisa instanciar Money via OwnsOne — ctor sem parâmetros necessário.
    // internal para não vazar fora do assembly de domínio.
    internal Money() { }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Of(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
            throw new DomainException("Price cannot be negative.");
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Currency is required.");

        return new Money(Math.Round(amount, 2), currency.ToUpperInvariant());
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        var result = Amount - other.Amount;
        if (result < 0)
            throw new DomainException("Result cannot be negative.");
        return new Money(result, Currency);
    }

    public Money ApplyDiscount(decimal percentual)
    {
        if (percentual is < 0 or > 100)
            throw new DomainException("Discount must be between 0 and 100.");
        return new Money(Math.Round(Amount * (1 - percentual / 100), 2), Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"Cannot operate on different currencies: {Currency} and {other.Currency}.");
    }

    public bool Equals(Money? other) =>
        other is not null && Amount == other.Amount && Currency == other.Currency;

    public override bool Equals(object? obj) => Equals(obj as Money);

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    public override string ToString() => $"{Currency} {Amount:F2}";
}
