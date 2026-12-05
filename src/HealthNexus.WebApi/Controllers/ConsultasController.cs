using HealthNexus.Application.Consultas;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>
/// Consultas: el paciente agenda con un médico dentro de su horario y el médico registra el diagnóstico.
/// El historial del paciente está en <c>GET api/pacientes/{id}/consultas</c> y la agenda del médico en
/// <c>GET api/medicos/{id}/agenda</c>.
/// </summary>
[ApiController]
[Route("api/consultas")]
public class ConsultasController(ConsultaService consultas) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ConsultaResponse>> Agendar(AgendarConsultaRequest datos)
    {
        var consulta = await consultas.AgendarAsync(datos);
        return StatusCode(StatusCodes.Status201Created, consulta);
    }

    /// <summary>Registra el diagnóstico; la consulta pasa a realizada y queda en el historial del paciente.</summary>
    [HttpPost("{id:int}/atencion")]
    public Task<ConsultaResponse> RegistrarAtencion(int id, RegistrarAtencionRequest datos) =>
        consultas.RegistrarAtencionAsync(id, datos);

    [HttpPost("{id:int}/cancelar")]
    public Task<ConsultaResponse> Cancelar(int id) =>
        consultas.CancelarAsync(id);
}
