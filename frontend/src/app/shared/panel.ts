import { Component, ElementRef, effect, input, output, viewChild } from '@angular/core';

/**
 * Panel lateral para formularios y detalles (agendar una consulta, iniciar una sustitución…).
 * Usa el elemento nativo <dialog>: mantiene el foco dentro, se cierra con Escape y lo anuncian los lectores de pantalla.
 */
@Component({
  selector: 'hn-panel',
  template: `
    <dialog #dialogo class="panel" [attr.aria-labelledby]="idTitulo" (close)="cerrar.emit()" (click)="clicFuera($event)">
      <div class="panel__contenido">
        <header class="panel__cabecera">
          <h2 class="panel__titulo" [id]="idTitulo">{{ titulo() }}</h2>
          <button type="button" class="boton boton--texto" (click)="dialogo.close()">Cerrar</button>
        </header>
        <ng-content />
      </div>
    </dialog>
  `,
})
export class Panel {
  private static contador = 0;

  readonly titulo = input.required<string>();
  readonly abierto = input(false);
  readonly cerrar = output<void>();

  protected readonly idTitulo = `panel-titulo-${++Panel.contador}`;
  private readonly dialogo = viewChild.required<ElementRef<HTMLDialogElement>>('dialogo');

  constructor() {
    effect(() => {
      const dialogo = this.dialogo().nativeElement;
      if (this.abierto() && !dialogo.open) dialogo.showModal();
      if (!this.abierto() && dialogo.open) dialogo.close();
    });
  }

  /** Un clic en el fondo oscurecido (fuera del contenido) cierra el panel. */
  protected clicFuera(evento: MouseEvent) {
    if (evento.target === this.dialogo().nativeElement) this.dialogo().nativeElement.close();
  }
}
