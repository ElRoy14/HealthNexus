using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HealthNexus.Infrastructure.Persistence;

/// <summary>
/// Solo la usan las herramientas <c>dotnet ef</c> (crear migraciones, generar el script SQL o aplicarlas).
/// La aplicación crea el contexto con <see cref="DependencyInjection.AddInfrastructure"/>.
/// </summary>
/// <remarks>
/// Para trabajar contra otro servidor, definir la variable de entorno <c>HEALTHNEXUS_CONNECTION</c>
/// con la cadena de conexión antes de ejecutar <c>dotnet ef</c>.
/// </remarks>
public class HealthNexusDbContextFactory : IDesignTimeDbContextFactory<HealthNexusDbContext>
{
    private const string CadenaPorDefecto =
        @"Server=(localdb)\MSSQLLocalDB;Database=HealthNexus;Trusted_Connection=True;TrustServerCertificate=True";

    public HealthNexusDbContext CreateDbContext(string[] args)
    {
        var cadena = Environment.GetEnvironmentVariable("HEALTHNEXUS_CONNECTION") ?? CadenaPorDefecto;
        var opciones = new DbContextOptionsBuilder<HealthNexusDbContext>().UseSqlServer(cadena).Options;
        return new HealthNexusDbContext(opciones);
    }
}
