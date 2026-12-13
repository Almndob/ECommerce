using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class CartItemConfiguration: IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");
            builder.HasKey(cartItem => cartItem.Id);
            builder.Property(item => item.Quantity)
                   .IsRequired();

            builder.HasIndex(item => new
            {
                item.CartId,

                item.ProductId,
            }).IsUnique();

            builder.HasOne(item => item.Cart)
                   .WithMany( cart => cart.Items)
                   .HasForeignKey(item => item.CartId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(item => item.Product)
                   .WithMany()
                   .HasForeignKey(item => item.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
