import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MedicosApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { TIPOS_MEDICO } from '../core/etiquetas';
import { DIAS_SEMANA, aMinutos, horaCorta } from '../core/fechas';
import { controlesEmpleado } from '../core/formularios';
import { DiaSemana, Horario, LONGITUDES, Medico, MedicoRequest, TipoMedico } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { CamposPersona } from '../shared/campos-persona';
import { ErrorCampo } from '../shared/error-campo';

interface Franja {
  dia: DiaSemana;
  inicio: string;
  fin: string;
}

/** Alta (ruta /medicos/nuevo) y ficha de un médico: sus datos y su horario semanal de consulta. */
@Component({
  selector: 'hn-medico-ficha',
  imports: [ReactiveFormsModule, RouterLink, CamposPersona, ErrorCampo],
  templateUrl: './medico-ficha.html',
  styles: `
    .horario { display: grid; gap: 0; border-top: 2px solid var(--tinta); }
    .horario__dia { display: grid; grid-template-columns: 8rem 1fr; gap: 1rem; padding: 0.85rem 0; border-bottom: 1px solid var(--raya); }
    .horario__nombre { font-weight: 600; padding-top: 0.5rem; }
    .horario__franjas { display: flex; flex-direction: column; gap: 0.5rem; align-items: start; }
    .franja { display: flex; flex-wrap: wrap; align-items: center; gap: 0.5rem; }
    .franja input { width: 8.5rem; }
    .horario__pie { display: flex; gap: 0.75rem; flex-wrap: wrap; padding-top: 1.25rem; }
    @media (max-width: 40rem) { .horario__dia { grid-template-columns: 1fr; gap: 0.35rem; } }
  `,
})
export class MedicoFicha {
  private readonly api = inject(MedicosApi);
  private readonly avisos = inject(Avisos);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder).nonNullable;

  /** "nuevo" o el Id del médico (parámetro de la ruta). */
  readonly id = input.required<string>();

  protected readonly esNuevo = computed(() => this.id() === 'nuevo');
  protected readonly medico = signal<Medico | null>(null);
  protected readonly errorCarga = signal<string | null>(null);
  protected readonly errorDatos = signal<string | null>(null);
  protected readonly guardando = signal(false);

  protected readonly tipos = TIPOS_MEDICO;
  protected readonly dias = DIAS_SEMANA;
  protected readonly longitudes = LONGITUDES;

  protected readonly formulario = this.fb.group({
    ...controlesEmpleado(this.fb),
    numeroColegiado: this.fb.control('', [Validators.required, Validators.maxLength(LONGITUDES.numeroColegiado)]),
    tipo: this.fb.control<TipoMedico>('Titular', Validators.required),
  });

  /** Horario en edición: se guarda aparte de los datos, con su propio botón. */
  protected readonly franjas = signal<Franja[]>([]);
  protected readonly errorHorario = signal<string | null>(null);
  protected readonly horarioCambiado = signal(false);

  constructor() {
    effect(() => {
      if (this.esNuevo()) return;
      this.api.obtener(Number(this.id())).subscribe({
        next: (m) => this.mostrar(m),
        error: (e) => this.errorCarga.set(interpretarError(e).mensaje),
      });
    });
  }

  private mostrar(medico: Medico) {
    this.medico.set(medico);
    const { id, estaRealizandoSustitucion, horarios, ...datos } = medico;
    this.formulario.reset(datos);
    this.franjas.set(
      horarios.map((h) => ({ dia: h.diaSemana, inicio: horaCorta(h.horaInicio), fin: horaCorta(h.horaFin) })),
    );
    this.horarioCambiado.set(false);
  }

  protected guardarDatos() {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }
    const datos: MedicoRequest = this.formulario.getRawValue();
    const actual = this.medico();
    this.guardando.set(true);
    this.errorDatos.set(null);

    const peticion = actual ? this.api.actualizar(actual.id, datos) : this.api.registrar(datos);
    peticion.subscribe({
      next: (m) => {
        this.guardando.set(false);
        if (actual) {
          this.mostrar(m);
          this.avisos.exito('Cambios guardados.');
        } else {
          this.avisos.exito(`${m.nombre} registrado. Ahora define su horario de consulta.`);
          this.router.navigate(['/medicos', m.id], { replaceUrl: true });
        }
      },
      error: (e) => {
        this.guardando.set(false);
        const problema = interpretarError(e);
        const sinCampo = aplicarErrores(this.formulario, problema.errores);
        this.errorDatos.set([problema.mensaje, ...sinCampo].join(' '));
      },
    });
  }

  protected franjasDe(dia: DiaSemana) {
    return this.franjas()
      .map((franja, indice) => ({ franja, indice }))
      .filter((f) => f.franja.dia === dia)
      .sort((a, b) => a.franja.inicio.localeCompare(b.franja.inicio));
  }

  protected anadirFranja(dia: DiaSemana) {
    const delDia = this.franjasDe(dia);
    // La nueva franja empieza donde acaba la anterior, para no proponer un solape.
    const ultima = delDia.at(-1)?.franja;
    const nueva = ultima ? { dia, inicio: ultima.fin, fin: '20:00' } : { dia, inicio: '08:00', fin: '14:00' };
    if (aMinutos(nueva.inicio) >= aMinutos(nueva.fin)) nueva.fin = '23:45';
    this.franjas.update((lista) => [...lista, nueva]);
    this.horarioCambiado.set(true);
  }

  protected cambiarFranja(indice: number, campo: 'inicio' | 'fin', valor: string) {
    this.franjas.update((lista) => lista.map((f, i) => (i === indice ? { ...f, [campo]: valor } : f)));
    this.horarioCambiado.set(true);
  }

  protected quitarFranja(indice: number) {
    this.franjas.update((lista) => lista.filter((_, i) => i !== indice));
    this.horarioCambiado.set(true);
  }

  protected deshacerHorario() {
    const m = this.medico();
    if (m) this.mostrar(m);
    this.errorHorario.set(null);
  }

  protected guardarHorario() {
    const medico = this.medico();
    if (!medico) return;

    const incompleta = this.franjas().find((f) => !f.inicio || !f.fin);
    if (incompleta) {
      this.errorHorario.set('Indica la hora de inicio y de fin de cada franja.');
      return;
    }

    const horario: Horario[] = this.franjas().map((f) => ({
      diaSemana: f.dia,
      horaInicio: `${f.inicio}:00`,
      horaFin: `${f.fin}:00`,
    }));
    this.guardando.set(true);
    this.errorHorario.set(null);
    this.api.definirHorario(medico.id, horario).subscribe({
      next: (m) => {
        this.guardando.set(false);
        this.mostrar(m);
        this.avisos.exito('Horario guardado.');
      },
      error: (e) => {
        this.guardando.set(false);
        const problema = interpretarError(e);
        const detalles = Object.values(problema.errores).flat();
        this.errorHorario.set([problema.mensaje, ...detalles].join(' '));
      },
    });
  }
}
