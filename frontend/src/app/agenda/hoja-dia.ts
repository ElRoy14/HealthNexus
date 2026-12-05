import { aMinutos, desdeMinutos, horaCorta, yaPaso } from '../core/fechas';
import { Consulta, DiaSemana, Horario } from '../core/modelos';

/**
 * Duración de cada hueco de la agenda. El Dominio no modela la duración de una consulta: dos citas solo
 * chocan si empiezan a la misma hora. La agenda ofrece huecos cada 15 minutos dentro del horario del médico.
 */
export const MINUTOS_POR_HUECO = 15;

/** Un renglón de la hoja: una hora con las consultas que empiezan a esa hora. */
export interface Renglon {
  hora: string;
  /** Hora en punto: se dibuja con una línea más marcada, como en una agenda de papel. */
  enPunto: boolean;
  consultas: Consulta[];
  /** Se puede agendar: es un hueco del horario, sin consulta programada y aún no ha pasado. */
  libre: boolean;
  pasado: boolean;
}

export type Bloque =
  | { tipo: 'franja'; inicio: string; fin: string; renglones: Renglon[] }
  | { tipo: 'pausa'; inicio: string; fin: string }
  /** Hora en que termina la última franja del día. */
  | { tipo: 'fin'; hora: string }
  /** Consultas que quedaron fuera del horario actual (por ejemplo, porque el horario cambió después). */
  | { tipo: 'fuera'; renglones: Renglon[] };

/**
 * Construye la hoja de un día: las franjas del horario de ese día, divididas en huecos, con las consultas
 * colocadas a su hora y las pausas entre franjas.
 */
export function construirHoja(
  horarios: Horario[],
  dia: DiaSemana,
  consultas: Consulta[],
  fechaIso: string,
): Bloque[] {
  const franjas = horarios
    .filter((h) => h.diaSemana === dia)
    .map((h) => ({ inicio: aMinutos(h.horaInicio), fin: aMinutos(h.horaFin) }))
    .sort((a, b) => a.inicio - b.inicio);

  const porHora = new Map<number, Consulta[]>();
  for (const consulta of consultas) {
    const minuto = aMinutos(horaCorta(consulta.fechaHora));
    porHora.set(minuto, [...(porHora.get(minuto) ?? []), consulta]);
  }

  const renglon = (minuto: number, esHueco: boolean): Renglon => {
    const hora = desdeMinutos(minuto);
    const deEsaHora = porHora.get(minuto) ?? [];
    const pasado = yaPaso(fechaIso, hora);
    return {
      hora,
      enPunto: minuto % 60 === 0,
      consultas: deEsaHora,
      libre: esHueco && !pasado && !deEsaHora.some((c) => c.estado === 'Programada'),
      pasado,
    };
  };

  const bloques: Bloque[] = [];
  const colocadas = new Set<number>();

  franjas.forEach((franja, i) => {
    if (i > 0 && franja.inicio > franjas[i - 1].fin) {
      bloques.push({ tipo: 'pausa', inicio: desdeMinutos(franjas[i - 1].fin), fin: desdeMinutos(franja.inicio) });
    }

    // Huecos regulares de la franja, más las consultas agendadas a una hora intermedia (09:07).
    const minutos = new Set<number>();
    for (let m = franja.inicio; m < franja.fin; m += MINUTOS_POR_HUECO) minutos.add(m);
    for (const m of porHora.keys()) if (m >= franja.inicio && m < franja.fin) minutos.add(m);

    const renglones = [...minutos]
      .sort((a, b) => a - b)
      .map((m) => {
        colocadas.add(m);
        return renglon(m, (m - franja.inicio) % MINUTOS_POR_HUECO === 0);
      });

    bloques.push({ tipo: 'franja', inicio: desdeMinutos(franja.inicio), fin: desdeMinutos(franja.fin), renglones });
  });

  if (franjas.length > 0) bloques.push({ tipo: 'fin', hora: desdeMinutos(franjas[franjas.length - 1].fin) });

  const fuera = [...porHora.keys()].filter((m) => !colocadas.has(m)).sort((a, b) => a - b);
  if (fuera.length > 0) bloques.push({ tipo: 'fuera', renglones: fuera.map((m) => renglon(m, false)) });

  return bloques;
}

/** Días de la semana en los que el médico pasa consulta. */
export function diasConConsulta(horarios: Horario[]): Set<DiaSemana> {
  return new Set(horarios.map((h) => h.diaSemana));
}
