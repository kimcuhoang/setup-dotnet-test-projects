using DNP.ThisIsAMainService.Domain.People;
using DNP.ThisIsAMainService.Infrastructures.EntityFramework.Repositories;

using Microsoft.EntityFrameworkCore;

namespace DNP.ThisIsAMainService.Infrastructures.EntityFramework;

internal static class EntityFrameworkRegistration
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddPersistence(string nameOfConnectionString = "Default")
        {
            var connectionString = builder.Configuration.GetConnectionString(nameOfConnectionString);

            builder.Services.AddDbContextPool<DbContext, AppDbContext>(db =>
            {
                db.UseSqlServer(connectionString, options =>
                {
                    options.EnableRetryOnFailure();
                    options.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name);
                });

                db.UseSeeding((dbContext, _) =>
                {
                    var peopleDbContext = (AppDbContext)dbContext;
                    peopleDbContext.SeedingData();
                });

                db.UseAsyncSeeding(async (dbContext, _, cancellationToken) =>
                {
                    await Task.Yield();
                    var peopleDbContext = (AppDbContext)dbContext;
                    peopleDbContext.SeedingData();
                });
            });

            builder.Services.AddScoped<IPersonRepository, PersonRepository>();

            return builder;
        }
    }

}