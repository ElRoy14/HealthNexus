using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;
using HealthNexus.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Repositories;

public class PersonalApoyoRepository(HealthNexusDbContext db) : IPersonalApoyoRepository
{
    public Task<PersonalApoyo?> ObtenerAsync(int id) =>
        db.PersonalApoyo.FirstOrDefaultAsync(e => e.Id == id);

    public Task<List<PersonalApoyo>> ListarAsync(TipoPersonalApoyo? tipo)
    {
        var consulta = db.PersonalApoyo.AsNoTracking();

        if (tipo is not null)
            consulta = consulta.Where(e => e.Tipo == tipo);

        return consulta.OrderBy(e => e.Nombre).ToListAsync();
    }

    public void Agregar(PersonalApoyo empleado) => db.PersonalApoyo.Add(empleado);
}
