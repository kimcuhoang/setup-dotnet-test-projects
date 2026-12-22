using DNP.ThisIsAMainService.Domain.FoodMenu;

namespace DNP.ThisIsAMainService.Tests.TestFoodMenu;

public class TestQueryFoodMenu(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    private DishCategory MainCourse { get; set; }
    private DishCategory Beef { get; set; }
    private DishCategory BeefWithOnion { get; set; }
    private DishCategory Pork { get; set; }
    private DishCategory PorkGrill { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        this.MainCourse = new DishCategory { Name = "Main" };

        this.Beef = new DishCategory { Name = "Beef" }.ChildOf(this.MainCourse);
        this.BeefWithOnion = new DishCategory { Name = "Beef with Onion" }.ChildOf(this.Beef);

        this.Pork = new DishCategory { Name = "Pork" }.ChildOf(this.MainCourse);
        this.PorkGrill = new DishCategory { Name = "Pork Grill" }.ChildOf(this.Pork);

        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        dbContext.Add(this.MainCourse);
        dbContext.AddRange(this.Beef, this.BeefWithOnion);
        dbContext.AddRange(this.Pork, this.PorkGrill);
        await dbContext.SaveChangesAsync(this.CancellationToken);
    }

    [Fact]
    public async Task Execute()
    {
        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        var allDishesQueryable = dbContext.Set<DishCategory>().AsNoTracking();

        var filteringIds = new List<Guid> { this.Beef.Id, this.BeefWithOnion.Id, this.PorkGrill.Id };

        var queryDishes = allDishesQueryable.Where(d => filteringIds.Contains(d.Id));
        var parentIds = queryDishes.SelectMany(d => d.ParentCategories);

        var allDishesQuery = allDishesQueryable
            .Where(d => filteringIds.Contains(d.Id) || parentIds.Contains(d.Id))
            .Select(d => new
            {
                Dish = d,
                IsMatch = filteringIds.Contains(d.Id)
            })
            .TagWith("Query Dishes and Ancestors");

        this.TestOutputHelper.WriteLine(allDishesQuery.ToQueryString());

        var allDishes = await allDishesQuery.ToListAsync(this.CancellationToken);

        allDishes.Select(d => d.Dish.Id).OrderBy(id => id)
            .ShouldBe(new List<Guid> { this.MainCourse.Id, this.Beef.Id, this.BeefWithOnion.Id, this.Pork.Id, this.PorkGrill.Id }.OrderBy(id => id));

        var dishesById = allDishes.ToDictionary(d => d.Dish.Id, d => d.Dish);

        var menuItems = allDishes
            .Where(d => d.IsMatch)
            .Select(d => new
            {
                Id = d.Dish.Id,
                Name = d.Dish.Name,
                ParentCategories = d.Dish.ParentCategories
                    .Select(parentId => dishesById[parentId].Name)
                    .ToList()
            })
            .ToList();

        menuItems.Count.ShouldBe(filteringIds.Count);

        var beef = menuItems.Single(d => d.Id == this.Beef.Id);
        beef.ParentCategories.ShouldBe([this.MainCourse.Name]);

        var beefWithOnion = menuItems.FirstOrDefault(d => d.Id == this.BeefWithOnion.Id);
        beefWithOnion.ShouldNotBeNull();
        beefWithOnion.Name.ShouldBe(this.BeefWithOnion.Name);
        beefWithOnion.ParentCategories.ShouldBe([this.MainCourse.Name, this.Beef.Name]);

        var porkGrill = menuItems.FirstOrDefault(d => d.Id == this.PorkGrill.Id);
        porkGrill.ShouldNotBeNull();
        porkGrill.Name.ShouldBe(this.PorkGrill.Name);
        porkGrill.ParentCategories.ShouldBe([this.MainCourse.Name, this.Pork.Name]);

        var dishNodes = allDishes
            .Select(d => d.Dish)
            .ToDictionary(d => d.Id, d => new DishTreeNode(d));

        foreach (var node in dishNodes.Values)
        {
            foreach (var parentId in node.Dish.ParentCategories.TakeLast(1))
            {
                if (dishNodes.TryGetValue(parentId, out var parent))
                {
                    parent.Children.Add(node);
                }
            }
        }

        var dishTree = dishNodes.Values
            .Where(node => !node.Dish.ParentCategories.Any(dishNodes.ContainsKey))
            .OrderBy(node => node.Dish.Id)
            .ToList();

        dishTree.Count.ShouldBe(1);
        var root = dishTree.Single();
        root.Dish.Name.ShouldBe(this.MainCourse.Name);
        root.Children.Select(node => node.Dish.Name).OrderBy(name => name)
            .ShouldBe(new[] { this.Beef.Name, this.Pork.Name }.OrderBy(name => name));
        root.Children.Single(node => node.Dish.Id == this.Beef.Id)
            .Children.Single().Dish.Name.ShouldBe(this.BeefWithOnion.Name);
        root.Children.Single(node => node.Dish.Id == this.Pork.Id)
            .Children.Single().Dish.Name.ShouldBe(this.PorkGrill.Name);
    }

    private sealed class DishTreeNode(DishCategory dish)
    {
        public DishCategory Dish { get; } = dish;
        public List<DishTreeNode> Children { get; } = [];
    }
}