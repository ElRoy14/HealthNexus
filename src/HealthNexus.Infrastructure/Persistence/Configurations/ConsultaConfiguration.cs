using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>Las relaciones con <see cref="Paciente"/> y <see cref="Medico"/> se configuran en sus clases.</summary>
public class ConsultaConfiguration : IEntityTypeConfiguration<Consulta>
{
    public void Configure(EntityTypeBuilder<Consulta> builder)
    {
        builder.ToTable("Consultas");

        builder.Property(c => c.Motivo).HasMaxLength(Longitudes.Motivo);
        builder.Property(c => c.Diagnostico).HasMaxLength(Longitudes.Diagnostico);
        builder.Property(c => c.Observaciones).HasMaxLength(Longitudes.Observaciones);

        // Un médico no puede tener dos consultas programadas a la misma hora. ConsultaService ya lo comprueba;
        // el índice lo garantiza también si dos personas agendan esa hora al mismo tiempo.
        // Las consultas canceladas no cuentan, para poder volver a ocupar la hora.
        builder.HasIndex(c => new { c.MedicoId, c.FechaHora }, "IX_Consultas_MedicoHoraProgramada")
            .IsUnique()
            .HasFilter($"[Estado] = {(int)EstadoConsulta.Programada}");
    }
}
