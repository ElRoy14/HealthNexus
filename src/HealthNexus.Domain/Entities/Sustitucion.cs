using HealthNexus.Domain.Common;

namespace HealthNexus.Domain.Entities;

/// <summary>
/// Registro histórico de una sustitución: qué médico sustituto cubre a qué médico titular o interino, y entre qué fechas.
/// Al terminar no se borra: se le asigna la fecha de baja.
/// </summary>
public class Sustitucion : EntidadBase
{
    public int MedicoSustitutoId { get; set; }
    public Medico? MedicoSustituto { get; set; }

    public int MedicoSustituidoId { get; set; }
    public Medico? MedicoSustituido { get; set; }

    public DateOnly FechaAlta { get; set; }

    /// <summary>Nula mientras la sustitución sigue en curso.</summary>
    public DateOnly? FechaBaja { get; set; }

    public bool EstaEnCurso => FechaBaja is null;

    public void Finalizar(DateOnly fechaBaja)
    {
        if (!EstaEnCurso)
            throw new ReglaNegocioException($"La sustitución ya finalizó el {FechaBaja:dd/MM/yyyy}.");
        if (fechaBaja < FechaAlta)
            throw new ReglaNegocioException("La fecha de baja no puede ser anterior a la fecha de alta.");
        FechaBaja = fechaBaja;
    }
}
