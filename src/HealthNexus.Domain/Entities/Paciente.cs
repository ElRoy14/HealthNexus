namespace HealthNexus.Domain.Entities;

public class Paciente : Persona
{
    /// <summary>Médico que le corresponde al paciente (su médico asignado).</summary>
    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }

    /// <summary>
    /// Historial médico. Cada consulta guarda su propio diagnóstico y puede ser con cualquier médico,
    /// no solo con el asignado.
    /// </summary>
    public List<Consulta> Consultas { get; set; } = [];
}
