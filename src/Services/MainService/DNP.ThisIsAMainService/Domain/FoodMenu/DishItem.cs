namespace DNP.ThisIsAMainService.Domain.FoodMenu;

public class DishItem
{
    public DishItem() => this.Id = Guid.CreateVersion7();

    public Guid Id { get; }
    public string Name { get; set; } = default!;
    public string? ImageUrl { get; set; }

    public Guid DishCategoryId { get; private set; }
    public DishCategory DishCategory { get; private set; } = default!;

    public DishItem OfCategory(DishCategory dishCategory)
    {
        this.DishCategory = dishCategory;
        this.DishCategoryId = dishCategory.Id;
        this.DishCategory.AddDishItem(this);
        return this;
    }
}