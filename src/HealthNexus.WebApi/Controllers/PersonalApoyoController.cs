using HealthNexus.Application.PersonalDeApoyo;
using HealthNexus.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>Personal que no es médico: ATS, ATS de zona, auxiliares de enfermería, celadores y administrativos.</summary>
[ApiController]
[Route("api/personal-apoyo")]
public class PersonalApoyoController(PersonalApoyoService personal) : ControllerBase
{
    /// <summary>Lista el personal de apoyo, opcionalmente solo los de un tipo (?tipo=Celador).</summary>
    [HttpGet]
    public Task<List<PersonalApoyoResponse>> Listar([FromQuery] TipoPersonalApoyo? tipo) =>
        personal.ListarAsync(tipo);

    [HttpGet("{id:int}")]
    public Task<PersonalApoyoResponse> Obtener(int id) =>
        personal.ObtenerAsync(id);

    [HttpPost]
    public async Task<ActionResult<PersonalApoyoResponse>> Registrar(PersonalApoyoRequest datos)
    {
        var empleado = await personal.RegistrarAsync(datos);
        return CreatedAtAction(nameof(Obtener), new { id = empleado.Id }, empleado);
    }

    [HttpPut("{id:int}")]
    public Task<PersonalApoyoResponse> Actualizar(int id, PersonalApoyoRequest datos) =>
        personal.ActualizarAsync(id, datos);
}
