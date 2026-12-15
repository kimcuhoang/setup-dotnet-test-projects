using DNP.ThisIsAMainService.Domain.People;
using DNP.ThisIsAMainService.Infrastructures.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DNP.ThisIsAMainService.Infrastructures.EntityFramework;

internal static class EntityFrameworkSetup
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

            builder.Services
                .AddHealthChecks()
                .AddCheck<ManualDbContextHealthCheck>("Manual HealthCheck", failureStatus: HealthStatus.Unhealthy)
                .AddDbContextCheck<DbContext>("Via  Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore", failureStatus: HealthStatus.Unhealthy);;

            return builder;
        }
    }

}