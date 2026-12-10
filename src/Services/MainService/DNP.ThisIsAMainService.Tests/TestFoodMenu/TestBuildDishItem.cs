using DNP.ThisIsAMainService.Domain.FoodMenu;

namespace DNP.ThisIsAMainService.Tests.TestFoodMenu;

public class TestBuildDishItem(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    private DishCategory Main { get; set; }
    private DishItem MainDishItem { get; set; }
    private DishCategory Beef { get; set; }
    private DishItem BeefSteak { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        this.Main = new DishCategory { Name = "Main" };
        this.Beef = new DishCategory { Name = "Beef" }.ChildOf(this.Main);

        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        dbContext.AddRange(this.Main, this.Beef);
        await dbContext.SaveChangesAsync(this.CancellationToken);

        var categories = await dbContext.Set<DishCategory>()
                    .Where(c => new List<Guid> { this.Main.Id, this.Beef.Id }.Contains(c.Id))
                    .ToListAsync(this.CancellationToken);

        var mainCategory = categories.First(c => c.Id == this.Main.Id);
        var beefCategory = categories.First(c => c.Id == this.Beef.Id);

        this.MainDishItem = new DishItem { Name = "Main Dish" }.OfCategory(mainCategory);
        this.BeefSteak = new DishItem { Name = "Beef Steak" }.OfCategory(beefCategory);

        dbContext.AddRange(this.MainDishItem, this.BeefSteak);
        await dbContext.SaveChangesAsync(this.CancellationToken);
    }

    public override async ValueTask DisposeAsync()
    {
        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        dbContext.RemoveRange(this.MainDishItem, this.BeefSteak);
        dbContext.RemoveRange(this.Beef, this.Main);
        await dbContext.SaveChangesAsync(this.CancellationToken);
        await base.DisposeAsync();
    }

    [Fact]
    public async Task BuildDishItem_ShouldSetCategoryCorrectly()
    {
        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        var categories = await dbContext.Set<DishCategory>()
                    .Include(c => c.DishItems)
                    .Where(c => new List<Guid> { this.Main.Id, this.Beef.Id }.Contains(c.Id))
                    .ToListAsync(this.CancellationToken);

        var mainCategory = categories.First(c => c.Id == this.Main.Id);
        mainCategory.ShouldSatisfyAllConditions(m =>
        {
            m.ShouldNotBeNull();
            m.DishItems.ShouldSatisfyAllConditions(di =>
            {
                di.ShouldHaveSingleItem();
                di.First().ShouldBe(this.MainDishItem);
            });
        });

        var beefCategory = categories.First(c => c.Id == this.Beef.Id);
        beefCategory.ShouldSatisfyAllConditions(b =>
        {
            b.ShouldNotBeNull();
            b.DishItems.ShouldSatisfyAllConditions(di =>
            {
                di.ShouldHaveSingleItem();
                di.First().ShouldBe(this.BeefSteak);
            });
        });
    }

    [Theory]
    [InlineData("Steak", true)]
    [InlineData("Beef", true)]
    [InlineData("Not on menu", false)]
    public async Task GetTree(string searchName, bool hasMatches)
    {
        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        var allCategories = dbContext.Set<DishCategory>().AsNoTracking();

        var matchingCategories = allCategories
            .Where(category => category.DishItems.Any(item => item.Name.Contains(searchName)));

        var categoryIds = matchingCategories.Select(category => category.Id);
        var ancestorIds = matchingCategories.SelectMany(category => category.ParentCategories);

        var categoriesQuery = allCategories
            .Where(category => categoryIds.Contains(category.Id) || ancestorIds.Contains(category.Id))
            .Include(category => category.DishItems.Where(item => item.Name.Contains(searchName)));

        this.TestOutputHelper.WriteLine(categoriesQuery.ToQueryString());

        var categories = await categoriesQuery.ToListAsync(this.CancellationToken);
        var nodes = categories.ToDictionary(category => category.Id, category => new DishCategoryNode(category));

        foreach (var node in nodes.Values)
        {
            foreach (var parentId in node.Category.ParentCategories.TakeLast(1))
            {
                nodes[parentId].Children.Add(node);
            }
        }

        var tree = nodes.Values
            .Where(node => !node.Category.ParentCategories.Any())
            .ToList();

        if (!hasMatches)
        {
            tree.ShouldBeEmpty();
            return;
        }

        var main = tree.ShouldHaveSingleItem();
        main.Category.Id.ShouldBe(this.Main.Id);
        main.Category.Name.ShouldBe("Main");
        main.Category.DishItems.ShouldBeEmpty();

        var beef = main.Children.ShouldHaveSingleItem();
        beef.Category.Id.ShouldBe(this.Beef.Id);
        beef.Category.Name.ShouldBe("Beef");
        beef.Children.ShouldBeEmpty();

        var steak = beef.Category.DishItems.ShouldHaveSingleItem();
        steak.Id.ShouldBe(this.BeefSteak.Id);
        steak.Name.ShouldBe("Beef Steak");

        this.TestOutputHelper.WriteLine("============ Dish category tree:");
        foreach (var root in tree)
        {
            this.WriteDishCategoryTree(root);
        }

    }

    private void WriteDishCategoryTree(DishCategoryNode node, string prefix = "", bool isLast = true, bool isRoot = true)
    {
        var branch = isRoot ? "" : prefix + (isLast ? "`-- " : "|-- ");
        this.TestOutputHelper.WriteLine($"{branch}{node.Category.Name}");

        var childPrefix = isRoot ? "" : prefix + (isLast ? "    " : "|   ");
        var leafCount = node.Children.Count + node.Category.DishItems.Count();
        var leafIndex = 0;

        foreach (var child in node.Children)
        {
            leafIndex++;
            this.WriteDishCategoryTree(child, childPrefix, leafIndex == leafCount, false);
        }

        foreach (var dishItem in node.Category.DishItems)
        {
            leafIndex++;
            var branchPrefix = childPrefix + (leafIndex == leafCount ? "`-- " : "|-- ");
            this.TestOutputHelper.WriteLine($"{branchPrefix}[{dishItem.Name}]");
        }
    }

    private sealed class DishCategoryNode(DishCategory category)
    {
        public DishCategory Category { get; } = category;
        public List<DishCategoryNode> Children { get; } = [];
    }
}