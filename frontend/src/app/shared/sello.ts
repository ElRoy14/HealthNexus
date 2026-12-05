import { Component, input } from '@angular/core';
import { Tono } from '../core/etiquetas';

/**
 * Estado de un registro (consulta, vacaciones, sustitución) dibujado como el sello de goma de un expediente.
 * El color dice si está pendiente, vigente, resuelto o anulado.
 * En tamaño grande aparece "estampado" cuando el estado cambia ante la acción del usuario.
 */
@Component({
  selector: 'hn-sello',
  template: `{{ texto() }}`,
  host: {
    '[class]': '"sello sello--" + tono()',
    '[class.sello--grande]': 'grande()',
  },
})
export class Sello {
  readonly texto = input.required<string>();
  readonly tono = input.required<Tono>();
  readonly grande = input(false);
}
