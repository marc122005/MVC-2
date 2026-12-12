using GymMangement.Contexts;
using GymMangement.DataSeeding;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymMangement
{
    public static class ProgramEx
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<Contexts.GymDBContext>();

            if (dbContext.Database.GetPendingMigrations().Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, seedPath, CancellationToken.None);
            return app;
        }
    }
}
