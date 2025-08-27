using PersianDate.Standard;

namespace Jahesh.SmartWallet.Application.Models;

/// <summary>
/// Represents a transaction within a wallet.
/// </summary>
public readonly struct TransactionDto
{
    /// <summary>
    /// Gets the unique identifier of the transaction.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the type of the transaction (e.g., deposit, withdrawal).
    /// </summary>
    public string Type { get; }

    /// <summary>
    /// Gets the status of the transaction (e.g., completed, pending).
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Gets the amount involved in the transaction.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency code of the transaction.
    /// </summary>
    public string CurrencyCode { get; }

    /// <summary>
    /// Gets the creation date of the transaction.
    /// </summary>
    public DateTime CreatedAtLocal { get; }

    /// <summary>
    /// Gets the last updated date of the transaction.
    /// </summary>
    public DateTime UpdatedAtLocal { get; }

    /// <summary>
    /// Gets the creation date of the transaction.
    /// </summary>
    public DateTime CreatedAtUtc { get; }

    /// <summary>
    /// Gets the last updated date of the transaction.
    /// </summary>
    public DateTime UpdatedAtUtc { get; }

    /// <summary>
    /// Gets the creation date of the transaction.
    /// </summary>
    public string CreatedAtString { get; }

    /// <summary>
    /// Gets the last updated date of the transaction.
    /// </summary>
    public string UpdatedAtString { get; }

    /// <summary>
    /// Gets the tracking ID of the transaction.
    /// </summary>
    public string TrackingId { get; }

    /// <summary>
    /// Gets the reference ID of the transaction.
    /// </summary>
    public string ReferenceId { get; }

    /// <summary>
    /// Gets the description of the transaction.
    /// </summary>
    public string Description { get; }

    public TransactionDto(Guid id, string type, decimal amount, string currencyCode, DateTime createdAt, DateTime updatedAt, string status, string trackingId, string referenceId, string description)
    {
        Id = id;
        Type = type;
        Amount = amount;
        CurrencyCode = currencyCode;
        CreatedAtString = createdAt.ToLocalTime().ToFa("yyyy/MM/dd hh:mm:ss");
        UpdatedAtString = updatedAt.ToLocalTime().ToFa("yyyy/MM/dd hh:mm:ss");
        CreatedAtUtc = createdAt;
        UpdatedAtUtc = updatedAt;
        CreatedAtLocal = createdAt.ToLocalTime();
        UpdatedAtLocal = updatedAt.ToLocalTime();
        Status = status;
        TrackingId = trackingId;
        ReferenceId = referenceId;
        Description = description;
    }

    /// <summary>
    /// Converts a domain transaction entity to a <see cref="TransactionDto"/>.
    /// </summary>
    /// <param name="transaction">The domain transaction entity.</param>
    /// <returns>A <see cref="TransactionDto"/>.</returns>
    public static explicit operator TransactionDto(Domain.Transaction.Transaction transaction)
    {
        return new TransactionDto(
            transaction.Id,
            transaction.Type.ToString(),
            transaction.Money.Amount,
            transaction.Money.CurrencyCode,
            transaction.CreatedAt,
            transaction.UpdatedAt,
            transaction.Status.ToString(),
            transaction.TrackingId ?? String.Empty,
            transaction.ReferenceId ?? String.Empty,
            transaction.Description ?? String.Empty
        );
    }
}