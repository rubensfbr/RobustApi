using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RobustApi.Infrastructure.Data;

namespace RobustApi.Infrastructure.Migrations
{
    public class MigrateDatabase
    {
        public static void Migrate(IServiceProvider serviceProvider)
        {
            var services = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope().ServiceProvider;
            EnsureDatabaseCreated(services);
            MigrateDatabases(services);

        }

        public static void EnsureDatabaseCreated(IServiceProvider services)
        {
            using var db = services.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }

        private static void MigrateDatabases(IServiceProvider serviceProvider)  // IServiceProvider conecta com a injeção de dependencia
        {
            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            runner.ListMigrations();

            runner.MigrateUp();
        }
    }

}
