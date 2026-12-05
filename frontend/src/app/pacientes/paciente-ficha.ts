import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MedicosApi, PacientesApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { SELLO_CONSULTA } from '../core/etiquetas';
import { fechaLarga, horaCorta } from '../core/fechas';
import { controlesPersona } from '../core/formularios';
import { Consulta, Medico, Paciente, PacienteRequest } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { CamposPersona } from '../shared/campos-persona';
import { ErrorCampo } from '../shared/error-campo';
import { Sello } from '../shared/sello';

/** Alta (ruta /pacientes/nuevo) y ficha de un paciente, con su historial médico. */
@Component({
  selector: 'hn-paciente-ficha',
  imports: [ReactiveFormsModule, RouterLink, CamposPersona, ErrorCampo, Sello],
  templateUrl: './paciente-ficha.html',
  styleUrl: './paciente-ficha.css',
})
export class PacienteFicha {
  private readonly api = inject(PacientesApi);
  private readonly avisos = inject(Avisos);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder).nonNullable;

  readonly id = input.required<string>();

  protected readonly esNuevo = computed(() => this.id() === 'nuevo');
  protected readonly paciente = signal<Paciente | null>(null);
  protected readonly historial = signal<Consulta[] | null>(null);
  protected readonly medicos = signal<Medico[]>([]);
  protected readonly errorCarga = signal<string | null>(null);
  protected readonly errorDatos = signal<string | null>(null);
  protected readonly guardando = signal(false);

  protected readonly sellos = SELLO_CONSULTA;
  protected readonly horaCorta = horaCorta;

  protected readonly formulario = this.fb.group({
    ...controlesPersona(this.fb),
    medicoId: this.fb.control<number | null>(null, Validators.required),
  });

  constructor() {
    inject(MedicosApi).listar().subscribe({ next: (lista) => this.medicos.set(lista) });

    effect(() => {
      if (this.esNuevo()) return;
      const id = Number(this.id());
      this.api.obtener(id).subscribe({
        next: (p) => this.mostrar(p),
        error: (e) => this.errorCarga.set(interpretarError(e).mensaje),
      });
      this.api.historial(id).subscribe({
        next: (consultas) => this.historial.set(consultas),
        error: () => this.historial.set([]),
      });
    });
  }

  protected fechaDe(consulta: Consulta) {
    return fechaLarga(consulta.fechaHora.slice(0, 10));
  }

  private mostrar(paciente: Paciente) {
    this.paciente.set(paciente);
    const { id, medicoNombre, ...datos } = paciente;
    this.formulario.reset(datos);
  }

  protected guardar() {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }
    const valores = this.formulario.getRawValue();
    const datos: PacienteRequest = { ...valores, medicoId: Number(valores.medicoId) };
    const actual = this.paciente();
    this.guardando.set(true);
    this.errorDatos.set(null);

    const peticion = actual ? this.api.actualizar(actual.id, datos) : this.api.registrar(datos);
    peticion.subscribe({
      next: (p) => {
        this.guardando.set(false);
        if (actual) {
          this.mostrar(p);
          this.avisos.exito('Cambios guardados.');
        } else {
          this.avisos.exito(`${p.nombre} registrado.`);
          this.router.navigate(['/pacientes', p.id], { replaceUrl: true });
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
}
