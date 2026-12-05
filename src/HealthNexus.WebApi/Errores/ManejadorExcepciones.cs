using HealthNexus.Application.Common;
using HealthNexus.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HealthNexus.WebApi.Errores;

/// <summary>
/// Convierte las excepciones de las capas internas en respuestas HTTP con formato ProblemDetails (RFC 9457),
/// para que Angular reciba siempre la misma estructura: <c>{ status, title, detail }</c>.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><see cref="NoEncontradoException"/> → 404: el Id pedido no existe.</item>
/// <item><see cref="ReglaNegocioException"/> → 422: los datos tienen el formato correcto, pero incumplen una regla
/// del centro de salud (consulta fuera de horario, vacaciones sin antigüedad, NIF repetido…).</item>
/// <item>Cualquier otra → 500, sin mostrar detalles internos al usuario.</item>
/// </list>
/// Los datos con formato incorrecto (campo vacío, texto demasiado largo) no llegan aquí: los rechaza la
/// validación automática de los controladores con un 400.
/// </remarks>
public class ManejadorExcepciones(IProblemDetailsService problemDetails, ILogger<ManejadorExcepciones> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception excepcion, CancellationToken cancelacion)
    {
        var (estado, titulo, detalle) = excepcion switch
        {
            NoEncontradoException => (StatusCodes.Status404NotFound, "Registro no encontrado", excepcion.Message),
            ReglaNegocioException => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida", excepcion.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor",
                  "Ocurrió un error inesperado. Inténtelo de nuevo más tarde.")
        };

        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(excepcion, "Error no controlado en {Metodo} {Ruta}", http.Request.Method, http.Request.Path);

        http.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails { Status = estado, Title = titulo, Detail = detalle }
        });
    }
}
