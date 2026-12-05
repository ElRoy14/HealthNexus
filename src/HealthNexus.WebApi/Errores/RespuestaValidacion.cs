using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace HealthNexus.WebApi.Errores;

/// <summary>
/// Respuesta 400 cuando los datos recibidos no pasan la validación de los DTOs (campo vacío, texto demasiado
/// largo, valor de enum desconocido…). Se usa en lugar de la respuesta por defecto de ASP.NET Core para:
/// <list type="bullet">
/// <item>poner el título en español;</item>
/// <item>nombrar cada campo como en el JSON (<c>nif</c>, <c>horario[0].diaSemana</c>), para que Angular
/// sepa qué control del formulario marcar.</item>
/// </list>
/// </summary>
public static class RespuestaValidacion
{
    public static IActionResult Crear(ActionContext contexto)
    {
        var problema = contexto.HttpContext.RequestServices
            .GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(contexto.HttpContext, contexto.ModelState,
                StatusCodes.Status400BadRequest, "Los datos enviados no son válidos.");

        var errores = problema.Errors.ToDictionary(error => NombreJson(error.Key), error => error.Value);
        problema.Errors.Clear();
        foreach (var (campo, mensajes) in errores)
            problema.Errors[campo] = mensajes;

        return new BadRequestObjectResult(problema);
    }

    /// <summary>"Horarios[0].DiaSemana" → "horarios[0].diaSemana".</summary>
    private static string NombreJson(string clave) =>
        string.Join('.', clave.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
