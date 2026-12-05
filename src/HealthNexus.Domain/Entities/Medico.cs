using HealthNexus.Domain.Common;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Entities;

public class Medico : Empleado
{
    public string NumeroColegiado { get; set; } = string.Empty;
    public TipoMedico Tipo { get; set; }

    /// <summary>Horario de consulta; puede ser diferente cada día de la semana.</summary>
    public List<HorarioConsulta> Horarios { get; set; } = [];

    /// <summary>Sustituciones que este médico (sustituto) ha realizado. Nunca se borran.</summary>
    public List<Sustitucion> SustitucionesRealizadas { get; set; } = [];

    /// <summary>Veces que este médico (titular o interino) ha sido sustituido.</summary>
    public List<Sustitucion> SustitucionesRecibidas { get; set; } = [];

    /// <summary>Pacientes que tienen asignado a este médico.</summary>
    public List<Paciente> Pacientes { get; set; } = [];

    public List<Consulta> Consultas { get; set; } = [];

    /// <summary>
    /// Un sustituto está en activo si su última fecha de alta es posterior a su última fecha de baja
    /// (la baja es nula mientras la sustitución está en curso).
    /// </summary>
    public bool EstaRealizandoSustitucion =>
        Tipo == TipoMedico.Sustituto
        && SustitucionesRealizadas.Count > 0
        && SustitucionesRealizadas.Max(s => s.FechaAlta) > (SustitucionesRealizadas.Max(s => s.FechaBaja) ?? DateOnly.MinValue);

    public bool EstaSiendoSustituido => SustitucionesRecibidas.Any(s => s.EstaEnCurso);

    /// <summary>Solo los médicos titulares e interinos pueden ser sustituidos.</summary>
    public bool PuedeSerSustituido => Tipo is TipoMedico.Titular or TipoMedico.Interino;

    /// <summary>Da de alta una sustitución en la que este médico (sustituto) cubre a <paramref name="sustituido"/>.</summary>
    public Sustitucion IniciarSustitucion(Medico sustituido, DateOnly fechaAlta)
    {
        if (Tipo != TipoMedico.Sustituto)
            throw new ReglaNegocioException("Solo un médico sustituto puede realizar sustituciones.");
        if (!sustituido.PuedeSerSustituido)
            throw new ReglaNegocioException("Solo se puede sustituir a un médico titular o interino.");
        if (EstaRealizandoSustitucion)
            throw new ReglaNegocioException($"{Nombre} ya está realizando una sustitución.");
        if (sustituido.EstaSiendoSustituido)
            throw new ReglaNegocioException($"{sustituido.Nombre} ya tiene una sustitución en curso.");

        var ultimaBaja = SustitucionesRealizadas.Max(s => s.FechaBaja);
        if (ultimaBaja is not null && fechaAlta <= ultimaBaja)
            throw new ReglaNegocioException($"La fecha de alta debe ser posterior a la última baja ({ultimaBaja:dd/MM/yyyy}).");

        var sustitucion = new Sustitucion
        {
            MedicoSustituto = this,
            MedicoSustituido = sustituido,
            FechaAlta = fechaAlta
        };
        SustitucionesRealizadas.Add(sustitucion);
        sustituido.SustitucionesRecibidas.Add(sustitucion);
        return sustitucion;
    }

    /// <summary>Reemplaza el horario semanal. No se permiten franjas vacías ni solapadas en un mismo día.</summary>
    public void DefinirHorario(IEnumerable<HorarioConsulta> franjas)
    {
        var nuevas = franjas.ToList();

        if (nuevas.Any(f => f.HoraInicio >= f.HoraFin))
            throw new ReglaNegocioException("La hora de inicio de cada franja debe ser anterior a la hora de fin.");

        foreach (var dia in nuevas.GroupBy(f => f.DiaSemana))
        {
            var ordenadas = dia.OrderBy(f => f.HoraInicio).ToList();
            for (var i = 1; i < ordenadas.Count; i++)
                if (ordenadas[i].HoraInicio < ordenadas[i - 1].HoraFin)
                    throw new ReglaNegocioException($"Hay franjas solapadas el {Dias.Nombre(dia.Key)}.");
        }

        Horarios.Clear();
        Horarios.AddRange(nuevas);
    }

    /// <summary>Indica si <paramref name="fechaHora"/> cae dentro de alguna franja de su horario de consulta.</summary>
    public bool PasaConsultaEn(DateTime fechaHora)
    {
        var hora = TimeOnly.FromDateTime(fechaHora);
        return Horarios.Any(h => h.DiaSemana == fechaHora.DayOfWeek && hora >= h.HoraInicio && hora < h.HoraFin);
    }
}
