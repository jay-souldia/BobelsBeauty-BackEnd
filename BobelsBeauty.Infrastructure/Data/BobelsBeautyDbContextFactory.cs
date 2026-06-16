using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BobelsBeauty.Infrastructure.Data;

public class BobelsBeautyDbContextFactory : IDesignTimeDbContextFactory<BobelsBeautyDbContext>
{
    public BobelsBeautyDbContext CreateDbContext(string[] args)
    {
        // Configuration pour design-time (migrations).
        // Les secrets (chaîne de connexion) viennent des User Secrets / variables
        // d'environnement, jamais d'appsettings.json.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../BobelsBeauty.WebApi"))
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets("bobelsbeauty-webapi-secrets")
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<BobelsBeautyDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Utiliser une version fixe pour les migrations (MariaDB 11.0)
        var serverVersion = new MariaDbServerVersion(new Version(11, 0, 0));

        optionsBuilder.UseMySql(connectionString, serverVersion);

        return new BobelsBeautyDbContext(optionsBuilder.Options);
    }
}
