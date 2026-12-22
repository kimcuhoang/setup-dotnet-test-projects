using DNP.ThisIsAMainService.Features;
using DNP.ThisIsAMainService.Infrastructures;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Configure(builder.Configuration.GetSection("Kestrel"));
});

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.All;
});

builder.AddInfrastructure().AddFeatures();

builder.Services.AddGrpc();

var app = builder.Build();

app.UseHttpLogging();
app.UseInfrastructure();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
app.UseFeatures ();

await app.RunAsync();