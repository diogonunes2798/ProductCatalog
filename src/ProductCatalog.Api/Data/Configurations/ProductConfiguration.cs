using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Data.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.DisplayName).IsRequired().HasMaxLength(512);
        builder.Property(p => p.CodeName).IsRequired().HasMaxLength(512);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(2048);
        builder.Property(p => p.Tags).IsRequired();

        // Acelera o filtro por nome da listagem.
        builder.HasIndex(p => p.DisplayName);

        builder.HasOne(p => p.ProductType)
            .WithMany(pt => pt.Products)
            .HasForeignKey(p => p.ProductTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}