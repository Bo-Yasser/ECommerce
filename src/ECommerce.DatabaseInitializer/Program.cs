using ECommerce.Infrastructure.Extensions;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

using var host = builder.Build();

await using var scope = host.Services.CreateAsyncScope();

var identityDbContext = scope.ServiceProvider.GetRequiredService<IdentityStoreDbContext>();

var storeDbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

var databaseSeeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

await identityDbContext.Database.MigrateAsync();
await storeDbContext.Database.MigrateAsync();

await databaseSeeder.SeedAllAsync();