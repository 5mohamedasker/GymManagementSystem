using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Data.DataSeeding;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GymManagementSystemDbContext>();
            
            if((await context.Database.GetPendingMigrationsAsync()).Any())
            {
                await context.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "Data", "DataSeeding", "JsonFiles");
            await GymManagementSystemDataSeeding.SeedAsync(context, folderPath);
        
            return app;
        }
    }
}
