using System.ComponentModel.DataAnnotations;
using HealthNexus.Application.Common;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Pacientes;

/// <summary>Datos que llegan para registrar o actualizar un paciente. <c>MedicoId</c> es el médico que le corresponde.</summary>
public record PacienteRequest(
    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Nombre, ErrorMessage = MensajesValidacion.Longitud)]
    string Nombre,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Direccion, ErrorMessage = MensajesValidacion.Longitud)]
    string Direccion,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Telefono, ErrorMessage = MensajesValidacion.Longitud)]
    string Telefono,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.CodigoPostal, ErrorMessage = MensajesValidacion.Longitud)]
    string CodigoPostal,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Nif, ErrorMessage = MensajesValidacion.Longitud)]
    string Nif,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.NumeroSeguridadSocial, ErrorMessage = MensajesValidacion.Longitud)]
    string NumeroSeguridadSocial,

    int MedicoId);

/// <summary>Datos que se devuelven de un paciente.</summary>
public record PacienteResponse(
    int Id,
    string Nombre,
    string Direccion,
    string Telefono,
    string CodigoPostal,
    string Nif,
    string NumeroSeguridadSocial,
    int MedicoId,
    string MedicoNombre)
{
    public static PacienteResponse Desde(Paciente p) => new(
        p.Id, p.Nombre, p.Direccion, p.Telefono, p.CodigoPostal, p.Nif, p.NumeroSeguridadSocial,
        p.MedicoId, p.Medico?.Nombre ?? "");
}
