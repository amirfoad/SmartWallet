using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Persistence.EntityConfigurations;

public class PolicyEntityConfiguration : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.ToTable("Policies");

        builder.HasKey(t => t.Id);

        builder.Property(p => p.PolicyName)
            .HasMaxLength(500)
            .IsRequired();
        builder.Property(p => p.PolicyDescription)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();
        builder.Property(t => t.UpdatedAt)
            .IsRequired();

        builder.OwnsMany(p => p.PolicyItems, pi =>
        {
            pi.ToTable("PolicyItems");

            pi.Property(t => t.PolicyValueJson)
                .HasMaxLength(4000)
                .IsRequired();
            pi.Property(t => t.PolicyId)
                .IsRequired();
            pi.Property(t => t.PolicyType)
                .HasMaxLength(64)
                .IsRequired();
            pi.Property(t => t.Priority)
                .IsRequired();
        });
    }
}