using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Common;

public sealed record Money
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(
        decimal amount,
        string currency = "IRR")
    {
        if (amount < 0)
        {
            throw new DomainException(
                "Money.NegativeAmount",
                "Money amount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException(
                "Money.InvalidCurrency",
                "Currency is required.");
        }

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);

        return new Money(
            Amount + other.Amount,
            Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);

        if (other.Amount > Amount)
        {
            throw new DomainException(
                "Money.InsufficientAmount",
                "Amount cannot become negative.");
        }

        return new Money(
            Amount - other.Amount,
            Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new DomainException(
                "Money.CurrencyMismatch",
                "Currencies must be the same.");
        }
    }
}