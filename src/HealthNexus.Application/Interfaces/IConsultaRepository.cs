using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Interfaces;

public interface IConsultaRepository
{
    /// <summary>Devuelve la consulta con su paciente y su médico, o null si no existe.</summary>
    Task<Consulta?> ObtenerAsync(int id);

    /// <summary>Indica si el médico ya tiene una consulta programada a esa fecha y hora.</summary>
    Task<bool> ExisteProgramadaAsync(int medicoId, DateTime fechaHora);

    /// <summary>Historial médico del paciente, de la consulta más reciente a la más antigua.</summary>
    Task<List<Consulta>> ListarPorPacienteAsync(int pacienteId);

    /// <summary>Consultas del médico en un día, ordenadas por hora.</summary>
    Task<List<Consulta>> ListarPorMedicoAsync(int medicoId, DateOnly fecha);

    void Agregar(Consulta consulta);
}
