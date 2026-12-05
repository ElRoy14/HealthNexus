using HealthNexus.Domain.Common;

namespace HealthNexus.Domain.Entities;

/// <summary>Franja en la que un médico pasa consulta un día concreto de la semana.</summary>
public class HorarioConsulta : EntidadBase
{
    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }

    public DayOfWeek DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
}
