using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Interfaces;

/// <summary>
/// No tiene método Agregar: las sustituciones se crean con <see cref="Medico.IniciarSustitucion"/>
/// y se guardan junto con el médico.
/// </summary>
public interface ISustitucionRepository
{
    /// <summary>Devuelve la sustitución con ambos médicos, o null si no existe.</summary>
    Task<Sustitucion?> ObtenerAsync(int id);

    /// <summary>
    /// Historial de sustituciones. Si se indica <paramref name="medicoId"/>, solo las de ese médico
    /// (como sustituto o como sustituido). Con <paramref name="soloEnCurso"/>, solo las que no tienen fecha de baja.
    /// </summary>
    Task<List<Sustitucion>> ListarAsync(int? medicoId, bool soloEnCurso);
}
