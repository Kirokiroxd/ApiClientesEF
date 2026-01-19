using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ApiClientesEF.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Esta ruta apunta al folder del proyecto (donde está el .csproj)
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "ApiClientesEF");

            // Si ya estás dentro del folder del proyecto, usa el actual
            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")))
                basePath = Directory.GetCurrentDirectory();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            var cs = configuration.GetConnectionString("MySqlConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseMySql(cs, ServerVersion.AutoDetect(cs));

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

