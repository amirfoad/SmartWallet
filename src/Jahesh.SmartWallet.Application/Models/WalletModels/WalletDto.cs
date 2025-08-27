namespace Jahesh.SmartWallet.Application.Models;

/// <summary>
/// Represents a wallet with its details and associated pockets.
/// </summary>
public struct WalletDto
{
    /// <summary>
    /// Gets the unique identifier of the wallet.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the creation date of the wallet.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Gets the last updated date of the wallet.
    /// </summary>
    public DateTime UpdatedAt { get; }

    /// <summary>
    /// Gets the currency code of the wallet.
    /// </summary>
    public string CurrencyCode { get; }

    /// <summary>
    /// Gets the list of pockets associated with the wallet.
    /// </summary>
    public List<PocketDto> Pockets { get; }

    public string UserUniqueId { get; }

    public WalletDto(Guid id, DateTime createdAt, DateTime updatedAt, List<PocketDto> pockets, string currencyCode, string userUniqueId)
    {
        Id = id;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Pockets = pockets;
        CurrencyCode = currencyCode;
        UserUniqueId = userUniqueId;
    }

    /// <summary>
    /// Converts a domain wallet entity to a <see cref="WalletDto"/>.
    /// </summary>
    /// <param name="wallet">The domain wallet entity.</param>
    /// <returns>A <see cref="WalletDto"/>.</returns>
    public static explicit operator WalletDto(Domain.WalletAggregateRoot.Wallet wallet)
    {
        return new WalletDto(wallet.Id, wallet.CreatedAt, wallet.UpdatedAt, wallet.GetPockets().Select(p => (PocketDto)p).ToList(), wallet.CurrencyCode, wallet.UserUniqueId);
    }
}