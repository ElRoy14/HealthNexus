using HealthNexus.Domain.Common;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Entities;

/// <summary>Período de vacaciones de un empleado (médico o personal de apoyo).</summary>
public class PeriodoVacaciones : EntidadBase
{
    public int EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }

    public DateOnly FechaSolicitud { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public EstadoVacaciones Estado { get; set; }

    /// <summary>Año al que se imputan las vacaciones (el del inicio del período).</summary>
    public int Anio => FechaInicio.Year;

    /// <summary>Días naturales del período, ambos extremos incluidos.</summary>
    public int Dias => FechaFin.DayNumber - FechaInicio.DayNumber + 1;

    public bool SeSolapaCon(DateOnly inicio, DateOnly fin) => FechaInicio <= fin && inicio <= FechaFin;

    public void Aprobar()
    {
        ExigirEstado(EstadoVacaciones.Solicitadas, "aprobar");
        Estado = EstadoVacaciones.Planificadas;
    }

    public void Rechazar()
    {
        ExigirEstado(EstadoVacaciones.Solicitadas, "rechazar");
        Estado = EstadoVacaciones.Rechazadas;
    }

    /// <summary>Marca como disfrutadas unas vacaciones planificadas que ya terminaron.</summary>
    public void RegistrarDisfrute(DateOnly hoy)
    {
        ExigirEstado(EstadoVacaciones.Planificadas, "registrar como disfrutadas");
        if (FechaFin > hoy)
            throw new ReglaNegocioException($"Las vacaciones terminan el {FechaFin:dd/MM/yyyy}; aún no se han disfrutado.");
        Estado = EstadoVacaciones.Disfrutadas;
    }

    private void ExigirEstado(EstadoVacaciones requerido, string accion)
    {
        if (Estado != requerido)
            throw new ReglaNegocioException($"Solo se pueden {accion} vacaciones en estado {requerido}; están {Estado}.");
    }
}
