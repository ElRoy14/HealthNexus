using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class SustitucionRepository(HealthNexusDbContext db) : ISustitucionRepository
{
    /// <summary>Incluye a los dos médicos, cuyos nombres devuelve <c>SustitucionResponse</c>.</summary>
    public Task<Sustitucion?> ObtenerAsync(int id) =>
        db.Sustituciones
            .Include(s => s.MedicoSustituto)
            .Include(s => s.MedicoSustituido)
            .FirstOrDefaultAsync(s => s.Id == id);

    /// <summary>De la sustitución más reciente a la más antigua.</summary>
    public Task<List<Sustitucion>> ListarAsync(int? medicoId, bool soloEnCurso)
    {
        var consulta = db.Sustituciones
            .AsNoTracking()
            .Include(s => s.MedicoSustituto)
            .Include(s => s.MedicoSustituido)
            .AsQueryable();

        if (medicoId is not null)
            consulta = consulta.Where(s => s.MedicoSustitutoId == medicoId || s.MedicoSustituidoId == medicoId);

        if (soloEnCurso)
            consulta = consulta.Where(s => s.FechaBaja == null);

        return consulta.OrderByDescending(s => s.FechaAlta).ToListAsync();
    }
}
