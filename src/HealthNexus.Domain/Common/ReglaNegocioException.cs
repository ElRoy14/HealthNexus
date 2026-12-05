namespace HealthNexus.Domain.Common;

/// <summary>Se lanza cuando una operación viola una regla de negocio del centro de salud.</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
