using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class CartConfiguration: IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");
            builder.HasKey(cart => cart.Id);

            builder.Property(cart => cart.UserId)
                    .IsRequired()
                    .HasMaxLength(450);
            builder.HasIndex(cart => cart.UserId)
                    .IsUnique();

            builder.Property(cart => cart.CreatedUtc)
                   .IsRequired();

            builder.Property(cart => cart.UpdatedUtc)
                   .IsRequired(false);

            builder.HasMany(cart => cart.Items)
                   .WithOne(item =>  item.Cart)
                   .HasForeignKey(item => item.CartId)
                   .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
