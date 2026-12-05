import { Consulta, Horario } from '../core/modelos';
import { Bloque, construirHoja } from './hoja-dia';

/** Un lunes lejano en el futuro: ningún hueco ha pasado todavía. */
const LUNES = '2099-01-05';

const horarioPartido: Horario[] = [
  { diaSemana: 'Monday', horaInicio: '16:00:00', horaFin: '17:00:00' },
  { diaSemana: 'Monday', horaInicio: '09:00:00', horaFin: '10:00:00' },
  { diaSemana: 'Tuesday', horaInicio: '08:00:00', horaFin: '14:00:00' },
];

function consulta(hora: string, estado: Consulta['estado'] = 'Programada', id = 1): Consulta {
  return {
    id, pacienteId: 1, pacienteNombre: 'Ana', medicoId: 1, medicoNombre: 'Dr. Ruiz',
    fechaHora: `${LUNES}T${hora}:00`, motivo: 'Revisión', diagnostico: null, observaciones: null, estado,
  };
}

const franjas = (bloques: Bloque[]) => bloques.filter((b) => b.tipo === 'franja');

describe('construirHoja', () => {
  it('ordena las franjas del día, las divide en huecos de 15 minutos y marca la pausa y el fin', () => {
    const bloques = construirHoja(horarioPartido, 'Monday', [], LUNES);

    expect(bloques.map((b) => b.tipo)).toEqual(['franja', 'pausa', 'franja', 'fin']);
    const [manana] = franjas(bloques);
    expect(manana.renglones.map((r) => r.hora)).toEqual(['09:00', '09:15', '09:30', '09:45']);
    expect(manana.renglones.every((r) => r.libre)).toBe(true);
    expect(bloques[1]).toEqual({ tipo: 'pausa', inicio: '10:00', fin: '16:00' });
    expect(bloques[3]).toEqual({ tipo: 'fin', hora: '17:00' });
  });

  it('no devuelve nada si el médico no pasa consulta ese día', () => {
    expect(construirHoja(horarioPartido, 'Sunday', [], LUNES)).toEqual([]);
  });

  it('ocupa el hueco de una consulta programada, pero no el de una cancelada', () => {
    const bloques = construirHoja(horarioPartido, 'Monday', [consulta('09:15'), consulta('09:30', 'Cancelada', 2)], LUNES);
    const renglones = franjas(bloques)[0].renglones;

    expect(renglones.find((r) => r.hora === '09:15')).toMatchObject({ libre: false, consultas: [{ id: 1 }] });
    expect(renglones.find((r) => r.hora === '09:30')).toMatchObject({ libre: true, consultas: [{ id: 2 }] });
  });

  it('coloca una consulta a una hora intermedia sin ofrecer ese hueco para agendar', () => {
    const renglones = franjas(construirHoja(horarioPartido, 'Monday', [consulta('09:07')], LUNES))[0].renglones;
    expect(renglones.map((r) => r.hora)).toEqual(['09:00', '09:07', '09:15', '09:30', '09:45']);
    expect(renglones[1].libre).toBe(false);
  });

  it('muestra aparte las consultas que quedaron fuera del horario actual', () => {
    const bloques = construirHoja(horarioPartido, 'Monday', [consulta('12:00')], LUNES);
    const fuera = bloques.at(-1);
    expect(fuera?.tipo).toBe('fuera');
    expect(fuera?.tipo === 'fuera' && fuera.renglones[0].hora).toBe('12:00');
  });

  it('no deja agendar en un hueco que ya pasó', () => {
    const bloques = construirHoja(horarioPartido, 'Monday', [], '2000-01-03');
    expect(franjas(bloques)[0].renglones.every((r) => r.pasado && !r.libre)).toBe(true);
  });
});
