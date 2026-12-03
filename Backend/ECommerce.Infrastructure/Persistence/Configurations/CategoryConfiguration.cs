
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            //Define the table Name
            builder.ToTable("Categories");

            //Define Primary Key
            builder.HasKey(category => category.Id);

            

            builder.Property(category => category.Name).IsRequired().HasMaxLength(100);

            builder.Property(category => category.Description).HasMaxLength(500).IsRequired(false);
            
            builder.Property(c => c.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            
            builder.Property(c => c.CreatedAtUtc)
                   .IsRequired();

           
            builder.Property(c => c.UpdatedAtUtc)
                   .IsRequired(false);

            // Configure relationship with Product
            builder.HasMany(category=> category.Products)
                   .WithOne(product => product.Category)
                   .HasForeignKey(product=>product.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Create Index on Name
            builder.HasIndex(c => c.Name);

        }
    }
}
