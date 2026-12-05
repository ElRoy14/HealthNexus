using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Interfaces;

public interface IPacienteRepository
{
    /// <summary>Devuelve el paciente con su médico asignado, o null si no existe.</summary>
    Task<Paciente?> ObtenerAsync(int id);

    /// <summary>Lista los pacientes; si se indica <paramref name="medicoId"/>, solo los de ese médico.</summary>
    Task<List<Paciente>> ListarAsync(int? medicoId);

    /// <summary>Indica si otro paciente (distinto de <paramref name="excluirId"/>) ya usa ese NIF.</summary>
    Task<bool> NifEnUsoAsync(string nif, int? excluirId);

    void Agregar(Paciente paciente);
}
