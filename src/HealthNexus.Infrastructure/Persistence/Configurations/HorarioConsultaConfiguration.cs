using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

/// <summary>La relación con <see cref="Medico"/> se configura en <see cref="MedicoConfiguration"/>.</summary>
public class HorarioConsultaConfiguration : IEntityTypeConfiguration<HorarioConsulta>
{
    public void Configure(EntityTypeBuilder<HorarioConsulta> builder)
    {
        builder.ToTable("HorariosConsulta", tabla =>
            tabla.HasCheckConstraint("CK_HorariosConsulta_Horas", "[HoraInicio] < [HoraFin]"));
    }
}
