using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>
/// La relación con <see cref="Empleado"/> se configura en <see cref="EmpleadoConfiguration"/>.
/// <c>Anio</c> y <c>Dias</c> se calculan a partir de las fechas y no se guardan.
/// </summary>
public class PeriodoVacacionesConfiguration : IEntityTypeConfiguration<PeriodoVacaciones>
{
    public void Configure(EntityTypeBuilder<PeriodoVacaciones> builder)
    {
        builder.ToTable("PeriodosVacaciones", tabla =>
            tabla.HasCheckConstraint("CK_PeriodosVacaciones_Fechas", "[FechaFin] >= [FechaInicio]"));
    }
}
