using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Entities;

/// <summary>Empleados que no son médicos: ATS, ATS de zona, auxiliares de enfermería, celadores y administrativos.</summary>
public class PersonalApoyo : Empleado
{
    public TipoPersonalApoyo Tipo { get; set; }
}
