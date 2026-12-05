using HealthNexus.Application.Consultas;
using HealthNexus.Application.Medicos;
using HealthNexus.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>Médicos: titulares, interinos y sustitutos, con su horario de consulta y su agenda.</summary>
[ApiController]
[Route("api/medicos")]
public class MedicosController(MedicoService medicos) : ControllerBase
{
    /// <summary>Lista los médicos, opcionalmente solo los de un tipo (?tipo=Sustituto).</summary>
    [HttpGet]
    public Task<List<MedicoResponse>> Listar([FromQuery] TipoMedico? tipo) =>
        medicos.ListarAsync(tipo);

    [HttpGet("{id:int}")]
    public Task<MedicoResponse> Obtener(int id) =>
        medicos.ObtenerAsync(id);

    [HttpPost]
    public async Task<ActionResult<MedicoResponse>> Registrar(MedicoRequest datos)
    {
        var medico = await medicos.RegistrarAsync(datos);
        return CreatedAtAction(nameof(Obtener), new { id = medico.Id }, medico);
    }

    [HttpPut("{id:int}")]
    public Task<MedicoResponse> Actualizar(int id, MedicoRequest datos) =>
        medicos.ActualizarAsync(id, datos);

    /// <summary>Reemplaza el horario semanal completo. Una lista vacía deja al médico sin horario.</summary>
    [HttpPut("{id:int}/horario")]
    public Task<MedicoResponse> DefinirHorario(int id, List<HorarioDto> horario) =>
        medicos.DefinirHorarioAsync(id, horario);

    /// <summary>Consultas del médico en un día (?fecha=2026-12-10). Sin fecha, las de hoy.</summary>
    [HttpGet("{id:int}/agenda")]
    public Task<List<ConsultaResponse>> Agenda(int id, [FromQuery] DateOnly? fecha, [FromServices] ConsultaService consultas) =>
        consultas.AgendaMedicoAsync(id, fecha ?? DateOnly.FromDateTime(DateTime.Now));
}
