using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.Models.Configurations;

public class CategoryConfigurations : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(x => x.CategoryID);
        builder.Property(x => x.CategoryName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.JsonLD).HasMaxLength(4000);
        builder.Property(x => x.MetaKeyword).HasMaxLength(400);
        builder.Property(x => x.MetDescription).HasMaxLength(200);
        builder.Property(x => x.Slug).HasMaxLength(200);
        builder.HasMany(x => x.Children).WithOne(x => x.Parent)
        .HasForeignKey(x => x.ParentID);
    }
}