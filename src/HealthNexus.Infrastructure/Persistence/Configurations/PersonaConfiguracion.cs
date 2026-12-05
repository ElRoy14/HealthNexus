using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>
/// <see cref="Persona"/> no tiene tabla propia: sus columnas se repiten en <c>Empleados</c> y en <c>Pacientes</c>.
/// Este método las configura igual en las dos tablas.
/// </summary>
internal static class PersonaConfiguracion
{
    public static void ConfigurarDatosPersonales<T>(this EntityTypeBuilder<T> builder) where T : Persona
    {
        builder.Property(p => p.Nombre).HasMaxLength(Longitudes.Nombre);
        builder.Property(p => p.Direccion).HasMaxLength(Longitudes.Direccion);
        builder.Property(p => p.Telefono).HasMaxLength(Longitudes.Telefono);
        builder.Property(p => p.CodigoPostal).HasMaxLength(Longitudes.CodigoPostal);
        builder.Property(p => p.Nif).HasMaxLength(Longitudes.Nif);
        builder.Property(p => p.NumeroSeguridadSocial).HasMaxLength(Longitudes.NumeroSeguridadSocial);
    }
}
