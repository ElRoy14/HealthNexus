import { DiaSemana } from './modelos';

/**
 * Utilidades de fechas. Las fechas viajan como texto ('2026-12-07', '09:30:00') y se tratan como hora local
 * del centro, sin zonas horarias: así nunca se desplaza una cita por la conversión a UTC.
 */

/** Días en el orden de una semana española (lunes primero), con su nombre para mostrar. */
export const DIAS_SEMANA: readonly { valor: DiaSemana; nombre: string; corto: string }[] = [
  { valor: 'Monday', nombre: 'Lunes', corto: 'L' },
  { valor: 'Tuesday', nombre: 'Martes', corto: 'M' },
  { valor: 'Wednesday', nombre: 'Miércoles', corto: 'X' },
  { valor: 'Thursday', nombre: 'Jueves', corto: 'J' },
  { valor: 'Friday', nombre: 'Viernes', corto: 'V' },
  { valor: 'Saturday', nombre: 'Sábado', corto: 'S' },
  { valor: 'Sunday', nombre: 'Domingo', corto: 'D' },
];

const DIA_POR_INDICE: DiaSemana[] = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];

const dos = (n: number) => String(n).padStart(2, '0');

/** 'yyyy-MM-dd' de una fecha local. */
export function aIso(fecha: Date): string {
  return `${fecha.getFullYear()}-${dos(fecha.getMonth() + 1)}-${dos(fecha.getDate())}`;
}

/** Fecha local a partir de 'yyyy-MM-dd' (a medianoche). */
export function desdeIso(iso: string): Date {
  const [anio, mes, dia] = iso.split('-').map(Number);
  return new Date(anio, mes - 1, dia);
}

export function hoyIso(): string {
  return aIso(new Date());
}

export function sumarDias(iso: string, dias: number): string {
  const fecha = desdeIso(iso);
  fecha.setDate(fecha.getDate() + dias);
  return aIso(fecha);
}

export function diaSemanaDe(iso: string): DiaSemana {
  return DIA_POR_INDICE[desdeIso(iso).getDay()];
}

export function nombreDia(dia: DiaSemana): string {
  return DIAS_SEMANA.find((d) => d.valor === dia)?.nombre ?? dia;
}

/** "lunes, 7 de diciembre de 2026". */
export function fechaLarga(iso: string): string {
  return new Intl.DateTimeFormat('es', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' })
    .format(desdeIso(iso));
}

/** "07/12/2026". */
export function fechaCorta(iso: string | null): string {
  if (!iso) return '';
  const [anio, mes, dia] = iso.slice(0, 10).split('-');
  return `${dia}/${mes}/${anio}`;
}

/** '09:30:00' o '2026-12-07T09:30:00' → '09:30'. */
export function horaCorta(valor: string): string {
  const hora = valor.includes('T') ? valor.split('T')[1] : valor;
  return hora.slice(0, 5);
}

/** '09:30' → minutos desde medianoche (570). */
export function aMinutos(hora: string): number {
  const [h, m] = hora.split(':').map(Number);
  return h * 60 + m;
}

/** 570 → '09:30'. */
export function desdeMinutos(minutos: number): string {
  return `${dos(Math.floor(minutos / 60))}:${dos(minutos % 60)}`;
}

/** '2026-12-07' + '09:30' → '2026-12-07T09:30:00', el formato que espera la API para una consulta. */
export function fechaHora(fechaIso: string, hora: string): string {
  return `${fechaIso}T${hora.slice(0, 5)}:00`;
}

/** Indica si la fecha y hora local ya pasó. */
export function yaPaso(fechaIso: string, hora: string): boolean {
  const [h, m] = hora.split(':').map(Number);
  const momento = desdeIso(fechaIso);
  momento.setHours(h, m, 0, 0);
  return momento.getTime() <= Date.now();
}
