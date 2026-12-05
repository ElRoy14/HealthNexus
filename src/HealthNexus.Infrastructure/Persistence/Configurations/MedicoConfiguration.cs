using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

public class MedicoConfiguration : IEntityTypeConfiguration<Medico>
{
    public void Configure(EntityTypeBuilder<Medico> builder)
    {
        builder.ToTable("Medicos");

        builder.Property(m => m.NumeroColegiado).HasMaxLength(Longitudes.NumeroColegiado);
        builder.HasIndex(m => m.NumeroColegiado).IsUnique();

        // Cascade: Medico.DefinirHorario reemplaza las franjas, y las que se quitan deben borrarse.
        builder.HasMany(m => m.Horarios)
            .WithOne(h => h.Medico)
            .HasForeignKey(h => h.MedicoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Dos relaciones con la misma tabla: el médico como sustituto y como sustituido.
        // Restrict: el historial de sustituciones nunca se borra.
        builder.HasMany(m => m.SustitucionesRealizadas)
            .WithOne(s => s.MedicoSustituto)
            .HasForeignKey(s => s.MedicoSustitutoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.SustitucionesRecibidas)
            .WithOne(s => s.MedicoSustituido)
            .HasForeignKey(s => s.MedicoSustituidoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Pacientes)
            .WithOne(p => p.Medico)
            .HasForeignKey(p => p.MedicoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict también evita que SQL Server rechace la tabla Consultas por tener dos caminos de borrado
        // en cascada desde Medicos (directo y a través de Pacientes).
        builder.HasMany(m => m.Consultas)
            .WithOne(c => c.Medico)
            .HasForeignKey(c => c.MedicoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
