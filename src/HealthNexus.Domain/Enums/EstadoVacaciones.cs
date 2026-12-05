namespace HealthNexus.Domain.Enums;

/// <summary>
/// Ciclo de vida de un período de vacaciones:
/// Solicitadas → Planificadas (aprobada) → Disfrutadas, o Solicitadas → Rechazadas.
/// </summary>
public enum EstadoVacaciones
{
    Solicitadas = 1,
    Planificadas = 2,
    Disfrutadas = 3,
    Rechazadas = 4
}
