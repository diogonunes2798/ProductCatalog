using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Data.Configurations;

public sealed class ProductTypeConfiguration : IEntityTypeConfiguration<ProductType>
{
    public void Configure(EntityTypeBuilder<ProductType> builder)
    {
        builder.ToTable("ProductTypes");
        builder.HasKey(pt => pt.Id);
        builder.Property(pt => pt.DisplayName).IsRequired().HasMaxLength(512);
        builder.Property(pt => pt.CodeName).IsRequired().HasMaxLength(512);
    }
}