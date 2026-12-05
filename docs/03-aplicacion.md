# 3. Capa de Aplicación (`HealthNexus.Application`)

Contiene los **casos de uso**: lo que un usuario del sistema puede hacer, como registrar un médico, solicitar
vacaciones o agendar una consulta. Cada servicio sigue siempre los mismos pasos:

1. **Recibe** un DTO con los datos.
2. **Busca** las entidades necesarias a través de las interfaces de repositorio.
3. **Le pide al Dominio** que aplique la regla (por ejemplo `medico.IniciarSustitucion(...)`).
4. **Guarda** con `IUnitOfWork.GuardarCambiosAsync()`.
5. **Devuelve** un DTO de respuesta.

No sabe nada de bases de datos ni de HTTP.

## Las tres piezas de cada módulo

Cada carpeta (`Medicos/`, `Pacientes/`, `Vacaciones/`…) tiene la misma forma:

| Pieza | Ejemplo | Qué es |
|---|---|---|
| Request | `MedicoRequest` | Datos que **entran** (lo que enviará el formulario de Angular). |
| Response | `MedicoResponse` | Datos que **salen**. Tiene un método `Desde(entidad)` que convierte la entidad en DTO. |
| Service | `MedicoService` | Los casos de uso del módulo. |

Las entidades del Dominio nunca salen de esta capa: hacia afuera solo viajan DTOs.

### Validación del formato en los Request

Los Request declaran con atributos estándar de .NET (`System.ComponentModel.DataAnnotations`) qué formato
deben tener los datos. Esos atributos no dependen de ningún framework web:

```csharp
public record PacienteRequest(
    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Nombre, ErrorMessage = MensajesValidacion.Longitud)]
    string Nombre,
    ...
```

| Atributo | Comprueba |
|---|---|
| `[Required]` | Texto obligatorio, no vacío |
| `[StringLength]` | Longitud máxima: la misma que la columna de la base de datos (`Domain/Common/Longitudes.cs`) |
| `[Range]` | `Salario` ≥ 0 |
| `[EnumDataType]` | El tipo de médico, de personal o el día de la semana es un valor existente |

La WebApi los comprueba antes de llamar al servicio y responde **400** con los errores campo por campo
(mensajes en español de `Common/MensajesValidacion.cs`). Las reglas de negocio no van aquí: siguen en el
Dominio y en los servicios.

## Interfaces — carpeta `Interfaces/`

La Aplicación declara **qué** necesita de la base de datos, sin decir **cómo** se hace. La capa de Infraestructura
las implementa ([ver Infraestructura](04-infraestructura.md)).

| Interfaz | Métodos |
|---|---|
| [`IUnitOfWork`](../src/HealthNexus.Application/Interfaces/IUnitOfWork.cs) | `GuardarCambiosAsync()`: guarda de una vez todo lo modificado. |
| [`IEmpleadoRepository`](../src/HealthNexus.Application/Interfaces/IEmpleadoRepository.cs) | `ObtenerConVacacionesAsync`, `ObtenerVacacionesAsync`, `ListarVacacionesAsync(estado)`, `NifEnUsoAsync`: lo común a todos los empleados. |
| [`IMedicoRepository`](../src/HealthNexus.Application/Interfaces/IMedicoRepository.cs) | `ObtenerAsync`, `ListarAsync(tipo)`, `NumeroColegiadoEnUsoAsync`, `Agregar` |
| [`IPersonalApoyoRepository`](../src/HealthNexus.Application/Interfaces/IPersonalApoyoRepository.cs) | `ObtenerAsync`, `ListarAsync(tipo)`, `Agregar` |
| [`IPacienteRepository`](../src/HealthNexus.Application/Interfaces/IPacienteRepository.cs) | `ObtenerAsync`, `ListarAsync(medicoId)`, `NifEnUsoAsync`, `Agregar` |
| [`ISustitucionRepository`](../src/HealthNexus.Application/Interfaces/ISustitucionRepository.cs) | `ObtenerAsync`, `ListarAsync(medicoId, soloEnCurso)` |
| [`IConsultaRepository`](../src/HealthNexus.Application/Interfaces/IConsultaRepository.cs) | `ObtenerAsync`, `ExisteProgramadaAsync`, `ListarPorPacienteAsync`, `ListarPorMedicoAsync`, `Agregar` |

Los servicios reciben estas interfaces en su constructor (**inyección de dependencias**), nunca clases concretas:

```csharp
public MedicoService(IMedicoRepository medicos, IEmpleadoRepository empleados, IUnitOfWork unitOfWork)
```

¿Por qué `ISustitucionRepository` no tiene `Agregar`? Porque una sustitución se crea con
`medico.IniciarSustitucion(...)` y se guarda junto con el médico. Lo mismo pasa con las vacaciones
(`empleado.SolicitarVacaciones(...)`).

## Casos de uso

| Servicio | Métodos | Reglas que se comprueban aquí |
|---|---|---|
| [`MedicoService`](../src/HealthNexus.Application/Medicos/MedicoService.cs) | `ListarAsync`, `ObtenerAsync`, `RegistrarAsync`, `ActualizarAsync`, `DefinirHorarioAsync` | NIF y nº de colegiado únicos; no cambiar el tipo de un médico con una sustitución en curso. |
| [`PersonalApoyoService`](../src/HealthNexus.Application/PersonalDeApoyo/PersonalApoyoService.cs) | `ListarAsync`, `ObtenerAsync`, `RegistrarAsync`, `ActualizarAsync` | NIF único entre empleados. |
| [`PacienteService`](../src/HealthNexus.Application/Pacientes/PacienteService.cs) | `ListarAsync`, `ObtenerAsync`, `RegistrarAsync`, `ActualizarAsync` | NIF único entre pacientes; el médico asignado debe existir. |
| [`SustitucionService`](../src/HealthNexus.Application/Sustituciones/SustitucionService.cs) | `IniciarAsync`, `FinalizarAsync`, `ListarAsync` | Las reglas por tipo de médico las aplica el Dominio. |
| [`VacacionesService`](../src/HealthNexus.Application/Vacaciones/VacacionesService.cs) | `ListarAsync(estado)`, `SolicitarAsync`, `AprobarAsync`, `RechazarAsync`, `RegistrarDisfruteAsync`, `HistorialAsync` | El historial se agrupa por año (días disfrutados y planificados). `ListarAsync(Solicitadas)` es la bandeja de solicitudes por aprobar. |
| [`ConsultaService`](../src/HealthNexus.Application/Consultas/ConsultaService.cs) | `AgendarAsync`, `RegistrarAtencionAsync`, `CancelarAsync`, `HistorialPacienteAsync`, `AgendaMedicoAsync` | El médico no puede tener dos consultas a la misma hora. |

**Qué valida la Aplicación y qué valida el Dominio.** La Aplicación comprueba lo que necesita consultar la base de
datos: si un NIF ya existe, si el médico ya tiene una consulta a esa hora o si un Id no existe. El Dominio comprueba
todo lo que se puede decidir con los datos de la propia entidad: tipos de médico, antigüedad, horario, fechas.

No hay operaciones de borrado: el enunciado pide conservar el historial (los sustitutos "no desaparecen"), y el
historial médico y el de vacaciones tampoco deben perderse.

## Registro — [DependencyInjection.cs](../src/HealthNexus.Application/DependencyInjection.cs)

`AddApplication()` registra los seis servicios. Las interfaces las registra `AddInfrastructure()`. En el
`Program.cs` de la WebApi:

```csharp
builder.Services.AddApplication().AddInfrastructure(builder.Configuration);
```

Siguiente: [4. Capa de Infraestructura](04-infraestructura.md)
