using HealthNexus.Application.Interfaces;
using HealthNexus.Infrastructure.Persistence;
using HealthNexus.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthNexus.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nombre de la cadena de conexión en appsettings.json (sección ConnectionStrings).</summary>
    public const string NombreCadenaConexion = "HealthNexus";

    /// <summary>
    /// Registra el DbContext (SQL Server), la unidad de trabajo y los repositorios que implementan
    /// las interfaces de la capa de Aplicación.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString(NombreCadenaConexion)
            ?? throw new InvalidOperationException(
                $"Falta la cadena de conexión '{NombreCadenaConexion}' en la sección ConnectionStrings.");

        services.AddDbContext<HealthNexusDbContext>(opciones => opciones.UseSqlServer(cadena));

        // El mismo DbContext de la petición hace de unidad de trabajo para todos los repositorios.
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<HealthNexusDbContext>());

        services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
        services.AddScoped<IMedicoRepository, MedicoRepository>();
        services.AddScoped<IPersonalApoyoRepository, PersonalApoyoRepository>();
        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<ISustitucionRepository, SustitucionRepository>();
        services.AddScoped<IConsultaRepository, ConsultaRepository>();

        return services;
    }
}
