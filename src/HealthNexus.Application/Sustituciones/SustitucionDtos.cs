using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Sustituciones;

/// <summary>Datos para dar de alta una sustitución: qué sustituto cubre a qué médico y desde cuándo.</summary>
public record IniciarSustitucionRequest(int MedicoSustitutoId, int MedicoSustituidoId, DateOnly FechaAlta);

/// <summary>Datos que se devuelven de una sustitución.</summary>
public record SustitucionResponse(
    int Id,
    int MedicoSustitutoId,
    string MedicoSustitutoNombre,
    int MedicoSustituidoId,
    string MedicoSustituidoNombre,
    DateOnly FechaAlta,
    DateOnly? FechaBaja,
    bool EstaEnCurso)
{
    public static SustitucionResponse Desde(Sustitucion s) => new(
        s.Id,
        s.MedicoSustitutoId, s.MedicoSustituto?.Nombre ?? "",
        s.MedicoSustituidoId, s.MedicoSustituido?.Nombre ?? "",
        s.FechaAlta, s.FechaBaja, s.EstaEnCurso);
}
