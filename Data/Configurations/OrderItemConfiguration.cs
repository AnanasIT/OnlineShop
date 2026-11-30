using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Models;

namespace OnlineShop.Configuration;


public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(i => i.Id);


        builder.Property(i => i.Quantity)
            .IsRequired();


        builder.Property(i => i.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);


        builder.Property(i => i.CreatedAt)
            .IsRequired();


        builder.HasIndex(i => i.OrderId);
        builder.HasIndex(i => i.ProductId);


        builder.HasOne(i => i.Order)
            .WithMany(i => i.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(i => i.Product)
            .WithMany(i => i.OrderItems)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}