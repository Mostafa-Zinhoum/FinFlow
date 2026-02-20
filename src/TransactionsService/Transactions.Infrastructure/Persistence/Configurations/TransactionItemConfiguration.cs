using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Transactions.Domain.Transactions;

internal sealed class TransactionItemConfiguration
    : IEntityTypeConfiguration<TransactionItem>
{
    public void Configure(EntityTypeBuilder<TransactionItem> builder)
    {
        builder.ToTable("TransactionItems");

        // 🔥 Internal PK
        builder.Property<long>("InternalId")
            .UseIdentityColumn();

        builder.HasKey("InternalId");

        // 🔥 FK to Transaction.InternalId
        builder.Property<long>("TransactionInternalId")
            .IsRequired();

        builder.HasIndex("TransactionInternalId");

        builder.HasOne<Transaction>()
            .WithMany(t => t.Items)
            .HasForeignKey("TransactionInternalId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(i => i.Id)
            .IsRequired()
            .ValueGeneratedNever();

        builder.HasIndex(i => i.Id)
            .IsUnique();

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(i => i.UnitPrice)
            .HasPrecision(18, 2);

        builder.Property(i => i.Quantity)
            .IsRequired();
    }
}
