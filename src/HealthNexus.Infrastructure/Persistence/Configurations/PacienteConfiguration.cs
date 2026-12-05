using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>
/// Los pacientes van en su propia tabla, separada de <c>Empleados</c>: así un empleado puede ser también
/// paciente del centro con el mismo NIF.
/// </summary>
public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Pacientes");

        builder.ConfigurarDatosPersonales();

        // El NIF no se repite entre pacientes.
        builder.HasIndex(p => p.Nif).IsUnique();

        // Restrict: el historial médico no se borra en cascada junto con el paciente.
        builder.HasMany(p => p.Consultas)
            .WithOne(c => c.Paciente)
            .HasForeignKey(c => c.PacienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
