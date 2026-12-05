using HealthNexus.Domain.Common;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Entities;

/// <summary>Cita de un paciente con un médico, dentro del horario de consulta de ese médico.</summary>
public class Consulta : EntidadBase
{
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }

    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }

    public DateTime FechaHora { get; set; }

    /// <summary>Motivo por el que el paciente pide la consulta.</summary>
    public string Motivo { get; set; } = string.Empty;

    /// <summary>Lo que el médico determinó en la consulta. Se registra al atender al paciente.</summary>
    public string? Diagnostico { get; set; }
    public string? Observaciones { get; set; }

    public EstadoConsulta Estado { get; set; }

    /// <summary>
    /// Crea una consulta validando que la fecha es futura, que el médico pasa consulta a esa hora
    /// y que, si es sustituto, está realizando una sustitución.
    /// </summary>
    public static Consulta Agendar(Paciente paciente, Medico medico, DateTime fechaHora, string motivo, DateTime ahora)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaNegocioException("El motivo de la consulta es obligatorio.");
        if (fechaHora <= ahora)
            throw new ReglaNegocioException("La consulta debe agendarse en una fecha y hora futuras.");
        if (medico.Tipo == TipoMedico.Sustituto && !medico.EstaRealizandoSustitucion)
            throw new ReglaNegocioException($"{medico.Nombre} no está realizando ninguna sustitución actualmente.");
        if (!medico.PasaConsultaEn(fechaHora))
            throw new ReglaNegocioException(
                $"{medico.Nombre} no pasa consulta el {Dias.Nombre(fechaHora.DayOfWeek)} {fechaHora:dd/MM/yyyy} a las {fechaHora:HH:mm}.");

        return new Consulta
        {
            Paciente = paciente,
            PacienteId = paciente.Id,
            Medico = medico,
            MedicoId = medico.Id,
            FechaHora = fechaHora,
            Motivo = motivo.Trim(),
            Estado = EstadoConsulta.Programada
        };
    }

    /// <summary>Registra el diagnóstico de la consulta y la marca como realizada.</summary>
    public void RegistrarAtencion(string diagnostico, string? observaciones, DateTime ahora)
    {
        if (Estado != EstadoConsulta.Programada)
            throw new ReglaNegocioException($"Solo se puede atender una consulta programada; está {Estado}.");
        if (FechaHora > ahora)
            throw new ReglaNegocioException("No se puede registrar la atención de una consulta que aún no ha llegado.");
        if (string.IsNullOrWhiteSpace(diagnostico))
            throw new ReglaNegocioException("El diagnóstico es obligatorio.");

        Diagnostico = diagnostico.Trim();
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        Estado = EstadoConsulta.Realizada;
    }

    public void Cancelar()
    {
        if (Estado != EstadoConsulta.Programada)
            throw new ReglaNegocioException($"Solo se puede cancelar una consulta programada; está {Estado}.");
        Estado = EstadoConsulta.Cancelada;
    }
}
