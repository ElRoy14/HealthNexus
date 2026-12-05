import { Injectable, signal } from '@angular/core';

export interface Aviso {
  id: number;
  texto: string;
  tipo: 'exito' | 'error';
}

/** Mensajes breves que confirman una acción ("Consulta agendada") o informan de un error. */
@Injectable({ providedIn: 'root' })
export class Avisos {
  private siguienteId = 1;
  readonly lista = signal<Aviso[]>([]);

  exito(texto: string) {
    this.mostrar(texto, 'exito');
  }

  error(texto: string) {
    this.mostrar(texto, 'error');
  }

  cerrar(id: number) {
    this.lista.update((avisos) => avisos.filter((a) => a.id !== id));
  }

  private mostrar(texto: string, tipo: Aviso['tipo']) {
    const id = this.siguienteId++;
    this.lista.update((avisos) => [...avisos, { id, texto, tipo }]);
    // Los errores se quedan hasta que se cierran: pueden ser largos y hay que poder leerlos.
    if (tipo === 'exito') setTimeout(() => this.cerrar(id), 5000);
  }
}
