import { Component, effect, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PersonalApoyoApi } from '../core/api';
import { TIPOS_PERSONAL, nombreTipoPersonal } from '../core/etiquetas';
import { fechaCorta } from '../core/fechas';
import { PersonalApoyo, TipoPersonalApoyo } from '../core/modelos';
import { interpretarError } from '../core/problema';

@Component({
  selector: 'hn-personal-lista',
  imports: [RouterLink, CurrencyPipe],
  template: `
    <header class="pagina__cabecera">
      <div>
        <h1>Personal de apoyo</h1>
        <p>ATS, ATS de zona, auxiliares de enfermería, celadores y administrativos.</p>
      </div>
      <a class="boton" routerLink="/personal/nuevo">Registrar empleado</a>
    </header>

    <div class="filtros">
      <div class="campo">
        <label for="filtro-categoria">Categoría</label>
        <select id="filtro-categoria" (change)="tipo.set($any($event.target).value || null)">
          <option value="">Todas</option>
          @for (t of tipos; track t.valor) {
            <option [value]="t.valor">{{ t.nombre }}</option>
          }
        </select>
      </div>
    </div>

    @if (error(); as e) {
      <p class="alerta" role="alert">{{ e }}</p>
    }

    @if (personal(); as lista) {
      @if (lista.length === 0) {
        <p class="vacio">
          @if (tipo()) { No hay empleados de esta categoría. } @else { Todavía no hay personal de apoyo registrado. }
          <a routerLink="/personal/nuevo">Registrar empleado</a>
        </p>
      } @else {
        <div class="registro-contenedor">
          <table class="registro">
            <thead>
              <tr>
                <th scope="col">Nombre</th>
                <th scope="col">Categoría</th>
                <th scope="col">Teléfono</th>
                <th scope="col">En el centro desde</th>
                <th scope="col" class="numero">Salario</th>
              </tr>
            </thead>
            <tbody>
              @for (e of lista; track e.id) {
                <tr>
                  <td class="registro__principal"><a [routerLink]="['/personal', e.id]">{{ e.nombre }}</a></td>
                  <td>{{ nombreTipo(e.tipo) }}</td>
                  <td>{{ e.telefono }}</td>
                  <td>{{ fechaCorta(e.fechaIngreso) }}</td>
                  <td class="numero">{{ e.salario | currency: 'EUR' }}</td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    } @else if (!error()) {
      <p class="cargando">Cargando personal…</p>
    }
  `,
})
export class PersonalLista {
  private readonly api = inject(PersonalApoyoApi);

  protected readonly tipos = TIPOS_PERSONAL;
  protected readonly nombreTipo = nombreTipoPersonal;
  protected readonly fechaCorta = fechaCorta;
  protected readonly tipo = signal<TipoPersonalApoyo | null>(null);
  protected readonly personal = signal<PersonalApoyo[] | null>(null);
  protected readonly error = signal<string | null>(null);

  constructor() {
    effect((alLimpiar) => {
      const peticion = this.api.listar(this.tipo()).subscribe({
        next: (lista) => this.personal.set(lista),
        error: (e) => this.error.set(interpretarError(e).mensaje),
      });
      alLimpiar(() => peticion.unsubscribe());
    });
  }
}
