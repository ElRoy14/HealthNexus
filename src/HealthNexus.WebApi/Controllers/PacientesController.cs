using HealthNexus.Application.Consultas;
using HealthNexus.Application.Pacientes;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>Pacientes, su médico asignado y su historial médico.</summary>
[ApiController]
[Route("api/pacientes")]
public class PacientesController(PacienteService pacientes) : ControllerBase
{
    /// <summary>Lista los pacientes, opcionalmente solo los asignados a un médico (?medicoId=3).</summary>
    [HttpGet]
    public Task<List<PacienteResponse>> Listar([FromQuery] int? medicoId) =>
        pacientes.ListarAsync(medicoId);

    [HttpGet("{id:int}")]
    public Task<PacienteResponse> Obtener(int id) =>
        pacientes.ObtenerAsync(id);

    [HttpPost]
    public async Task<ActionResult<PacienteResponse>> Registrar(PacienteRequest datos)
    {
        var paciente = await pacientes.RegistrarAsync(datos);
        return CreatedAtAction(nameof(Obtener), new { id = paciente.Id }, paciente);
    }

    /// <summary>Actualiza los datos del paciente, incluido el médico que le corresponde.</summary>
    [HttpPut("{id:int}")]
    public Task<PacienteResponse> Actualizar(int id, PacienteRequest datos) =>
        pacientes.ActualizarAsync(id, datos);

    /// <summary>Historial médico: todas las consultas del paciente, con cualquier médico, de la más reciente a la más antigua.</summary>
    [HttpGet("{id:int}/consultas")]
    public Task<List<ConsultaResponse>> Historial(int id, [FromServices] ConsultaService consultas) =>
        consultas.HistorialPacienteAsync(id);
}
