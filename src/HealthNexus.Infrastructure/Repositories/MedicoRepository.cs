using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class MedicoRepository(HealthNexusDbContext db) : IMedicoRepository
{
    /// <summary>
    /// Carga el horario y las sustituciones: sin ellos las reglas del Dominio darían un resultado incorrecto
    /// (por ejemplo, <see cref="Medico.EstaRealizandoSustitucion"/> sería siempre falso).
    /// </summary>
    public Task<Medico?> ObtenerAsync(int id) =>
        db.Medicos
            .Include(m => m.Horarios)
            .Include(m => m.SustitucionesRealizadas)
            .Include(m => m.SustitucionesRecibidas)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id);

    /// <summary>Solo lectura. Incluye lo que necesita <c>MedicoResponse</c>: horario y si está sustituyendo.</summary>
    public Task<List<Medico>> ListarAsync(TipoMedico? tipo)
    {
        var consulta = db.Medicos
            .AsNoTracking()
            .Include(m => m.Horarios)
            .Include(m => m.SustitucionesRealizadas)
            .AsSplitQuery();

        if (tipo is not null)
            consulta = consulta.Where(m => m.Tipo == tipo);

        return consulta.OrderBy(m => m.Nombre).ToListAsync();
    }

    public Task<bool> NumeroColegiadoEnUsoAsync(string numeroColegiado, int? excluirId) =>
        db.Medicos.AnyAsync(m => m.NumeroColegiado == numeroColegiado && (excluirId == null || m.Id != excluirId));

    public void Agregar(Medico medico) => db.Medicos.Add(medico);
}
