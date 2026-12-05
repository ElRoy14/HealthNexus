import { Component, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MedicosApi } from '../core/api';
import { TIPOS_MEDICO } from '../core/etiquetas';
import { Medico, TipoMedico } from '../core/modelos';
import { interpretarError } from '../core/problema';
import { Sello } from '../shared/sello';
import { Semana } from '../shared/semana';

@Component({
  selector: 'hn-medicos-lista',
  imports: [RouterLink, Semana, Sello],
  template: `
    <header class="pagina__cabecera">
      <div>
        <h1>Médicos</h1>
        <p>Titulares, interinos y sustitutos del centro, con los días que pasan consulta.</p>
      </div>
      <a class="boton" routerLink="/medicos/nuevo">Registrar médico</a>
    </header>

    <div class="filtros">
      <div class="campo">
        <label for="filtro-tipo">Tipo</label>
        <select id="filtro-tipo" (change)="tipo.set($any($event.target).value || null)">
          <option value="">Todos</option>
          @for (t of tipos; track t.valor) {
            <option [value]="t.valor">{{ t.nombre }}</option>
          }
        </select>
      </div>
    </div>

    @if (error(); as e) {
      <p class="alerta" role="alert">{{ e }}</p>
    }

    @if (medicos(); as lista) {
      @if (lista.length === 0) {
        <p class="vacio">
          @if (tipo()) { No hay médicos de este tipo. } @else { Todavía no hay médicos. }
          <a routerLink="/medicos/nuevo">Registrar médico</a>
        </p>
      } @else {
        <div class="registro-contenedor">
          <table class="registro">
            <thead>
              <tr>
                <th scope="col">Nombre</th>
                <th scope="col">Tipo</th>
                <th scope="col">Nº de colegiado</th>
                <th scope="col">Días de consulta</th>
                <th scope="col">Sustitución</th>
              </tr>
            </thead>
            <tbody>
              @for (m of lista; track m.id) {
                <tr>
                  <td class="registro__principal"><a [routerLink]="['/medicos', m.id]">{{ m.nombre }}</a></td>
                  <td>{{ m.tipo }}</td>
                  <td>{{ m.numeroColegiado }}</td>
                  <td><hn-semana [horarios]="m.horarios" /></td>
                  <td>
                    @if (m.tipo === 'Sustituto') {
                      @if (m.estaRealizandoSustitucion) {
                        <hn-sello texto="Sustituyendo" tono="vigente" />
                      } @else {
                        <span class="texto-suave">Disponible</span>
                      }
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    } @else if (!error()) {
      <p class="cargando">Cargando médicos…</p>
    }
  `,
})
export class MedicosLista {
  private readonly api = inject(MedicosApi);

  protected readonly tipos = TIPOS_MEDICO;
  protected readonly tipo = signal<TipoMedico | null>(null);
  protected readonly medicos = signal<Medico[] | null>(null);
  protected readonly error = signal<string | null>(null);

  constructor() {
    effect((alLimpiar) => {
      const peticion = this.api.listar(this.tipo()).subscribe({
        next: (lista) => this.medicos.set(lista),
        error: (e) => this.error.set(interpretarError(e).mensaje),
      });
      alLimpiar(() => peticion.unsubscribe());
    });
  }
}
