# 7. Observaciones del segundo parcial y cómo se atendieron

Revisión del 7 de noviembre de 2026 (IDS-334, prof. Delby Acosta).

| # | Observación | Cómo se resolvió | Dónde |
|---|---|---|---|
| 1 | `Poblacion` no tiene sentido | Renombrado a `Municipio` (localidad de residencia). | `Empleado` |
| 2 | Falta `FechaIngreso` | Agregada. Sin 1 año de antigüedad no se pueden tomar vacaciones. | `Empleado.FechaDerechoVacaciones` |
| 3 | Faltan `Salario` y datos propios del trabajador | Agregados `Salario` y `FechaIngreso` en `Empleado`. | `Empleado` |
| 4 | Deducir requisitos no explícitos | Se dedujeron: antigüedad para vacaciones, solicitud y aprobación, historial anual, consultas con diagnóstico, no solapar vacaciones ni consultas, sustituto activo para atender. | Ver [Dominio](02-dominio.md) |
| 5 | ¿Dónde va `NumeroSeguridadSocial`? | Se mantiene en `Persona`: el enunciado también lo pide para los pacientes (su número de afiliación). | `Persona` |
| 6 | Diferencia entre `Empleado` y `Trabajador` | Se unificaron. `Empleado` es todo el personal (el médico también es empleado); el personal no médico es `PersonalApoyo`. | `Empleado`, `PersonalApoyo` |
| 7 | Vacaciones para todo el personal; sustitución solo para médicos | Vacaciones en `Empleado`; sustituciones en `Medico`. | `Empleado.Vacaciones`, `Medico.IniciarSustitucion` |
| 8 | Reglas de sustitución por tipo | Solo un sustituto sustituye, y solo a un titular o interino. | `Medico.IniciarSustitucion` |
| 9 | Registrar quién sustituye a quién | `Sustitucion` tiene `MedicoSustitutoId` y `MedicoSustituidoId`, con fechas de alta y baja. | `Sustitucion` |
| 10 | Historial de sustituciones | Nunca se borran; se cierran con `FechaBaja`. `SustitucionService.ListarAsync` devuelve el historial. | `SustitucionService` |
| 11 | Solicitud de vacaciones | Nuevo flujo Solicitadas → Planificadas / Rechazadas → Disfrutadas. | `EstadoVacaciones`, `VacacionesService` |
| 12 | Historial de vacaciones por empleado | `VacacionesService.HistorialAsync` agrupa por año con días disfrutados y planificados. | `VacacionesService` |
| 13 | Entidad `Consulta` | Creada. El paciente agenda con un médico dentro de su horario. | `Consulta.Agendar` |
| 14 | Paciente atendido por varios médicos | Se conserva el médico asignado (`Paciente.MedicoId`), pero cada consulta tiene su propio médico. | `Consulta.MedicoId` |
| 15 | Diagnóstico en la consulta | `Consulta.Diagnostico` y `Observaciones`; el historial médico es la lista de consultas del paciente. | `Consulta.RegistrarAtencion`, `ConsultaService.HistorialPacienteAsync` |
| 16 | El cliente no siempre sabe lo que quiere | Aplicado en los puntos 2, 4, 11, 12, 13 y 15. | — |

## Aspectos validados que se conservaron

- `EntidadBase` con `Id` como base de todas las entidades.
- `HorarioConsulta` relacionado al médico por `MedicoId`, con día de la semana, hora de inicio y hora de fin.
- Sustituto activo si su última fecha de alta es mayor que su última fecha de baja, con la baja nula mientras está en curso.
- Estados de vacaciones planificada y disfrutada (se agregaron *solicitadas* y *rechazadas* por la observación 11).
- Angular para la capa de presentación (ver [Frontend](06-frontend.md)).

## Simplificaciones conscientes (posibles mejoras)

- **Duración de la consulta**: solo se impide que dos consultas del mismo médico empiecen a la misma hora; no se
  modela una duración fija por cita.
- **Días de vacaciones por año**: se exige el año de antigüedad, pero no se limita cuántos días corresponden por año.
- **Sustituto activo**: se comprueba su estado actual al agendar, no si la sustitución cubrirá la fecha futura de la consulta.
- **Aprobación de vacaciones**: no hay usuarios ni roles todavía, así que no se registra quién aprueba.
