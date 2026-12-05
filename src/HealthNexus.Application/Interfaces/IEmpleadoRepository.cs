using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Interfaces;

/// <summary>Operaciones comunes a todos los empleados (médicos y personal de apoyo) y a sus vacaciones.</summary>
public interface IEmpleadoRepository
{
    /// <summary>Devuelve el empleado con su historial de vacaciones, o null si no existe.</summary>
    Task<Empleado?> ObtenerConVacacionesAsync(int empleadoId);

    /// <summary>Devuelve un período de vacaciones con su empleado, o null si no existe.</summary>
    Task<PeriodoVacaciones?> ObtenerVacacionesAsync(int periodoId);

    /// <summary>
    /// Períodos de vacaciones de todos los empleados, con su empleado, ordenados por fecha de inicio.
    /// Si se indica <paramref name="estado"/>, solo los de ese estado (por ejemplo, las solicitudes pendientes).
    /// </summary>
    Task<List<PeriodoVacaciones>> ListarVacacionesAsync(EstadoVacaciones? estado);

    /// <summary>Indica si otro empleado (distinto de <paramref name="excluirId"/>) ya usa ese NIF.</summary>
    Task<bool> NifEnUsoAsync(string nif, int? excluirId);
}
