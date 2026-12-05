using HealthNexus.Application.Consultas;
using HealthNexus.Application.Medicos;
using HealthNexus.Application.Pacientes;
using HealthNexus.Application.PersonalDeApoyo;
using HealthNexus.Application.Sustituciones;
using HealthNexus.Application.Vacaciones;
using Microsoft.Extensions.DependencyInjection;

namespace HealthNexus.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registra los servicios de la capa de Aplicación. Las interfaces (repositorios y unidad de trabajo)
    /// las registrará la capa de Infraestructura.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<MedicoService>();
        services.AddScoped<PersonalApoyoService>();
        services.AddScoped<PacienteService>();
        services.AddScoped<SustitucionService>();
        services.AddScoped<VacacionesService>();
        services.AddScoped<ConsultaService>();

        return services;
    }
}
