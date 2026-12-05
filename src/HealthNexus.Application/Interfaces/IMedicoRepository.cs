using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Interfaces;

public interface IMedicoRepository
{
    /// <summary>Devuelve el médico con su horario y sus sustituciones, o null si no existe.</summary>
    Task<Medico?> ObtenerAsync(int id);

    /// <summary>Lista los médicos; si se indica <paramref name="tipo"/>, solo los de ese tipo.</summary>
    Task<List<Medico>> ListarAsync(TipoMedico? tipo);

    /// <summary>Indica si otro médico (distinto de <paramref name="excluirId"/>) ya usa ese número de colegiado.</summary>
    Task<bool> NumeroColegiadoEnUsoAsync(string numeroColegiado, int? excluirId);

    void Agregar(Medico medico);
}
