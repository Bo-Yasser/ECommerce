using ECommerce.API.Extensions;
using ECommerce.Infrastructure.Extensions;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding;
using ECommerce.UseCases.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

var enableSwagger =
    app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:EnableInProduction");

if (enableSwagger)
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        var descriptions = app.DescribeApiVersions();

        foreach (var description in descriptions)
        {
            var url = $"/swagger/{description.GroupName}/swagger.json";
            var name = description.GroupName.ToUpperInvariant();
            options.SwaggerEndpoint(url, name);
        }
    });
}


if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();

    var identityDbContext = scope.ServiceProvider.GetRequiredService<IdentityStoreDbContext>();
    var storeDbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

    var databaseSeeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

    await identityDbContext.Database.MigrateAsync();
    await storeDbContext.Database.MigrateAsync();

    await databaseSeeder.SeedAllAsync();
}

app.MapControllers();

app.Run();

