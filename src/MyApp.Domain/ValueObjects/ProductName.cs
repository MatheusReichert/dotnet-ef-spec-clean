using MyApp.Domain.Exceptions;

namespace MyApp.Domain.ValueObjects;

public record ProductName
{
    public string Value { get; }

    private ProductName(string value) => Value = value;

    public static ProductName Of(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Product name cannot be empty.");
        if (value.Length > 200)
            throw new DomainException("Product name cannot exceed 200 characters.");

        return new ProductName(value.Trim());
    }

    public override string ToString() => Value;
}
