using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Transactions.Domain.Transactions;

internal sealed class TransactionConfiguration
    : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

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

        builder.Property(t => t.Status)
            .IsRequired();

        builder.Property(t => t.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(t => t.CreatedOnUtc)
            .IsRequired();

        builder.Property(t => t.SubmittedOnUtc);

        builder.Property(t => t.CompletedOnUtc);
    }
}
