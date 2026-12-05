import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { PersonalApoyoApi } from '../core/api';
import { Avisos } from '../core/avisos';
import { TIPOS_PERSONAL, nombreTipoPersonal } from '../core/etiquetas';
import { controlesEmpleado } from '../core/formularios';
import { PersonalApoyo, PersonalApoyoRequest, TipoPersonalApoyo } from '../core/modelos';
import { aplicarErrores, interpretarError } from '../core/problema';
import { CamposPersona } from '../shared/campos-persona';
import { ErrorCampo } from '../shared/error-campo';

/** Alta (ruta /personal/nuevo) y ficha de un empleado que no es médico. */
@Component({
  selector: 'hn-personal-ficha',
  imports: [ReactiveFormsModule, RouterLink, CamposPersona, ErrorCampo],
  template: `
    <p><a routerLink="/personal">Volver a personal de apoyo</a></p>

    @if (errorCarga(); as error) {
      <p class="alerta" role="alert">{{ error }}</p>
    } @else if (!esNuevo() && !empleado()) {
      <p class="cargando">Cargando…</p>
    } @else {
      <header class="pagina__cabecera">
        <div>
          <h1>{{ empleado()?.nombre ?? 'Registrar empleado' }}</h1>
          @if (empleado(); as e) {
            <p>{{ nombreTipo(e.tipo) }}.</p>
          }
        </div>
        @if (empleado(); as e) {
          <a class="boton boton--secundario" routerLink="/vacaciones" [queryParams]="{ empleado: e.id }">Ver sus vacaciones</a>
        }
      </header>

      @if (errorDatos(); as error) {
        <p class="alerta" role="alert">{{ error }}</p>
      }

      <form class="formulario" [formGroup]="formulario" (ngSubmit)="guardar()">
        <div class="campo">
          <label for="personal-tipo">Categoría</label>
          <select id="personal-tipo" formControlName="tipo">
            @for (t of tipos; track t.valor) {
              <option [value]="t.valor">{{ t.nombre }}</option>
            }
          </select>
          <hn-error-campo [control]="formulario.controls.tipo" />
        </div>

        <hn-campos-persona prefijo="personal" [empleado]="true" />

        <div class="formulario__pie">
          <button type="submit" class="boton" [disabled]="guardando()">
            {{ esNuevo() ? 'Registrar empleado' : 'Guardar cambios' }}
          </button>
        </div>
      </form>
    }
  `,
})
export class PersonalFicha {
  private readonly api = inject(PersonalApoyoApi);
  private readonly avisos = inject(Avisos);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder).nonNullable;

  readonly id = input.required<string>();

  protected readonly esNuevo = computed(() => this.id() === 'nuevo');
  protected readonly empleado = signal<PersonalApoyo | null>(null);
  protected readonly errorCarga = signal<string | null>(null);
  protected readonly errorDatos = signal<string | null>(null);
  protected readonly guardando = signal(false);

  protected readonly tipos = TIPOS_PERSONAL;
  protected readonly nombreTipo = nombreTipoPersonal;

  protected readonly formulario = this.fb.group({
    ...controlesEmpleado(this.fb),
    tipo: this.fb.control<TipoPersonalApoyo>('Administrativo', Validators.required),
  });

  constructor() {
    effect(() => {
      if (this.esNuevo()) return;
      this.api.obtener(Number(this.id())).subscribe({
        next: (e) => this.mostrar(e),
        error: (e) => this.errorCarga.set(interpretarError(e).mensaje),
      });
    });
  }

  private mostrar(empleado: PersonalApoyo) {
    this.empleado.set(empleado);
    const { id, ...datos } = empleado;
    this.formulario.reset(datos);
  }

  protected guardar() {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }
    const datos: PersonalApoyoRequest = this.formulario.getRawValue();
    const actual = this.empleado();
    this.guardando.set(true);
    this.errorDatos.set(null);

    const peticion = actual ? this.api.actualizar(actual.id, datos) : this.api.registrar(datos);
    peticion.subscribe({
      next: (e) => {
        this.guardando.set(false);
        if (actual) {
          this.mostrar(e);
          this.avisos.exito('Cambios guardados.');
        } else {
          this.avisos.exito(`${e.nombre} registrado.`);
          this.router.navigate(['/personal', e.id], { replaceUrl: true });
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
