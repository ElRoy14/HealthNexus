using HealthNexus.Domain.Common;

namespace HealthNexus.Domain.Entities;

/// <summary>
/// Datos comunes a todas las personas del centro: empleados (médicos y personal de apoyo) y pacientes.
/// </summary>
/// <remarks>
/// <see cref="NumeroSeguridadSocial"/> se deja aquí porque el enunciado lo exige tanto al personal como a los
/// pacientes (es el número con el que el paciente está afiliado al sistema de salud).
/// </remarks>
public abstract class Persona : EntidadBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public string NumeroSeguridadSocial { get; set; } = string.Empty;
}
