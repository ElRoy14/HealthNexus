namespace HealthNexus.Application.Common;

/// <summary>
/// Mensajes en español de los atributos de validación de los DTOs ({0} es el nombre del campo).
/// La WebApi los aplica automáticamente antes de llamar a los servicios y responde 400 si alguno falla.
/// </summary>
public static class MensajesValidacion
{
    public const string Obligatorio = "El campo {0} es obligatorio.";
    public const string Longitud = "El campo {0} admite como máximo {1} caracteres.";
    public const string Rango = "El campo {0} debe estar entre {1} y {2}.";
    public const string ValorNoValido = "El campo {0} no tiene un valor válido.";
}
