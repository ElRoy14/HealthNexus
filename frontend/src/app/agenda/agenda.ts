import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ConsultasApi, MedicosApi, PacientesApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { SELLO_CONSULTA } from '../core/etiquetas';
import {
  DIAS_SEMANA, diaSemanaDe, fechaHora, fechaLarga, horaCorta, hoyIso, nombreDia, sumarDias, yaPaso,
} from '../core/fechas';
import { Consulta, LONGITUDES, Medico, Paciente } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { ErrorCampo } from '../shared/error-campo';
import { Panel } from '../shared/panel';
import { Sello } from '../shared/sello';
import { Bloque, construirHoja, diasConConsulta } from './hoja-dia';

type Seleccion = { tipo: 'hueco'; hora: string } | { tipo: 'consulta'; consulta: Consulta };

/**
 * Agenda del día de un médico: una hoja rayada con su horario de consulta. Un hueco libre se pulsa para
 * agendar; una consulta, para verla, registrar el diagnóstico o cancelarla.
 * El médico y el día se guardan en la URL (?medico=3&fecha=2026-12-07) para poder volver o compartirla.
 */
@Component({
  selector: 'hn-agenda',
  imports: [ReactiveFormsModule, RouterLink, Panel, Sello, ErrorCampo],
  templateUrl: './agenda.html',
  styleUrl: './agenda.css',
})
export class Agenda {
  private readonly medicosApi = inject(MedicosApi);
  private readonly pacientesApi = inject(PacientesApi);
  private readonly consultasApi = inject(ConsultasApi);
  private readonly avisos = inject(Avisos);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  /** Parámetros de la URL. */
  readonly medico = input<string>();
  readonly fecha = input<string>();
  /** Paciente que se preselecciona al agendar (al venir desde su ficha). */
  readonly paciente = input<string>();

  protected readonly sellos = SELLO_CONSULTA;
  protected readonly longitudes = LONGITUDES;
  protected readonly horaCorta = horaCorta;

  protected readonly medicos = signal<Medico[] | null>(null);
  protected readonly pacientes = signal<Paciente[]>([]);
  protected readonly consultas = signal<Consulta[]>([]);
  protected readonly cargandoAgenda = signal(false);
  protected readonly errorCarga = signal<string | null>(null);

  protected readonly seleccion = signal<Seleccion | null>(null);
  protected readonly guardando = signal(false);
  protected readonly errorPanel = signal<string | null>(null);

  protected readonly dia = computed(() => this.fecha() || hoyIso());
  protected readonly esHoy = computed(() => this.dia() === hoyIso());
  protected readonly tituloDia = computed(() => fechaLarga(this.dia()));

  protected readonly medicoActual = computed(() => {
    const lista = this.medicos();
    if (!lista || lista.length === 0) return null;
    return lista.find((m) => m.id === Number(this.medico())) ?? lista[0];
  });

  /** Un sustituto solo recibe consultas mientras cubre a otro médico. */
  protected readonly sustitutoInactivo = computed(() => {
    const m = this.medicoActual();
    return m !== null && m.tipo === 'Sustituto' && !m.estaRealizandoSustitucion;
  });

  protected readonly bloques = computed<Bloque[]>(() => {
    const m = this.medicoActual();
    return m ? construirHoja(m.horarios, diaSemanaDe(this.dia()), this.consultas(), this.dia()) : [];
  });

  protected readonly resumenDia = computed(() => {
    const programadas = this.consultas().filter((c) => c.estado === 'Programada').length;
    const atendidas = this.consultas().filter((c) => c.estado === 'Realizada').length;
    const partes = [`${programadas} ${programadas === 1 ? 'consulta programada' : 'consultas programadas'}`];
    if (atendidas > 0) partes.push(`${atendidas} ${atendidas === 1 ? 'atendida' : 'atendidas'}`);
    return partes.join(', ') + '.';
  });

  protected readonly diasDelMedico = computed(() => {
    const m = this.medicoActual();
    if (!m) return [];
    const dias = diasConConsulta(m.horarios);
    return DIAS_SEMANA.filter((d) => dias.has(d.valor)).map((d) => d.nombre.toLowerCase());
  });

  /** Próximo día (en la semana siguiente) en que el médico pasa consulta. */
  protected readonly proximoDiaConConsulta = computed(() => {
    const m = this.medicoActual();
    if (!m || m.horarios.length === 0) return null;
    const dias = diasConConsulta(m.horarios);
    for (let i = 1; i <= 7; i++) {
      const candidato = sumarDias(this.dia(), i);
      if (dias.has(diaSemanaDe(candidato))) return candidato;
    }
    return null;
  });

  protected readonly nombreDiaActual = computed(() => nombreDia(diaSemanaDe(this.dia())).toLowerCase());

  protected readonly hayFranjas = computed(() => this.bloques().some((b) => b.tipo === 'franja'));

  protected readonly tituloPanel = computed(() => {
    const sel = this.seleccion();
    if (!sel) return '';
    return sel.tipo === 'hueco' ? 'Agendar consulta' : `Consulta de las ${horaCorta(sel.consulta.fechaHora)}`;
  });

  protected readonly hoy = hoyIso();
  protected readonly fechaLarga = fechaLarga;

  protected fechaDe(consulta: Consulta): string {
    return fechaLarga(consulta.fechaHora.slice(0, 10));
  }

  protected readonly formAgendar = this.fb.nonNullable.group({
    pacienteId: this.fb.control<number | null>(null, Validators.required),
    motivo: ['', [Validators.required, Validators.maxLength(LONGITUDES.motivo)]],
  });

  protected readonly formAtencion = this.fb.nonNullable.group({
    diagnostico: ['', [Validators.required, Validators.maxLength(LONGITUDES.diagnostico)]],
    observaciones: ['', [Validators.maxLength(LONGITUDES.observaciones)]],
  });

  constructor() {
    this.medicosApi.listar().subscribe({
      next: (lista) => this.medicos.set(lista),
      error: (e) => {
        this.medicos.set([]);
        this.errorCarga.set(interpretarError(e).mensaje);
      },
    });
    this.pacientesApi.listar().subscribe({
      next: (lista) => this.pacientes.set(lista),
      error: () => this.pacientes.set([]),
    });

    // Cada vez que cambia el médico o el día, se carga su agenda.
    effect((alLimpiar) => {
      const medico = this.medicoActual();
      const dia = this.dia();
      if (!medico) return;
      this.cargandoAgenda.set(true);
      const peticion = this.medicosApi.agenda(medico.id, dia).subscribe({
        next: (consultas) => {
          this.consultas.set(consultas);
          this.cargandoAgenda.set(false);
        },
        error: (e) => {
          this.consultas.set([]);
          this.cargandoAgenda.set(false);
          this.errorCarga.set(interpretarError(e).mensaje);
        },
      });
      alLimpiar(() => peticion.unsubscribe());
    });
  }

  protected irA(cambios: { medico?: number; fecha?: string }) {
    this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
  }

  protected cambiarDia(dias: number) {
    this.irA({ fecha: sumarDias(this.dia(), dias) });
  }

  protected elegirFecha(valor: string) {
    if (valor) this.irA({ fecha: valor });
  }

  protected abrirHueco(hora: string) {
    this.errorPanel.set(null);
    this.formAgendar.reset({ pacienteId: Number(this.paciente()) || null, motivo: '' });
    this.seleccion.set({ tipo: 'hueco', hora });
  }

  protected abrirConsulta(consulta: Consulta) {
    this.errorPanel.set(null);
    this.formAtencion.reset();
    this.seleccion.set({ tipo: 'consulta', consulta });
  }

  protected cerrarPanel() {
    this.seleccion.set(null);
  }

  protected puedeAtenderse(consulta: Consulta): boolean {
    return consulta.estado === 'Programada' && yaPaso(consulta.fechaHora.slice(0, 10), horaCorta(consulta.fechaHora));
  }

  protected agendar(hora: string) {
    const medico = this.medicoActual();
    if (!medico || this.formAgendar.invalid) {
      this.formAgendar.markAllAsTouched();
      return;
    }
    const { pacienteId, motivo } = this.formAgendar.getRawValue();
    this.guardando.set(true);
    this.consultasApi
      .agendar({ pacienteId: Number(pacienteId), medicoId: medico.id, fechaHora: fechaHora(this.dia(), hora), motivo })
      .subscribe({
        next: (consulta) => {
          this.guardando.set(false);
          this.consultas.update((lista) => [...lista, consulta]);
          this.seleccion.set(null);
          this.avisos.exito(`Consulta agendada a las ${hora} para ${consulta.pacienteNombre}.`);
        },
        error: (e) => this.mostrarError(e, this.formAgendar),
      });
  }

  protected registrarAtencion(consulta: Consulta) {
    if (this.formAtencion.invalid) {
      this.formAtencion.markAllAsTouched();
      return;
    }
    const { diagnostico, observaciones } = this.formAtencion.getRawValue();
    this.guardando.set(true);
    this.consultasApi.registrarAtencion(consulta.id, { diagnostico, observaciones: observaciones || null }).subscribe({
      next: (actualizada) => {
        this.actualizarConsulta(actualizada);
        this.avisos.exito(`Diagnóstico registrado para ${actualizada.pacienteNombre}.`);
      },
      error: (e) => this.mostrarError(e, this.formAtencion),
    });
  }

  protected cancelar(consulta: Consulta) {
    const hora = horaCorta(consulta.fechaHora);
    if (!confirm(`¿Cancelar la consulta de ${consulta.pacienteNombre} de las ${hora}? La hora quedará libre.`)) return;
    this.guardando.set(true);
    this.consultasApi.cancelar(consulta.id).subscribe({
      next: (actualizada) => {
        this.actualizarConsulta(actualizada);
        this.avisos.exito(`Consulta de las ${hora} cancelada.`);
      },
      error: (e) => this.mostrarError(e),
    });
  }

  private actualizarConsulta(actualizada: Consulta) {
    this.guardando.set(false);
    this.consultas.update((lista) => lista.map((c) => (c.id === actualizada.id ? actualizada : c)));
    this.seleccion.set({ tipo: 'consulta', consulta: actualizada });
  }

  private mostrarError(error: unknown, formulario?: typeof this.formAgendar | typeof this.formAtencion) {
    this.guardando.set(false);
    const problema = interpretarError(error);
    const sinCampo = formulario ? aplicarErrores(formulario, problema.errores) : [];
    this.errorPanel.set([problema.mensaje, ...sinCampo].join(' '));
  }
}
