using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Persistence.EntityConfigurations;

public class TransactionEntityConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.Property(t => t.WalletId)
            .IsRequired();

        builder.Property(t => t.PocketId)
            .IsRequired();

        builder.Property(t => t.ReferenceId)
            .HasMaxLength(100);

        builder.Property(t => t.TrackingId)
            .HasMaxLength(100);
        builder.Property(t => t.Description)
            .HasMaxLength(4000);

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
           .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();
        builder.Property(t => t.UpdatedAt)
            .IsRequired();

        builder.OwnsOne(t => t.Money, money =>
        {
            money.Property(m => m.Amount).IsRequired();
            money.Property(m => m.CurrencyCode).IsRequired();
        });
        builder.OwnsOne(t => t.Balance, money =>
        {
            money.Property(m => m.Amount).IsRequired();
            money.Property(m => m.CurrencyCode).IsRequired();
        });
    }
}