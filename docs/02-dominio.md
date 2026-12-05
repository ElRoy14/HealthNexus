# 2. Capa de Dominio (`HealthNexus.Domain`)

Es el núcleo del sistema: describe **qué es** un médico, un empleado, un paciente, una sustitución, unas vacaciones
o una consulta, y **qué reglas** deben cumplirse. No depende de ningún otro proyecto ni paquete.

## Modelo de clases

```mermaid
classDiagram
    class EntidadBase { int Id }
    class Persona {
        <<abstract>>
        Nombre, Direccion, Telefono
        CodigoPostal, Nif, NumeroSeguridadSocial
    }
    class Empleado {
        <<abstract>>
        Municipio, Provincia
        DateOnly FechaIngreso
        decimal Salario
        SolicitarVacaciones()
    }
    class Medico {
        NumeroColegiado
        TipoMedico Tipo
        EstaRealizandoSustitucion
        IniciarSustitucion()
        DefinirHorario()
        PasaConsultaEn()
    }
    class PersonalApoyo { TipoPersonalApoyo Tipo }
    class Paciente { int MedicoId }
    class HorarioConsulta { DiaSemana, HoraInicio, HoraFin }
    class Sustitucion {
        MedicoSustitutoId, MedicoSustituidoId
        FechaAlta, FechaBaja?
        Finalizar()
    }
    class PeriodoVacaciones {
        FechaSolicitud, FechaInicio, FechaFin
        EstadoVacaciones Estado
        Aprobar() Rechazar() RegistrarDisfrute()
    }
    class Consulta {
        FechaHora, Motivo
        Diagnostico?, Observaciones?
        EstadoConsulta Estado
        Agendar() RegistrarAtencion() Cancelar()
    }

    EntidadBase <|-- Persona
    Persona <|-- Empleado
    Persona <|-- Paciente
    Empleado <|-- Medico
    Empleado <|-- PersonalApoyo
    Empleado "1" --> "*" PeriodoVacaciones : Vacaciones
    Medico "1" --> "*" HorarioConsulta : Horarios
    Medico "1" --> "*" Sustitucion : realiza / recibe
    Medico "1" --> "*" Paciente : le corresponden
    Paciente "1" --> "*" Consulta : historial
    Medico "1" --> "*" Consulta : agenda
```

## Por qué esta jerarquía

| Clase | Justificación |
|---|---|
| `Persona` | Datos que comparten todos (enunciado): nombre, dirección, teléfono, código postal, NIF y nº de seguridad social. El NSS se deja aquí porque el enunciado también lo pide para los pacientes (es su número de afiliación). |
| `Empleado` | **Todo el que trabaja en el centro, incluido el médico.** Agrega lo que diferencia a un trabajador: municipio, provincia, `FechaIngreso`, `Salario` y su historial de vacaciones. Antes existían `Trabajador` y `Empleado` a la vez; se unificaron porque el médico también es un empleado. |
| `Medico` | Un empleado con nº de colegiado, tipo (titular / interino / sustituto), horario de consulta y sustituciones. |
| `PersonalApoyo` | "El resto de empleados": ATS, ATS de zona, auxiliares de enfermería, celadores y administrativos (`TipoPersonalApoyo`). |
| `Paciente` | Una persona con un médico asignado ("médico que le corresponde") y un historial de consultas. |

`Poblacion` se renombró a **`Municipio`**: en el enunciado (español de España) "población" significa la localidad
donde vive la persona, no una cantidad de habitantes.

## Reglas de negocio

Todas las reglas viven en las entidades. Si se incumplen se lanza `ReglaNegocioException` con un mensaje en español.

### Sustituciones — [Medico.cs](../src/HealthNexus.Domain/Entities/Medico.cs), [Sustitucion.cs](../src/HealthNexus.Domain/Entities/Sustitucion.cs)

| Regla | Dónde |
|---|---|
| Solo un médico **sustituto** puede sustituir. | `Medico.IniciarSustitucion` |
| Solo se sustituye a un médico **titular o interino** (un titular no sustituye a un interino, ni al revés). | `Medico.PuedeSerSustituido` |
| Un sustituto hace una sustitución a la vez, y un titular/interino tiene como máximo un sustituto a la vez. | `IniciarSustitucion` |
| Cada sustitución guarda **quién sustituye a quién** y entre qué fechas. No se borra: al terminar recibe `FechaBaja`. | `Sustitucion` |
| Un sustituto **está activo** si su última fecha de alta es posterior a su última fecha de baja (baja nula = en curso). | `Medico.EstaRealizandoSustitucion` |
| Una nueva alta debe ser posterior a la última baja; la baja no puede ser anterior al alta. | `IniciarSustitucion`, `Sustitucion.Finalizar` |

### Vacaciones — [Empleado.cs](../src/HealthNexus.Domain/Entities/Empleado.cs), [PeriodoVacaciones.cs](../src/HealthNexus.Domain/Entities/PeriodoVacaciones.cs)

Aplican a **todo el personal** (están en `Empleado`, no en `Medico`).

```mermaid
stateDiagram-v2
    [*] --> Solicitadas : Empleado.SolicitarVacaciones()
    Solicitadas --> Planificadas : Aprobar()
    Solicitadas --> Rechazadas : Rechazar()
    Planificadas --> Disfrutadas : RegistrarDisfrute() (cuando ya terminaron)
```

| Regla | Dónde |
|---|---|
| Se necesita **1 año de antigüedad** (`FechaIngreso + 1 año`) para disfrutar vacaciones. | `Empleado.FechaDerechoVacaciones` |
| Fin ≥ inicio, y no se solicitan fechas pasadas. | `SolicitarVacaciones` |
| No se pueden solapar con otras vacaciones del empleado (salvo las rechazadas). | `SolicitarVacaciones` |
| Solo se marcan como disfrutadas unas vacaciones planificadas cuya fecha de fin ya pasó. | `RegistrarDisfrute` |
| Cada período se imputa al año de su fecha de inicio (`Anio`) y cuenta sus días (`Dias`), para el historial anual. | `PeriodoVacaciones` |

### Horario y consultas — [Medico.cs](../src/HealthNexus.Domain/Entities/Medico.cs), [Consulta.cs](../src/HealthNexus.Domain/Entities/Consulta.cs)

| Regla | Dónde |
|---|---|
| El horario puede ser distinto cada día; cada franja tiene inicio < fin y no se solapa con otra del mismo día. | `Medico.DefinirHorario` |
| Una consulta solo se agenda en fecha futura y **dentro del horario** del médico (inicio incluido, fin excluido). | `Consulta.Agendar`, `Medico.PasaConsultaEn` |
| Un médico sustituto solo recibe consultas mientras está realizando una sustitución. | `Consulta.Agendar` |
| El paciente puede consultarse con **cualquier médico**, no solo con el asignado. | `Consulta` tiene su propio `MedicoId` |
| El **diagnóstico se registra en la consulta** (no en el paciente), cuando la hora de la consulta ya llegó. Así se forma el historial médico. | `Consulta.RegistrarAtencion` |
| Solo se atienden o cancelan consultas en estado `Programada`. | `RegistrarAtencion`, `Cancelar` |

## Enums

| Enum | Valores |
|---|---|
| `TipoMedico` | Titular, Interino, Sustituto |
| `TipoPersonalApoyo` | Ats, AtsDeZona, AuxiliarDeEnfermeria, Celador, Administrativo |
| `EstadoVacaciones` | Solicitadas, Planificadas, Disfrutadas, Rechazadas |
| `EstadoConsulta` | Programada, Realizada, Cancelada |

Siguiente: [3. Capa de Aplicación](03-aplicacion.md)
