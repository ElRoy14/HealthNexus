using System.ComponentModel.DataAnnotations;
using HealthNexus.Application.Common;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Consultas;

/// <summary>
/// Datos para que un paciente agende una consulta con un médico.
/// <c>FechaHora</c> es la hora local del centro, sin zona horaria (por ejemplo <c>2026-12-10T09:30:00</c>).
/// </summary>
public record AgendarConsultaRequest(
    int PacienteId,
    int MedicoId,
    DateTime FechaHora,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Motivo, ErrorMessage = MensajesValidacion.Longitud)]
    string Motivo);

/// <summary>Lo que el médico determinó en la consulta.</summary>
public record RegistrarAtencionRequest(
    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Diagnostico, ErrorMessage = MensajesValidacion.Longitud)]
    string Diagnostico,

    [StringLength(Longitudes.Observaciones, ErrorMessage = MensajesValidacion.Longitud)]
    string? Observaciones);

/// <summary>Datos que se devuelven de una consulta.</summary>
public record ConsultaResponse(
    int Id,
    int PacienteId,
    string PacienteNombre,
    int MedicoId,
    string MedicoNombre,
    DateTime FechaHora,
    string Motivo,
    string? Diagnostico,
    string? Observaciones,
    EstadoConsulta Estado)
{
    public static ConsultaResponse Desde(Consulta c) => new(
        c.Id,
        c.PacienteId, c.Paciente?.Nombre ?? "",
        c.MedicoId, c.Medico?.Nombre ?? "",
        c.FechaHora, c.Motivo, c.Diagnostico, c.Observaciones, c.Estado);
}
