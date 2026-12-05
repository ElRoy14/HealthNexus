using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class PacienteRepository(HealthNexusDbContext db) : IPacienteRepository
{
    /// <summary>Incluye el médico asignado, cuyo nombre devuelve <c>PacienteResponse</c>.</summary>
    public Task<Paciente?> ObtenerAsync(int id) =>
        db.Pacientes
            .Include(p => p.Medico)
            .FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Paciente>> ListarAsync(int? medicoId)
    {
        var consulta = db.Pacientes
            .AsNoTracking()
            .Include(p => p.Medico)
            .AsQueryable();

        if (medicoId is not null)
            consulta = consulta.Where(p => p.MedicoId == medicoId);

        return consulta.OrderBy(p => p.Nombre).ToListAsync();
    }

    public Task<bool> NifEnUsoAsync(string nif, int? excluirId) =>
        db.Pacientes.AnyAsync(p => p.Nif == nif && (excluirId == null || p.Id != excluirId));

    public void Agregar(Paciente paciente) => db.Pacientes.Add(paciente);
}
