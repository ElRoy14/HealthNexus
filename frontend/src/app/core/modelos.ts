/**
 * Tipos de los datos que envía y devuelve la API (los DTOs de HealthNexus.Application).
 * Fechas: 'yyyy-MM-dd'. Horas: 'HH:mm:ss'. Fecha y hora de una consulta: 'yyyy-MM-ddTHH:mm:ss', hora local.
 */

export type TipoMedico = 'Titular' | 'Interino' | 'Sustituto';
export type TipoPersonalApoyo = 'Ats' | 'AtsDeZona' | 'AuxiliarDeEnfermeria' | 'Celador' | 'Administrativo';
export type EstadoConsulta = 'Programada' | 'Realizada' | 'Cancelada';
export type EstadoVacaciones = 'Solicitadas' | 'Planificadas' | 'Disfrutadas' | 'Rechazadas';
export type DiaSemana = 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday' | 'Sunday';

/** Datos personales comunes a empleados y pacientes. */
export interface DatosPersona {
  nombre: string;
  direccion: string;
  telefono: string;
  codigoPostal: string;
  nif: string;
  numeroSeguridadSocial: string;
}

/** Datos comunes a todo el personal (médicos y personal de apoyo). */
export interface DatosEmpleado extends DatosPersona {
  municipio: string;
  provincia: string;
  fechaIngreso: string;
  salario: number;
}

export interface Horario {
  diaSemana: DiaSemana;
  horaInicio: string;
  horaFin: string;
}

export interface MedicoRequest extends DatosEmpleado {
  numeroColegiado: string;
  tipo: TipoMedico;
}

export interface Medico extends MedicoRequest {
  id: number;
  estaRealizandoSustitucion: boolean;
  horarios: Horario[];
}

export interface PersonalApoyoRequest extends DatosEmpleado {
  tipo: TipoPersonalApoyo;
}

export interface PersonalApoyo extends PersonalApoyoRequest {
  id: number;
}

export interface PacienteRequest extends DatosPersona {
  medicoId: number;
}

export interface Paciente extends PacienteRequest {
  id: number;
  medicoNombre: string;
}

export interface AgendarConsultaRequest {
  pacienteId: number;
  medicoId: number;
  fechaHora: string;
  motivo: string;
}

export interface RegistrarAtencionRequest {
  diagnostico: string;
  observaciones: string | null;
}

export interface Consulta {
  id: number;
  pacienteId: number;
  pacienteNombre: string;
  medicoId: number;
  medicoNombre: string;
  fechaHora: string;
  motivo: string;
  diagnostico: string | null;
  observaciones: string | null;
  estado: EstadoConsulta;
}

export interface IniciarSustitucionRequest {
  medicoSustitutoId: number;
  medicoSustituidoId: number;
  fechaAlta: string;
}

export interface Sustitucion {
  id: number;
  medicoSustitutoId: number;
  medicoSustitutoNombre: string;
  medicoSustituidoId: number;
  medicoSustituidoNombre: string;
  fechaAlta: string;
  fechaBaja: string | null;
  estaEnCurso: boolean;
}

export interface SolicitarVacacionesRequest {
  empleadoId: number;
  fechaInicio: string;
  fechaFin: string;
}

export interface PeriodoVacaciones {
  id: number;
  empleadoId: number;
  empleadoNombre: string;
  fechaSolicitud: string;
  fechaInicio: string;
  fechaFin: string;
  dias: number;
  estado: EstadoVacaciones;
}

export interface VacacionesAnio {
  anio: number;
  diasDisfrutados: number;
  diasPlanificados: number;
  periodos: PeriodoVacaciones[];
}

/** Longitud máxima de cada texto: las mismas que HealthNexus.Domain/Common/Longitudes.cs. */
export const LONGITUDES = {
  nombre: 150,
  direccion: 200,
  telefono: 20,
  codigoPostal: 10,
  nif: 15,
  numeroSeguridadSocial: 20,
  municipio: 100,
  provincia: 100,
  numeroColegiado: 20,
  motivo: 500,
  diagnostico: 2000,
  observaciones: 2000,
} as const;
