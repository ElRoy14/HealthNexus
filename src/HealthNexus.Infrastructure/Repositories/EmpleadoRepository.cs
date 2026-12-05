using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class EmpleadoRepository(HealthNexusDbContext db) : IEmpleadoRepository
{
    /// <summary>
    /// Devuelve el <see cref="Medico"/> o <see cref="PersonalApoyo"/> concreto. Carga las vacaciones porque
    /// <see cref="Empleado.SolicitarVacaciones"/> revisa los solapes contra ellas.
    /// </summary>
    public Task<Empleado?> ObtenerConVacacionesAsync(int empleadoId) =>
        db.Empleados
            .Include(e => e.Vacaciones)
            .FirstOrDefaultAsync(e => e.Id == empleadoId);

    public Task<PeriodoVacaciones?> ObtenerVacacionesAsync(int periodoId) =>
        db.PeriodosVacaciones
            .Include(v => v.Empleado)
            .FirstOrDefaultAsync(v => v.Id == periodoId);

    public Task<List<PeriodoVacaciones>> ListarVacacionesAsync(EstadoVacaciones? estado)
    {
        var consulta = db.PeriodosVacaciones
            .AsNoTracking()
            .Include(v => v.Empleado)
            .AsQueryable();

        if (estado is not null)
            consulta = consulta.Where(v => v.Estado == estado);

        return consulta.OrderBy(v => v.FechaInicio).ToListAsync();
    }

    public Task<bool> NifEnUsoAsync(string nif, int? excluirId) =>
        db.Empleados.AnyAsync(e => e.Nif == nif && (excluirId == null || e.Id != excluirId));
}
