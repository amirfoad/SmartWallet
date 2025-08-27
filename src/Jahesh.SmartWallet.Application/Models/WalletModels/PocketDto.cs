using System.Text.Json.Serialization;

namespace Jahesh.SmartWallet.Application.Models;

public struct PocketDto
{
    public Guid Id { get; }

    [JsonIgnore]
    public string RuleName { get; }

    public string CurrencyCode { get; }
    public decimal Balance { get; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; }

    public PocketDto(Guid id, string name, string ruleName, string currencyCode, decimal balance, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        RuleName = ruleName;
        Name = name;
        CurrencyCode = currencyCode;
        Balance = balance;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static explicit operator PocketDto(Domain.WalletAggregateRoot.Pocket pocket)
    {
        return new PocketDto(pocket.Id, pocket.Name, string.Empty, pocket.Balance.CurrencyCode, pocket.Balance.Amount, pocket.CreatedAt, pocket.UpdatedAt);
    }
}