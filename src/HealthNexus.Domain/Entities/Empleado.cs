using HealthNexus.Domain.Common;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Entities;

/// <summary>
/// Cualquier persona que trabaja en el centro de salud. Es la base de <see cref="Medico"/> y de
/// <see cref="PersonalApoyo"/>: el médico también es un empleado, por eso no existe una entidad aparte.
/// </summary>
public abstract class Empleado : Persona
{
    /// <summary>Antigüedad mínima, en años, para tener derecho a vacaciones.</summary>
    public const int AniosMinimosParaVacaciones = 1;

    /// <summary>Municipio o ciudad de residencia (el enunciado lo llama "población").</summary>
    public string Municipio { get; set; } = string.Empty;
    public string Provincia { get; set; } = string.Empty;

    /// <summary>Fecha en la que empezó a trabajar en el centro. Determina el derecho a vacaciones.</summary>
    public DateOnly FechaIngreso { get; set; }
    public decimal Salario { get; set; }

    /// <summary>Historial completo de vacaciones: solicitadas, planificadas, disfrutadas y rechazadas.</summary>
    public List<PeriodoVacaciones> Vacaciones { get; set; } = [];

    /// <summary>Fecha a partir de la cual el empleado puede disfrutar vacaciones.</summary>
    public DateOnly FechaDerechoVacaciones => FechaIngreso.AddYears(AniosMinimosParaVacaciones);

    /// <summary>Registra una solicitud de vacaciones, que queda pendiente de aprobación.</summary>
    public PeriodoVacaciones SolicitarVacaciones(DateOnly fechaInicio, DateOnly fechaFin, DateOnly hoy)
    {
        if (fechaFin < fechaInicio)
            throw new ReglaNegocioException("La fecha de fin no puede ser anterior a la fecha de inicio.");
        if (fechaInicio < hoy)
            throw new ReglaNegocioException("No se pueden solicitar vacaciones en fechas pasadas.");
        if (fechaInicio < FechaDerechoVacaciones)
            throw new ReglaNegocioException(
                $"{Nombre} ingresó el {FechaIngreso:dd/MM/yyyy}; puede tomar vacaciones a partir del {FechaDerechoVacaciones:dd/MM/yyyy}.");
        if (Vacaciones.Any(v => v.Estado != EstadoVacaciones.Rechazadas && v.SeSolapaCon(fechaInicio, fechaFin)))
            throw new ReglaNegocioException("El período se solapa con otras vacaciones del empleado.");

        var periodo = new PeriodoVacaciones
        {
            Empleado = this,
            FechaSolicitud = hoy,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            Estado = EstadoVacaciones.Solicitadas
        };
        Vacaciones.Add(periodo);
        return periodo;
    }
}
