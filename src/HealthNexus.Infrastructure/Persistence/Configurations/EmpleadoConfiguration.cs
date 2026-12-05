using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>
/// Herencia en tablas separadas (TPT): <c>Empleados</c> guarda lo común a todo el personal, y
/// <c>Medicos</c> y <c>PersonalApoyo</c> solo lo propio de cada uno, unidas por el mismo Id.
/// Así las tablas que deben apuntar a un médico (horarios, sustituciones, pacientes, consultas) tienen
/// su clave foránea hacia <c>Medicos</c>, y la base de datos impide asignarles un celador o un ATS.
/// </summary>
public class EmpleadoConfiguration : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> builder)
    {
        builder.UseTptMappingStrategy();
        builder.ToTable("Empleados", tabla =>
            tabla.HasCheckConstraint("CK_Empleados_Salario", "[Salario] >= 0"));

        builder.ConfigurarDatosPersonales();
        builder.Property(e => e.Municipio).HasMaxLength(Longitudes.Municipio);
        builder.Property(e => e.Provincia).HasMaxLength(Longitudes.Provincia);
        builder.Property(e => e.Salario).HasPrecision(12, 2);

        // El NIF no se repite entre empleados (médicos y personal de apoyo).
        builder.HasIndex(e => e.Nif).IsUnique();

        // Restrict: el historial de vacaciones no se borra en cascada junto con el empleado.
        builder.HasMany(e => e.Vacaciones)
            .WithOne(v => v.Empleado)
            .HasForeignKey(v => v.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
