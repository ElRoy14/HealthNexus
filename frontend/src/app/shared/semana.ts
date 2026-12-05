import { Component, computed, input } from '@angular/core';
import { DIAS_SEMANA } from '../core/fechas';
import { Horario } from '../core/modelos';

/** Los siete días de la semana en miniatura, marcando los que el médico pasa consulta. */
@Component({
  selector: 'hn-semana',
  template: `
    <span class="semana" [attr.aria-label]="descripcion()">
      @for (dia of dias(); track dia.corto) {
        <span class="semana__dia" [class.semana__dia--activo]="dia.activo" aria-hidden="true">{{ dia.corto }}</span>
      }
    </span>
  `,
  styles: `
    .semana { display: inline-flex; gap: 0.2rem; }
    .semana__dia {
      width: 1.55rem; height: 1.55rem; display: inline-grid; place-items: center; border-radius: 4px;
      font-size: var(--t-pequeno); color: #9aa6b8; border: 1px solid var(--raya);
    }
    .semana__dia--activo { color: #fff; background: var(--azul); border-color: var(--azul); font-weight: 700; }
  `,
})
export class Semana {
  readonly horarios = input.required<Horario[]>();

  protected readonly dias = computed(() => {
    const activos = new Set(this.horarios().map((h) => h.diaSemana));
    return DIAS_SEMANA.map((d) => ({ ...d, activo: activos.has(d.valor) }));
  });

  protected readonly descripcion = computed(() => {
    const nombres = this.dias().filter((d) => d.activo).map((d) => d.nombre.toLowerCase());
    return nombres.length ? `Pasa consulta: ${nombres.join(', ')}` : 'Sin horario de consulta';
  });
}
