using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Ambev.DeveloperEvaluation.ORM
{
    public class DefaultContextFactory : IDesignTimeDbContextFactory<DefaultContext>
    {
        public DefaultContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile(Path.Combine(basePath, "..", "Ambev.DeveloperEvaluation.WebApi", "appsettings.Development.json"), optional: true)
                .AddJsonFile(Path.Combine(basePath, "..", "Ambev.DeveloperEvaluation.WebApi", "appsettings.json"), optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("DefaultConnection")
                     ?? "Host=localhost;Port=5432;Database=developer_evaluation;Username=developer;Password=ev@luAt10n";

            var options = new DbContextOptionsBuilder<DefaultContext>()
                .UseNpgsql(cs, b => b.MigrationsAssembly("Ambev.DeveloperEvaluation.ORM")) 
                .Options;

            return new DefaultContext(options);
        }
    }
}
