using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Vacaciones;

/// <summary>Datos para solicitar vacaciones.</summary>
public record SolicitarVacacionesRequest(int EmpleadoId, DateOnly FechaInicio, DateOnly FechaFin);

/// <summary>Datos que se devuelven de un período de vacaciones.</summary>
public record PeriodoVacacionesResponse(
    int Id,
    int EmpleadoId,
    string EmpleadoNombre,
    DateOnly FechaSolicitud,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    int Dias,
    EstadoVacaciones Estado)
{
    public static PeriodoVacacionesResponse Desde(PeriodoVacaciones v) => new(
        v.Id, v.EmpleadoId, v.Empleado?.Nombre ?? "",
        v.FechaSolicitud, v.FechaInicio, v.FechaFin, v.Dias, v.Estado);
}

/// <summary>Resumen de las vacaciones de un empleado en un año.</summary>
public record VacacionesAnioResponse(
    int Anio,
    int DiasDisfrutados,
    int DiasPlanificados,
    List<PeriodoVacacionesResponse> Periodos);
