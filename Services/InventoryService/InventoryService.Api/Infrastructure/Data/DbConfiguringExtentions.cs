using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace InventoryService.Api.Infrastructure.Data
{
    public static class DbConfiguringExtentions
    {
        public static async Task ConfigureDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
            if (await CanConnect(dbContext))
            {
                await EnsureDatabaseAsync(dbContext);
                await RunMigrationAsync(dbContext);
            }
        }
        private static async Task<bool> CanConnect(InventoryDbContext dbContext)
        {
            try
            {
                return await dbContext.Database.CanConnectAsync();
            }
            catch (Exception)
            {
                return false;
            }
        }
        private static async Task EnsureDatabaseAsync(InventoryDbContext dbContext)
        {
            var dbCreator = dbContext.GetService<IRelationalDatabaseCreator>();
            var strategy = dbContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                if (!await dbCreator.ExistsAsync())
                    await dbCreator.CreateAsync();
            });
        }

        private static async Task RunMigrationAsync(InventoryDbContext dbContext)
        {
            var strategy = dbContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await dbContext.Database.BeginTransactionAsync();
                try
                {
                    await dbContext.Database.MigrateAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                }

            });
        }
    }
}
