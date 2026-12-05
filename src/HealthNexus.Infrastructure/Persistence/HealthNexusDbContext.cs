using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HealthNexus.Infrastructure.Persistence;

/// <summary>
/// Sesión con la base de datos. También es la unidad de trabajo: los repositorios agregan y modifican
/// entidades, y <see cref="GuardarCambiosAsync"/> lo guarda todo en una sola transacción.
/// </summary>
public class HealthNexusDbContext(DbContextOptions<HealthNexusDbContext> options) : DbContext(options), IUnitOfWork
{
    /// <summary>Errores de SQL Server por clave duplicada en un índice único (2601) o restricción única (2627).</summary>
    private static readonly int[] ErroresDuplicado = [2601, 2627];

    /// <summary>
    /// Mensaje para cada índice único. Estos índices respaldan reglas que la Aplicación ya comprueba; solo
    /// saltan si dos usuarios hacen lo mismo al mismo tiempo.
    /// </summary>
    private static readonly Dictionary<string, string> MensajesPorIndice = new()
    {
        ["IX_Empleados_Nif"] = "Ya existe un empleado con ese NIF.",
        ["IX_Pacientes_Nif"] = "Ya existe un paciente con ese NIF.",
        ["IX_Medicos_NumeroColegiado"] = "Ya existe un médico con ese número de colegiado.",
        ["IX_Consultas_MedicoHoraProgramada"] = "El médico ya tiene una consulta programada a esa hora.",
        ["IX_Sustituciones_SustitutoEnCurso"] = "El médico sustituto ya está realizando una sustitución.",
        ["IX_Sustituciones_SustituidoEnCurso"] = "El médico ya tiene una sustitución en curso.",
    };

    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Medico> Medicos => Set<Medico>();
    public DbSet<PersonalApoyo> PersonalApoyo => Set<PersonalApoyo>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<HorarioConsulta> HorariosConsulta => Set<HorarioConsulta>();
    public DbSet<Sustitucion> Sustituciones => Set<Sustitucion>();
    public DbSet<PeriodoVacaciones> PeriodosVacaciones => Set<PeriodoVacaciones>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    /// <summary>
    /// Guarda los cambios. Si la base de datos rechaza un dato duplicado, lo convierte en
    /// <see cref="ReglaNegocioException"/> para que el usuario reciba el mismo tipo de error que con las demás reglas.
    /// </summary>
    public async Task GuardarCambiosAsync()
    {
        try
        {
            await SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && ErroresDuplicado.Contains(sql.Number))
        {
            var mensaje = MensajesPorIndice
                .Where(par => sql.Message.Contains(par.Key))
                .Select(par => par.Value)
                .FirstOrDefault() ?? "Ya existe un registro con esos datos.";

            throw new ReglaNegocioException(mensaje);
        }
    }

    /// <summary>Aplica todas las clases de la carpeta Configurations (una por entidad).</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HealthNexusDbContext).Assembly);
}
