import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

/**
 * Mensaje de error bajo un campo del formulario. Muestra tanto las validaciones del navegador
 * (obligatorio, longitud) como el error que devolvió la API para ese campo.
 */
@Component({
  selector: 'hn-error-campo',
  template: `
    @if (mensaje(); as texto) {
      <p class="campo__error" [id]="id()">{{ texto }}</p>
    }
  `,
})
export class ErrorCampo {
  readonly control = input.required<AbstractControl>();
  /** Id para enlazarlo con aria-describedby desde el campo. */
  readonly id = input<string>();

  protected mensaje(): string | null {
    const control = this.control();
    if (!control.errors || !(control.touched || control.dirty)) return null;

    const errores = control.errors;
    if (errores['servidor']) return errores['servidor'];
    if (errores['required']) return 'Este campo es obligatorio.';
    if (errores['maxlength']) return `Admite como máximo ${errores['maxlength'].requiredLength} caracteres.`;
    if (errores['min']) return `El valor mínimo es ${errores['min'].min}.`;
    if (errores['horario']) return errores['horario'];
    return 'El valor no es válido.';
  }
}
