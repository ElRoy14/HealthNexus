import { Component, computed, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MedicosApi, PacientesApi } from '../core/api';
import { Medico, Paciente } from '../core/modelos';
import { interpretarError } from '../core/problema';

@Component({
  selector: 'hn-pacientes-lista',
  imports: [RouterLink],
  template: `
    <header class="pagina__cabecera">
      <div>
        <h1>Pacientes</h1>
        <p>Cada paciente tiene un médico asignado, pero puede consultar con cualquiera.</p>
      </div>
      <a class="boton" routerLink="/pacientes/nuevo">Registrar paciente</a>
    </header>

    <div class="filtros">
      <div class="campo">
        <label for="buscar-paciente">Buscar por nombre o NIF</label>
        <input id="buscar-paciente" type="search" [value]="texto()" (input)="texto.set($any($event.target).value)">
      </div>
      <div class="campo">
        <label for="filtro-medico">Médico asignado</label>
        <select id="filtro-medico" (change)="medicoId.set(+$any($event.target).value || null)">
          <option value="">Todos</option>
          @for (m of medicos(); track m.id) {
            <option [value]="m.id">{{ m.nombre }}</option>
          }
        </select>
      </div>
    </div>

    @if (error(); as e) {
      <p class="alerta" role="alert">{{ e }}</p>
    }

    @if (pacientes(); as todos) {
      @if (visibles().length === 0) {
        <p class="vacio">
          @if (todos.length === 0 && !medicoId()) {
            Todavía no hay pacientes. <a routerLink="/pacientes/nuevo">Registrar paciente</a>
          } @else {
            Ningún paciente coincide con la búsqueda.
          }
        </p>
      } @else {
        <div class="registro-contenedor">
          <table class="registro">
            <thead>
              <tr>
                <th scope="col">Nombre</th>
                <th scope="col">NIF</th>
                <th scope="col">Teléfono</th>
                <th scope="col">Médico asignado</th>
              </tr>
            </thead>
            <tbody>
              @for (p of visibles(); track p.id) {
                <tr>
                  <td class="registro__principal"><a [routerLink]="['/pacientes', p.id]">{{ p.nombre }}</a></td>
                  <td>{{ p.nif }}</td>
                  <td>{{ p.telefono }}</td>
                  <td>{{ p.medicoNombre }}</td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    } @else if (!error()) {
      <p class="cargando">Cargando pacientes…</p>
    }
  `,
})
export class PacientesLista {
  private readonly api = inject(PacientesApi);

  protected readonly medicos = signal<Medico[]>([]);
  protected readonly medicoId = signal<number | null>(null);
  protected readonly texto = signal('');
  protected readonly pacientes = signal<Paciente[] | null>(null);
  protected readonly error = signal<string | null>(null);

  /** La búsqueda por texto se hace en el navegador: no hace falta volver a pedir la lista. */
  protected readonly visibles = computed(() => {
    const buscado = this.texto().trim().toLocaleLowerCase('es');
    const lista = this.pacientes() ?? [];
    if (!buscado) return lista;
    return lista.filter(
      (p) => p.nombre.toLocaleLowerCase('es').includes(buscado) || p.nif.toLocaleLowerCase('es').includes(buscado),
    );
  });

  constructor() {
    inject(MedicosApi).listar().subscribe({ next: (lista) => this.medicos.set(lista) });

    effect((alLimpiar) => {
      const peticion = this.api.listar(this.medicoId()).subscribe({
        next: (lista) => this.pacientes.set(lista),
        error: (e) => this.error.set(interpretarError(e).mensaje),
      });
      alLimpiar(() => peticion.unsubscribe());
    });
  }
}
