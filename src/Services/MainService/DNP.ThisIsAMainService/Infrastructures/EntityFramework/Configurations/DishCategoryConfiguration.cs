using DNP.ThisIsAMainService.Domain.FoodMenu;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNP.ThisIsAMainService.Infrastructures.EntityFramework.Configurations;

public class DishCategoryConfiguration : IEntityTypeConfiguration<DishCategory>
{
    public void Configure(EntityTypeBuilder<DishCategory> builder)
    {
        builder.HasKey(dc => dc.Id);
        builder.Property(dc => dc.Id).ValueGeneratedNever();
        builder.Property(dc => dc.Name).IsRequired().HasMaxLength(100);

        builder
            .PrimitiveCollection(dc => dc.ParentCategories)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .PrimitiveCollection(dc => dc.Children)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .HasMany(dc => dc.DishItems)
            .WithOne(di => di.DishCategory)
            .HasForeignKey(di => di.DishCategoryId);
    }
}