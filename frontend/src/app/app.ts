import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Avisos } from './core/avisos';
import { fechaLarga, hoyIso } from './core/fechas';

/** Marco de la aplicación: cabecera, pestañas de carpeta para cada módulo y la hoja donde se trabaja. */
@Component({
  selector: 'hn-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly avisos = inject(Avisos);
  protected readonly hoy = fechaLarga(hoyIso());

  protected readonly secciones = [
    { ruta: '/agenda', nombre: 'Agenda' },
    { ruta: '/pacientes', nombre: 'Pacientes' },
    { ruta: '/medicos', nombre: 'Médicos' },
    { ruta: '/personal', nombre: 'Personal de apoyo' },
    { ruta: '/sustituciones', nombre: 'Sustituciones' },
    { ruta: '/vacaciones', nombre: 'Vacaciones' },
  ];
}
