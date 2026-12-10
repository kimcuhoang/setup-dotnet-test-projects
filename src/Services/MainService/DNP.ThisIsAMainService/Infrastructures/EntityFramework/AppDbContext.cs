using System.Reflection;

using DNP.ThisIsAMainService.Domain.People;

using Microsoft.EntityFrameworkCore;

namespace DNP.ThisIsAMainService.Infrastructures.EntityFramework;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Person> People => Set<Person>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public void SeedingData()
    {
        if (!People.Any(p => p.Id == Person.Default.Id))
        {
            People.Add(Person.Default);
            SaveChanges();
        }
    }
}