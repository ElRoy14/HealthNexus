import { EstadoConsulta, EstadoVacaciones, TipoMedico, TipoPersonalApoyo } from './modelos';

/** Nombre para mostrar de cada valor que la API envía como texto técnico. */

export const TIPOS_MEDICO: readonly { valor: TipoMedico; nombre: string }[] = [
  { valor: 'Titular', nombre: 'Titular' },
  { valor: 'Interino', nombre: 'Interino' },
  { valor: 'Sustituto', nombre: 'Sustituto' },
];

export const TIPOS_PERSONAL: readonly { valor: TipoPersonalApoyo; nombre: string }[] = [
  { valor: 'Ats', nombre: 'ATS' },
  { valor: 'AtsDeZona', nombre: 'ATS de zona' },
  { valor: 'AuxiliarDeEnfermeria', nombre: 'Auxiliar de enfermería' },
  { valor: 'Celador', nombre: 'Celador' },
  { valor: 'Administrativo', nombre: 'Administrativo' },
];

export function nombreTipoPersonal(tipo: TipoPersonalApoyo): string {
  return TIPOS_PERSONAL.find((t) => t.valor === tipo)?.nombre ?? tipo;
}

/** Tono del sello: el color que comunica si algo está pendiente, resuelto o descartado. */
export type Tono = 'pendiente' | 'vigente' | 'hecho' | 'anulado';

export const SELLO_CONSULTA: Record<EstadoConsulta, { texto: string; tono: Tono }> = {
  Programada: { texto: 'Programada', tono: 'vigente' },
  Realizada: { texto: 'Atendida', tono: 'hecho' },
  Cancelada: { texto: 'Cancelada', tono: 'anulado' },
};

export const SELLO_VACACIONES: Record<EstadoVacaciones, { texto: string; tono: Tono }> = {
  Solicitadas: { texto: 'Pendiente', tono: 'pendiente' },
  Planificadas: { texto: 'Aprobadas', tono: 'vigente' },
  Disfrutadas: { texto: 'Disfrutadas', tono: 'hecho' },
  Rechazadas: { texto: 'Rechazadas', tono: 'anulado' },
};
