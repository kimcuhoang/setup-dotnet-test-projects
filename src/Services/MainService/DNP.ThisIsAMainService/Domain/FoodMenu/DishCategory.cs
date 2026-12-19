namespace DNP.ThisIsAMainService.Domain.FoodMenu;

public class DishCategory
{
    public DishCategory() => this.Id = Guid.CreateVersion7();

    public Guid Id { get; }
    public string Name { get; set; }

    private readonly List<Guid> _children = [];
    public IEnumerable<Guid> Children => this._children.AsReadOnly();

    private readonly List<Guid> _parentCategories = [];
    public IEnumerable<Guid> ParentCategories => this._parentCategories.AsReadOnly();

    private readonly List<DishItem> _dishItems = [];
    public IEnumerable<DishItem> DishItems => this._dishItems.AsReadOnly();

    public DishCategory ChildOf(DishCategory parent)
    {
        this._parentCategories.AddRange([
            .. parent._parentCategories,
            parent.Id
        ]);

        parent.AddChild(this);

        return this;
    }

    private void AddChild(DishCategory child)
    {
        this._children.Add(child.Id);
    }

    public DishCategory AddDishItem(DishItem dishItem)
    {
        this._dishItems.Add(dishItem);
        return this;
    }
}