using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.ComplexProperty(p => p.Name, b =>
        {
            b.Property(n => n.Value)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(200);
        });

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.ComplexProperty(p => p.Price);

        builder.Property(p => p.Stock);
        builder.Property(p => p.IsActive);

        builder.Ignore(p => p.DomainEvents);
    }
}
