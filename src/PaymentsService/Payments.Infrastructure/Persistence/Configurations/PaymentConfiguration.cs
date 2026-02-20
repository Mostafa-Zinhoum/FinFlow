using FinFlow.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Domain.Payments;


namespace FinFlow.Payments.Infrastructure.Persistence.Configurations;

internal sealed class PaymentConfiguration
    : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        // 🔥 Internal PK (Clustered)
        builder.Property<long>("InternalId")
            .UseIdentityColumn();

        builder.HasKey("InternalId");

        // 🔥 Business Id (GUID)
        builder.Property(t => t.Id)
            .IsRequired()
            .ValueGeneratedNever();

        builder.HasIndex(t => t.Id)
            .IsUnique();

        builder.Property(p => p.TransactionId)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.FailureReason)
            .HasMaxLength(500);

        builder.Property(p => p.CreatedOnUtc)
            .IsRequired();

        builder.Property(p => p.ProcessedOnUtc);
    }
}
