import { Routes } from '@angular/router';

/** Cada pantalla se carga solo cuando se visita (lazy loading). */
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'agenda' },
  {
    path: 'agenda',
    title: 'Agenda | HealthNexus',
    loadComponent: () => import('./agenda/agenda').then((m) => m.Agenda),
  },
  {
    path: 'pacientes',
    title: 'Pacientes | HealthNexus',
    loadComponent: () => import('./pacientes/pacientes-lista').then((m) => m.PacientesLista),
  },
  {
    path: 'pacientes/:id',
    title: 'Paciente | HealthNexus',
    loadComponent: () => import('./pacientes/paciente-ficha').then((m) => m.PacienteFicha),
  },
  {
    path: 'medicos',
    title: 'Médicos | HealthNexus',
    loadComponent: () => import('./medicos/medicos-lista').then((m) => m.MedicosLista),
  },
  {
    path: 'medicos/:id',
    title: 'Médico | HealthNexus',
    loadComponent: () => import('./medicos/medico-ficha').then((m) => m.MedicoFicha),
  },
  {
    path: 'personal',
    title: 'Personal de apoyo | HealthNexus',
    loadComponent: () => import('./personal/personal-lista').then((m) => m.PersonalLista),
  },
  {
    path: 'personal/:id',
    title: 'Personal de apoyo | HealthNexus',
    loadComponent: () => import('./personal/personal-ficha').then((m) => m.PersonalFicha),
  },
  {
    path: 'sustituciones',
    title: 'Sustituciones | HealthNexus',
    loadComponent: () => import('./sustituciones/sustituciones').then((m) => m.Sustituciones),
  },
  {
    path: 'vacaciones',
    title: 'Vacaciones | HealthNexus',
    loadComponent: () => import('./vacaciones/vacaciones').then((m) => m.Vacaciones),
  },
  { path: '**', redirectTo: 'agenda' },
];
