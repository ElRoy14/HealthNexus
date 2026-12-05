using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Interfaces;

public interface IPersonalApoyoRepository
{
    Task<PersonalApoyo?> ObtenerAsync(int id);

    /// <summary>Lista el personal de apoyo; si se indica <paramref name="tipo"/>, solo los de ese tipo.</summary>
    Task<List<PersonalApoyo>> ListarAsync(TipoPersonalApoyo? tipo);

    void Agregar(PersonalApoyo empleado);
}
