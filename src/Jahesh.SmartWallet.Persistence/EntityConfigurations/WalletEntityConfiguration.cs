using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Persistence.EntityConfigurations;

public class WalletEntityConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");

        builder.Property(w => w.CurrencyCode)
        .HasMaxLength(10)
        .IsRequired();
        builder.Property(w => w.UserUniqueId)
        .HasMaxLength(64)
        .IsRequired();
        builder.Property(w => w.OwnerId)
        .HasMaxLength(64)
        .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();
        builder.Property(t => t.UpdatedAt)
            .IsRequired();

        // پیکربندی Pocket ها
        builder.OwnsMany(w => w.Pockets, p =>
        {
            p.ToTable("Pockets");

            p.Property(t => t.CreatedAt)
                .IsRequired();
            p.Property(t => t.UpdatedAt)
                .IsRequired();
            p.Property(t => t.Name)
                .HasMaxLength(64)
                .IsRequired();
            p.Property(t => t.PolicyId)
                .IsRequired();
            p.Property(t => t.IsDefault)
                .IsRequired();

            // پیکربندی Money به عنوان یک Owned Entity
            p.OwnsOne(pc => pc.Balance, balance =>
            {
                balance.Property(b => b.Amount)
                .IsConcurrencyToken()
                .IsRequired();
                balance.Property(b => b.CurrencyCode).IsRequired();
            });
        });
    }
}