using DNP.ThisIsAMainService.Domain.FoodMenu;

namespace DNP.ThisIsAMainService.Tests.TestFoodMenu;

public class TestBuildFoodMenu(TestCollectionFixture collectionFixture, ITestOutputHelper testOutputHelper) : TestClassBase(collectionFixture, testOutputHelper)
{
    [Fact]
    public async Task Execute()
    {
        // Arrange
        var main = new DishCategory { Name = "Main" };

        var beef = new DishCategory { Name = "Beef" }.ChildOf(main);
        var beefWithOnion = new DishCategory { Name = "Beef with Onion" }.ChildOf(beef);
        var beefSteak = new DishCategory { Name = "Beef Steak" }.ChildOf(beef);

        var pork = new DishCategory { Name = "Pork" }.ChildOf(main);
        var porkWithGarlic = new DishCategory { Name = "Pork with Garlic" }.ChildOf(pork);
        var porkGrill = new DishCategory { Name = "Pork Grill" }.ChildOf(pork);

        // Act
        var dbContext = this.ScopeServiceProvider.GetRequiredService<DbContext>();
        dbContext.Add(main);
        dbContext.AddRange(beef, beefWithOnion, beefSteak);
        dbContext.AddRange(pork, porkWithGarlic, porkGrill);
        await dbContext.SaveChangesAsync(this.CancellationToken);

        // Assert
        var allDishes = await dbContext.Set<DishCategory>().ToListAsync(this.CancellationToken);

        var savedMain = allDishes.SingleOrDefault(d => d.Id == main.Id);
        savedMain.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(main.Name);
            d.ParentCategories.ShouldBeEmpty();
            d.Children.ShouldBe([beef.Id, pork.Id]);
        });

        var savedBeef = allDishes.SingleOrDefault(d => d.Id == beef.Id);
        savedBeef.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(beef.Name);
            d.ParentCategories.ShouldBe(beef.ParentCategories);
            d.Children.ShouldBe([beefWithOnion.Id, beefSteak.Id]);
        });

        var savedBeefWithOnion = allDishes.SingleOrDefault(d => d.Id == beefWithOnion.Id);
        savedBeefWithOnion.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(beefWithOnion.Name);
            d.ParentCategories.ShouldBe(beefWithOnion.ParentCategories);
            d.Children.ShouldBeEmpty();
        });

        var savedBeefSteak = allDishes.SingleOrDefault(d => d.Id == beefSteak.Id);
        savedBeefSteak.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(beefSteak.Name);
            d.ParentCategories.ShouldBe(beefSteak.ParentCategories);
            d.Children.ShouldBeEmpty();
        });

        var savedPork = allDishes.SingleOrDefault(d => d.Id == pork.Id);
        savedPork.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(pork.Name);
            d.ParentCategories.ShouldBe(pork.ParentCategories);
            d.Children.ShouldBe([porkWithGarlic.Id, porkGrill.Id]);
        });

        var savedPorkWithGarlic = allDishes.SingleOrDefault(d => d.Id == porkWithGarlic.Id);
        savedPorkWithGarlic.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(porkWithGarlic.Name);
            d.ParentCategories.ShouldBe(porkWithGarlic.ParentCategories);
            d.Children.ShouldBeEmpty();
        });

        var savedPorkGrill = allDishes.SingleOrDefault(d => d.Id == porkGrill.Id);
        savedPorkGrill.ShouldSatisfyAllConditions(d =>
        {
            d.ShouldNotBeNull();
            d.Name.ShouldBe(porkGrill.Name);
            d.ParentCategories.ShouldBe(porkGrill.ParentCategories);
            d.Children.ShouldBeEmpty();
        });
    }
}