using ECommerce.Infrastructure.Persistence.DbContexts;

namespace ECommerce.Infrastructure.Persistence.Seeding;

public class DatabaseSeeder(
    IdentitySeeder identitySeeder,
    StoreDbContext dbContext,
    IEnumerable<IDataSeeder> seeders)
{
    public async Task SeedAllAsync(CancellationToken ct = default)
    {
        await identitySeeder.SeedAsync(ct);

        foreach (var seeder in seeders.OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(ct);
            await dbContext.SaveChangesAsync(ct);
        }

    }
}
