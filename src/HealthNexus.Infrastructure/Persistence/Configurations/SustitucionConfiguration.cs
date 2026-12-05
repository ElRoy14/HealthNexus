using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>Las dos relaciones con <see cref="Medico"/> se configuran en <see cref="MedicoConfiguration"/>.</summary>
public class SustitucionConfiguration : IEntityTypeConfiguration<Sustitucion>
{
    public void Configure(EntityTypeBuilder<Sustitucion> builder)
    {
        builder.ToTable("Sustituciones", tabla =>
        {
            tabla.HasCheckConstraint("CK_Sustituciones_Fechas", "[FechaBaja] IS NULL OR [FechaBaja] >= [FechaAlta]");
            tabla.HasCheckConstraint("CK_Sustituciones_MedicosDistintos", "[MedicoSustitutoId] <> [MedicoSustituidoId]");
        });

        // Respaldo en la base de datos de dos reglas del Dominio (Medico.IniciarSustitucion):
        // un sustituto hace una sola sustitución a la vez, y un médico tiene como máximo un sustituto a la vez.
        // Una sustitución está en curso mientras su FechaBaja es nula.
        builder.HasIndex(s => s.MedicoSustitutoId, "IX_Sustituciones_SustitutoEnCurso")
            .IsUnique()
            .HasFilter("[FechaBaja] IS NULL");

        builder.HasIndex(s => s.MedicoSustituidoId, "IX_Sustituciones_SustituidoEnCurso")
            .IsUnique()
            .HasFilter("[FechaBaja] IS NULL");
    }
}
