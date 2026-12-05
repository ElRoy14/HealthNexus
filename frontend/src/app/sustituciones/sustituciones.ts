import { Component, computed, effect, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MedicosApi, SustitucionesApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { fechaCorta, hoyIso } from '../core/fechas';
import { Medico, Sustitucion } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { ErrorCampo } from '../shared/error-campo';
import { Panel } from '../shared/panel';
import { Sello } from '../shared/sello';

/**
 * Sustituciones: qué médico sustituto cubre a qué titular o interino, y desde cuándo.
 * No se borran: al terminar se les pone fecha de baja y quedan en el historial.
 */
@Component({
  selector: 'hn-sustituciones',
  imports: [ReactiveFormsModule, RouterLink, Panel, Sello, ErrorCampo],
  templateUrl: './sustituciones.html',
})
export class Sustituciones {
  private readonly api = inject(SustitucionesApi);
  private readonly medicosApi = inject(MedicosApi);
  private readonly avisos = inject(Avisos);
  private readonly fb = inject(FormBuilder).nonNullable;

  protected readonly fechaCorta = fechaCorta;

  protected readonly soloEnCurso = signal(false);
  protected readonly sustituciones = signal<Sustitucion[] | null>(null);
  protected readonly medicos = signal<Medico[]>([]);
  protected readonly error = signal<string | null>(null);

  protected readonly panel = signal<'iniciar' | Sustitucion | null>(null);
  protected readonly errorPanel = signal<string | null>(null);
  protected readonly guardando = signal(false);

  /** Solo un sustituto puede sustituir, y solo si no está ya cubriendo a alguien. */
  protected readonly sustitutos = computed(() => this.medicos().filter((m) => m.tipo === 'Sustituto'));
  /** Solo se sustituye a titulares e interinos. */
  protected readonly sustituibles = computed(() => this.medicos().filter((m) => m.tipo !== 'Sustituto'));

  protected readonly formIniciar = this.fb.group({
    medicoSustitutoId: this.fb.control<number | null>(null, Validators.required),
    medicoSustituidoId: this.fb.control<number | null>(null, Validators.required),
    fechaAlta: this.fb.control(hoyIso(), Validators.required),
  });

  protected readonly formFinalizar = this.fb.group({
    fechaBaja: this.fb.control(hoyIso(), Validators.required),
  });

  /** La sustitución que se está dando de baja (cuando el panel abierto es el de baja). */
  protected readonly enBaja = computed(() => {
    const p = this.panel();
    return p !== null && p !== 'iniciar' ? p : null;
  });

  constructor() {
    this.cargarMedicos();
    effect(() => this.cargar(this.soloEnCurso()));
  }

  private cargar(soloEnCurso: boolean) {
    this.api.listar(null, soloEnCurso).subscribe({
      next: (lista) => this.sustituciones.set(lista),
      error: (e) => this.error.set(interpretarError(e).mensaje),
    });
  }

  private cargarMedicos() {
    this.medicosApi.listar().subscribe({ next: (lista) => this.medicos.set(lista) });
  }

  protected abrirIniciar() {
    this.errorPanel.set(null);
    this.formIniciar.reset({ medicoSustitutoId: null, medicoSustituidoId: null, fechaAlta: hoyIso() });
    this.panel.set('iniciar');
  }

  protected abrirBaja(sustitucion: Sustitucion) {
    this.errorPanel.set(null);
    this.formFinalizar.reset({ fechaBaja: hoyIso() });
    this.panel.set(sustitucion);
  }

  protected iniciar() {
    if (this.formIniciar.invalid) {
      this.formIniciar.markAllAsTouched();
      return;
    }
    const v = this.formIniciar.getRawValue();
    this.guardando.set(true);
    this.api
      .iniciar({ medicoSustitutoId: Number(v.medicoSustitutoId), medicoSustituidoId: Number(v.medicoSustituidoId), fechaAlta: v.fechaAlta })
      .subscribe({
        next: (s) => {
          this.terminar(`${s.medicoSustitutoNombre} empieza a sustituir a ${s.medicoSustituidoNombre}.`);
        },
        error: (e) => this.mostrarError(e, this.formIniciar),
      });
  }

  protected finalizar(sustitucion: Sustitucion) {
    if (this.formFinalizar.invalid) {
      this.formFinalizar.markAllAsTouched();
      return;
    }
    this.guardando.set(true);
    this.api.finalizar(sustitucion.id, this.formFinalizar.getRawValue().fechaBaja).subscribe({
      next: (s) => this.terminar(`Sustitución de ${s.medicoSustituidoNombre} dada de baja.`),
      error: (e) => this.mostrarError(e, this.formFinalizar),
    });
  }

  private terminar(mensaje: string) {
    this.guardando.set(false);
    this.panel.set(null);
    this.avisos.exito(mensaje);
    this.cargar(this.soloEnCurso());
    this.cargarMedicos();
  }

  private mostrarError(error: unknown, formulario: typeof this.formIniciar | typeof this.formFinalizar) {
    this.guardando.set(false);
    const problema = interpretarError(error);
    const sinCampo = aplicarErrores(formulario, problema.errores);
    this.errorPanel.set([problema.mensaje, ...sinCampo].join(' '));
  }
}
