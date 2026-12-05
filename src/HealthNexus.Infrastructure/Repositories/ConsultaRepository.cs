using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class ConsultaRepository(HealthNexusDbContext db) : IConsultaRepository
{
    /// <summary>Incluye paciente y médico, cuyos nombres devuelve <c>ConsultaResponse</c>.</summary>
    public Task<Consulta?> ObtenerAsync(int id) =>
        db.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteProgramadaAsync(int medicoId, DateTime fechaHora) =>
        db.Consultas.AnyAsync(c =>
            c.MedicoId == medicoId && c.FechaHora == fechaHora && c.Estado == EstadoConsulta.Programada);

    public Task<List<Consulta>> ListarPorPacienteAsync(int pacienteId) =>
        db.Consultas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Where(c => c.PacienteId == pacienteId)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync();

    public Task<List<Consulta>> ListarPorMedicoAsync(int medicoId, DateOnly fecha)
    {
        // Rango [inicio del día, inicio del día siguiente): compara la columna directamente, sin convertirla a fecha.
        var desde = fecha.ToDateTime(TimeOnly.MinValue);
        var hasta = desde.AddDays(1);

        return db.Consultas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Where(c => c.MedicoId == medicoId && c.FechaHora >= desde && c.FechaHora < hasta)
            .OrderBy(c => c.FechaHora)
            .ToListAsync();
    }

    public void Agregar(Consulta consulta) => db.Consultas.Add(consulta);
}
