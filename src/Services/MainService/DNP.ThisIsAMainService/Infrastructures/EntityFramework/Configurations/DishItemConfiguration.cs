using DNP.ThisIsAMainService.Domain.FoodMenu;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNP.ThisIsAMainService.Infrastructures.EntityFramework.Configurations;

public class DishItemConfiguration : IEntityTypeConfiguration<DishItem>
{
    public void Configure(EntityTypeBuilder<DishItem> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Name).IsRequired();
    }
}