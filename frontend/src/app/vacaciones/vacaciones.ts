import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MedicosApi, PersonalApoyoApi, VacacionesApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { SELLO_VACACIONES, nombreTipoPersonal } from '../core/etiquetas';
import { aIso, desdeIso, fechaCorta, hoyIso, sumarDias } from '../core/fechas';
import { Medico, PeriodoVacaciones, PersonalApoyo, VacacionesAnio } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { ErrorCampo } from '../shared/error-campo';
import { Panel } from '../shared/panel';
import { Sello } from '../shared/sello';

interface EmpleadoOpcion {
  id: number;
  nombre: string;
  descripcion: string;
  fechaIngreso: string;
}

/**
 * Vacaciones de todo el personal: la bandeja de solicitudes pendientes de aprobar y el historial por año
 * de cada empleado. El empleado elegido se guarda en la URL (?empleado=3).
 */
@Component({
  selector: 'hn-vacaciones',
  imports: [ReactiveFormsModule, RouterLink, Panel, Sello, ErrorCampo],
  templateUrl: './vacaciones.html',
  styles: `
    .anio { margin-top: 1.75rem; }
    .anio__cabecera { display: flex; flex-wrap: wrap; align-items: baseline; gap: 0.25rem 1.25rem; margin-bottom: 0.5rem; }
    .anio__titulo { font-size: var(--t-grande); font-variant-numeric: tabular-nums; }
  `,
})
export class Vacaciones {
  private readonly api = inject(VacacionesApi);
  private readonly avisos = inject(Avisos);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder).nonNullable;

  /** Empleado elegido (parámetro ?empleado= de la URL). */
  readonly empleado = input<string>();

  protected readonly sellos = SELLO_VACACIONES;
  protected readonly fechaCorta = fechaCorta;

  protected readonly pendientes = signal<PeriodoVacaciones[] | null>(null);
  protected readonly medicos = signal<EmpleadoOpcion[]>([]);
  protected readonly personal = signal<EmpleadoOpcion[]>([]);
  protected readonly historial = signal<VacacionesAnio[] | null>(null);
  protected readonly error = signal<string | null>(null);

  protected readonly panelAbierto = signal(false);
  protected readonly errorPanel = signal<string | null>(null);
  protected readonly ocupado = signal(false);

  protected readonly empleadoId = computed(() => Number(this.empleado()) || null);
  protected readonly empleadoActual = computed(() => {
    const id = this.empleadoId();
    return [...this.medicos(), ...this.personal()].find((e) => e.id === id) ?? null;
  });

  /** Con un año de antigüedad se pueden tomar vacaciones (regla del Dominio). */
  protected readonly fechaDerecho = computed(() => {
    const e = this.empleadoActual();
    if (!e) return null;
    const fecha = desdeIso(e.fechaIngreso);
    fecha.setFullYear(fecha.getFullYear() + 1);
    return aIso(fecha);
  });

  protected readonly formSolicitar = this.fb.group({
    fechaInicio: this.fb.control('', Validators.required),
    fechaFin: this.fb.control('', Validators.required),
  });

  constructor() {
    this.cargarPendientes();
    inject(MedicosApi).listar().subscribe({
      next: (lista: Medico[]) =>
        this.medicos.set(lista.map((m) => ({ id: m.id, nombre: m.nombre, descripcion: `médico ${m.tipo.toLowerCase()}`, fechaIngreso: m.fechaIngreso }))),
    });
    inject(PersonalApoyoApi).listar().subscribe({
      next: (lista: PersonalApoyo[]) =>
        this.personal.set(lista.map((p) => ({ id: p.id, nombre: p.nombre, descripcion: nombreTipoPersonal(p.tipo), fechaIngreso: p.fechaIngreso }))),
    });

    effect(() => {
      const id = this.empleadoId();
      this.historial.set(null);
      if (id) this.cargarHistorial(id);
    });
  }

  private cargarPendientes() {
    this.api.listar('Solicitadas').subscribe({
      next: (lista) => this.pendientes.set(lista),
      error: (e) => this.error.set(interpretarError(e).mensaje),
    });
  }

  private cargarHistorial(id: number) {
    this.api.historial(id).subscribe({
      next: (anios) => this.historial.set(anios),
      error: (e) => this.error.set(interpretarError(e).mensaje),
    });
  }

  protected elegirEmpleado(valor: string) {
    this.router.navigate([], { queryParams: { empleado: valor || null } });
  }

  /** Solo se pueden marcar como disfrutadas las vacaciones aprobadas que ya terminaron. */
  protected puedeMarcarDisfrute(p: PeriodoVacaciones) {
    return p.estado === 'Planificadas' && p.fechaFin < hoyIso();
  }

  protected aprobar(p: PeriodoVacaciones) {
    this.cambiarEstado(this.api.aprobar(p.id), `Vacaciones de ${p.empleadoNombre} aprobadas.`);
  }

  protected rechazar(p: PeriodoVacaciones) {
    if (!confirm(`¿Rechazar las vacaciones de ${p.empleadoNombre} del ${fechaCorta(p.fechaInicio)} al ${fechaCorta(p.fechaFin)}?`)) return;
    this.cambiarEstado(this.api.rechazar(p.id), `Vacaciones de ${p.empleadoNombre} rechazadas.`);
  }

  protected registrarDisfrute(p: PeriodoVacaciones) {
    this.cambiarEstado(this.api.registrarDisfrute(p.id), 'Vacaciones marcadas como disfrutadas.');
  }

  private cambiarEstado(peticion: ReturnType<VacacionesApi['aprobar']>, mensaje: string) {
    this.ocupado.set(true);
    peticion.subscribe({
      next: () => {
        this.ocupado.set(false);
        this.avisos.exito(mensaje);
        this.recargar();
      },
      error: (e) => {
        this.ocupado.set(false);
        this.avisos.error(interpretarError(e).mensaje);
      },
    });
  }

  private recargar() {
    this.cargarPendientes();
    const id = this.empleadoId();
    if (id) this.cargarHistorial(id);
  }

  protected abrirSolicitud() {
    this.errorPanel.set(null);
    const inicio = [sumarDias(hoyIso(), 1), this.fechaDerecho() ?? ''].sort().at(-1)!;
    this.formSolicitar.reset({ fechaInicio: inicio, fechaFin: sumarDias(inicio, 14) });
    this.panelAbierto.set(true);
  }

  protected solicitar() {
    const empleado = this.empleadoActual();
    if (!empleado || this.formSolicitar.invalid) {
      this.formSolicitar.markAllAsTouched();
      return;
    }
    this.ocupado.set(true);
    this.api.solicitar({ empleadoId: empleado.id, ...this.formSolicitar.getRawValue() }).subscribe({
      next: (p) => {
        this.ocupado.set(false);
        this.panelAbierto.set(false);
        this.avisos.exito(`Solicitud registrada: ${p.dias} días, pendiente de aprobación.`);
        this.recargar();
      },
      error: (e) => {
        this.ocupado.set(false);
        const problema = interpretarError(e);
        const sinCampo = aplicarErrores(this.formSolicitar, problema.errores);
        this.errorPanel.set([problema.mensaje, ...sinCampo].join(' '));
      },
    });
  }
}
