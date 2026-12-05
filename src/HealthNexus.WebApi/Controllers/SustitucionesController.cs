using HealthNexus.Application.Sustituciones;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Controllers;

/// <summary>Sustituciones entre médicos. No se borran: al terminar se les asigna la fecha de baja.</summary>
[ApiController]
[Route("api/sustituciones")]
public class SustitucionesController(SustitucionService sustituciones) : ControllerBase
{
    /// <summary>
    /// Historial de sustituciones. Con ?medicoId=3, las que hizo y las que recibió ese médico;
    /// con ?soloEnCurso=true, solo las que no tienen fecha de baja.
    /// </summary>
    [HttpGet]
    public Task<List<SustitucionResponse>> Listar([FromQuery] int? medicoId, [FromQuery] bool soloEnCurso = false) =>
        sustituciones.ListarAsync(medicoId, soloEnCurso);

    /// <summary>Da de alta una sustitución: un médico sustituto empieza a cubrir a un titular o interino.</summary>
    [HttpPost]
    public async Task<ActionResult<SustitucionResponse>> Iniciar(IniciarSustitucionRequest datos)
    {
        var sustitucion = await sustituciones.IniciarAsync(datos);
        return StatusCode(StatusCodes.Status201Created, sustitucion);
    }

    /// <summary>Da de baja la sustitución en la fecha indicada. El registro queda en el historial.</summary>
    [HttpPost("{id:int}/finalizar")]
    public Task<SustitucionResponse> Finalizar(int id, FinalizarSustitucionRequest datos) =>
        sustituciones.FinalizarAsync(id, datos.FechaBaja);
}

/// <summary>Cuerpo de <c>POST api/sustituciones/{id}/finalizar</c>.</summary>
public record FinalizarSustitucionRequest(DateOnly FechaBaja);
