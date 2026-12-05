using HealthNexus.Application.Vacaciones;
using HealthNexus.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>
/// Vacaciones de todo el personal (médicos y personal de apoyo):
/// Solicitadas → Planificadas (aprobar) → Disfrutadas, o Solicitadas → Rechazadas.
/// </summary>
[ApiController]
[Route("api/vacaciones")]
public class VacacionesController(VacacionesService vacaciones) : ControllerBase
{
    /// <summary>Historial de vacaciones de un empleado agrupado por año, del más reciente al más antiguo.</summary>
    [HttpGet("~/api/empleados/{empleadoId:int}/vacaciones")]
    public Task<List<VacacionesAnioResponse>> Historial(int empleadoId) =>
        vacaciones.HistorialAsync(empleadoId);

    /// <summary>Vacaciones de todo el personal. Con ?estado=Solicitadas, las solicitudes pendientes de aprobar.</summary>
    [HttpGet]
    public Task<List<PeriodoVacacionesResponse>> Listar([FromQuery] EstadoVacaciones? estado) =>
        vacaciones.ListarAsync(estado);

    /// <summary>Registra una solicitud de vacaciones, que queda pendiente de aprobación.</summary>
    [HttpPost]
    public async Task<ActionResult<PeriodoVacacionesResponse>> Solicitar(SolicitarVacacionesRequest datos)
    {
        var periodo = await vacaciones.SolicitarAsync(datos);
        return StatusCode(StatusCodes.Status201Created, periodo);
    }

    /// <summary>Aprueba la solicitud: las vacaciones pasan a estar planificadas.</summary>
    [HttpPost("{id:int}/aprobar")]
    public Task<PeriodoVacacionesResponse> Aprobar(int id) =>
        vacaciones.AprobarAsync(id);

    [HttpPost("{id:int}/rechazar")]
    public Task<PeriodoVacacionesResponse> Rechazar(int id) =>
        vacaciones.RechazarAsync(id);

    /// <summary>Marca como disfrutadas unas vacaciones planificadas que ya terminaron.</summary>
    [HttpPost("{id:int}/disfrute")]
    public Task<PeriodoVacacionesResponse> RegistrarDisfrute(int id) =>
        vacaciones.RegistrarDisfruteAsync(id);
}
