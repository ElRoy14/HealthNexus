using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Vacaciones;

/// <summary>
/// Casos de uso de vacaciones para todo el personal (médicos y personal de apoyo):
/// solicitar, aprobar, rechazar, registrar el disfrute y ver el historial por año.
/// </summary>
public class VacacionesService
{
    private readonly IEmpleadoRepository _empleados;
    private readonly IUnitOfWork _unitOfWork;

    public VacacionesService(IEmpleadoRepository empleados, IUnitOfWork unitOfWork)
    {
        _empleados = empleados;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Vacaciones de todo el personal; con <paramref name="estado"/> = Solicitadas, la bandeja de solicitudes
    /// pendientes de aprobar.
    /// </summary>
    public async Task<List<PeriodoVacacionesResponse>> ListarAsync(EstadoVacaciones? estado = null)
    {
        var periodos = await _empleados.ListarVacacionesAsync(estado);
        return periodos.Select(PeriodoVacacionesResponse.Desde).ToList();
    }

    public async Task<PeriodoVacacionesResponse> SolicitarAsync(SolicitarVacacionesRequest datos)
    {
        var empleado = await BuscarEmpleadoAsync(datos.EmpleadoId);
        var hoy = DateOnly.FromDateTime(DateTime.Now);

        // El Dominio valida: 1 año de antigüedad, fechas correctas y sin solapes.
        var periodo = empleado.SolicitarVacaciones(datos.FechaInicio, datos.FechaFin, hoy);

        await _unitOfWork.GuardarCambiosAsync();
        return PeriodoVacacionesResponse.Desde(periodo);
    }

    /// <summary>Aprueba la solicitud: las vacaciones pasan a estar planificadas.</summary>
    public async Task<PeriodoVacacionesResponse> AprobarAsync(int periodoId)
    {
        var periodo = await BuscarPeriodoAsync(periodoId);
        periodo.Aprobar();

        await _unitOfWork.GuardarCambiosAsync();
        return PeriodoVacacionesResponse.Desde(periodo);
    }

    public async Task<PeriodoVacacionesResponse> RechazarAsync(int periodoId)
    {
        var periodo = await BuscarPeriodoAsync(periodoId);
        periodo.Rechazar();

        await _unitOfWork.GuardarCambiosAsync();
        return PeriodoVacacionesResponse.Desde(periodo);
    }

    /// <summary>Marca como disfrutadas unas vacaciones planificadas que ya terminaron.</summary>
    public async Task<PeriodoVacacionesResponse> RegistrarDisfruteAsync(int periodoId)
    {
        var periodo = await BuscarPeriodoAsync(periodoId);
        periodo.RegistrarDisfrute(DateOnly.FromDateTime(DateTime.Now));

        await _unitOfWork.GuardarCambiosAsync();
        return PeriodoVacacionesResponse.Desde(periodo);
    }

    /// <summary>Historial de vacaciones del empleado agrupado por año, del más reciente al más antiguo.</summary>
    public async Task<List<VacacionesAnioResponse>> HistorialAsync(int empleadoId)
    {
        var empleado = await BuscarEmpleadoAsync(empleadoId);

        return empleado.Vacaciones
            .GroupBy(v => v.Anio)
            .OrderByDescending(grupo => grupo.Key)
            .Select(grupo => new VacacionesAnioResponse(
                Anio: grupo.Key,
                DiasDisfrutados: grupo.Where(v => v.Estado == EstadoVacaciones.Disfrutadas).Sum(v => v.Dias),
                DiasPlanificados: grupo.Where(v => v.Estado == EstadoVacaciones.Planificadas).Sum(v => v.Dias),
                Periodos: grupo.OrderBy(v => v.FechaInicio).Select(PeriodoVacacionesResponse.Desde).ToList()))
            .ToList();
    }

    private async Task<Empleado> BuscarEmpleadoAsync(int id)
    {
        var empleado = await _empleados.ObtenerConVacacionesAsync(id);
        if (empleado is null)
            throw new NoEncontradoException("Empleado", id);
        return empleado;
    }

    private async Task<PeriodoVacaciones> BuscarPeriodoAsync(int id)
    {
        var periodo = await _empleados.ObtenerVacacionesAsync(id);
        if (periodo is null)
            throw new NoEncontradoException("Período de vacaciones", id);
        return periodo;
    }
}
