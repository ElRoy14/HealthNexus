import { Component, inject, input } from '@angular/core';
import { AbstractControl, ControlContainer, FormGroupDirective, ReactiveFormsModule } from '@angular/forms';
import { LONGITUDES } from '../core/modelos';
import { ErrorCampo } from './error-campo';

/**
 * Campos de datos personales, comunes a médicos, personal de apoyo y pacientes. Se colocan dentro del
 * <form [formGroup]> del padre, que debe tener los controles de controlesPersona() o controlesEmpleado().
 */
@Component({
  selector: 'hn-campos-persona',
  imports: [ReactiveFormsModule, ErrorCampo],
  // Permite usar formControlName contra el formulario del componente padre.
  viewProviders: [{ provide: ControlContainer, useExisting: FormGroupDirective }],
  host: { style: 'display: contents' },
  template: `
    <div class="campo campo--ancho">
      <label [for]="id('nombre')">Nombre completo</label>
      <input [id]="id('nombre')" formControlName="nombre" autocomplete="name" [attr.maxlength]="l.nombre">
      <hn-error-campo [control]="c('nombre')" />
    </div>
    <div class="campo">
      <label [for]="id('nif')">NIF</label>
      <input [id]="id('nif')" formControlName="nif" [attr.maxlength]="l.nif">
      <hn-error-campo [control]="c('nif')" />
    </div>
    <div class="campo">
      <label [for]="id('nss')">Nº de la Seguridad Social</label>
      <input [id]="id('nss')" formControlName="numeroSeguridadSocial" [attr.maxlength]="l.numeroSeguridadSocial">
      <hn-error-campo [control]="c('numeroSeguridadSocial')" />
    </div>
    <div class="campo">
      <label [for]="id('telefono')">Teléfono</label>
      <input [id]="id('telefono')" type="tel" formControlName="telefono" autocomplete="tel" [attr.maxlength]="l.telefono">
      <hn-error-campo [control]="c('telefono')" />
    </div>
    <div class="campo campo--ancho">
      <label [for]="id('direccion')">Dirección</label>
      <input [id]="id('direccion')" formControlName="direccion" autocomplete="street-address" [attr.maxlength]="l.direccion">
      <hn-error-campo [control]="c('direccion')" />
    </div>
    <div class="campo">
      <label [for]="id('cp')">Código postal</label>
      <input [id]="id('cp')" formControlName="codigoPostal" autocomplete="postal-code" [attr.maxlength]="l.codigoPostal">
      <hn-error-campo [control]="c('codigoPostal')" />
    </div>
    @if (empleado()) {
      <div class="campo">
        <label [for]="id('municipio')">Municipio</label>
        <input [id]="id('municipio')" formControlName="municipio" autocomplete="address-level2" [attr.maxlength]="l.municipio">
        <hn-error-campo [control]="c('municipio')" />
      </div>
      <div class="campo">
        <label [for]="id('provincia')">Provincia</label>
        <input [id]="id('provincia')" formControlName="provincia" autocomplete="address-level1" [attr.maxlength]="l.provincia">
        <hn-error-campo [control]="c('provincia')" />
      </div>
      <div class="campo">
        <label [for]="id('ingreso')">Fecha de ingreso en el centro</label>
        <input [id]="id('ingreso')" type="date" formControlName="fechaIngreso">
        <span class="campo__ayuda">Con un año de antigüedad podrá tomar vacaciones.</span>
        <hn-error-campo [control]="c('fechaIngreso')" />
      </div>
      <div class="campo">
        <label [for]="id('salario')">Salario mensual (€)</label>
        <input [id]="id('salario')" type="number" min="0" step="0.01" formControlName="salario">
        <hn-error-campo [control]="c('salario')" />
      </div>
    }
  `,
})
export class CamposPersona {
  /** Prefijo de los id de los campos, para que no se repitan si hay varios formularios. */
  readonly prefijo = input.required<string>();
  /** Muestra además los campos propios de un empleado. */
  readonly empleado = input(false);

  protected readonly l = LONGITUDES;
  private readonly contenedor = inject(ControlContainer);

  protected id(campo: string) {
    return `${this.prefijo()}-${campo}`;
  }

  protected c(nombre: string): AbstractControl {
    return this.contenedor.control!.get(nombre)!;
  }
}
