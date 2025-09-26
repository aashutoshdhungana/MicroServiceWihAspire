using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace ReceivingService.Api.Infrastructure.Data
{
    public static class DbConfiguringExtentions
    {
        public static async Task ConfigureDatabase(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ReceivingDbContext>();
                if (await CanConnect(dbContext))
                {
                    await EnsureDatabaseAsync(dbContext);
                    await RunMigrationAsync(dbContext);
                }
            }
            catch (Exception)
            {
                //log TODO
            }
        }
        private static async Task<bool> CanConnect(ReceivingDbContext dbContext)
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
        private static async Task EnsureDatabaseAsync(ReceivingDbContext dbContext)
        {
            var dbCreator = dbContext.GetService<IRelationalDatabaseCreator>();
            var strategy = dbContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                if (!await dbCreator.ExistsAsync())
                    await dbCreator.CreateAsync();
            });
        }

        private static async Task RunMigrationAsync(ReceivingDbContext dbContext)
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
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                }

            });
        }
    }
}
