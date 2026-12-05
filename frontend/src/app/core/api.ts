import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, InjectionToken, inject } from '@angular/core';
import {
  AgendarConsultaRequest, Consulta, EstadoVacaciones, IniciarSustitucionRequest, Medico, MedicoRequest,
  Horario, Paciente, PacienteRequest, PeriodoVacaciones, PersonalApoyo, PersonalApoyoRequest,
  RegistrarAtencionRequest, SolicitarVacacionesRequest, Sustitucion, TipoMedico, TipoPersonalApoyo,
  VacacionesAnio,
} from './modelos';

/**
 * Dirección base de la API. Es relativa: el frontend y la API se ven como un mismo sitio.
 * - En desarrollo, `ng serve` reenvía /api a http://localhost:8080 (proxy.conf.json).
 * - En producción, la propia WebApi sirve el frontend desde su carpeta wwwroot.
 * Para usar una API en otra dirección: { provide: API_URL, useValue: 'https://…/api' } en app.config.ts.
 */
export const API_URL = new InjectionToken<string>('API_URL', {
  factory: () => '/api',
});

/** Construye los parámetros de la URL omitiendo los que no tienen valor. */
function parametros(valores: Record<string, string | number | boolean | null | undefined>): HttpParams {
  let params = new HttpParams();
  for (const [clave, valor] of Object.entries(valores)) {
    if (valor !== null && valor !== undefined && valor !== '') params = params.set(clave, String(valor));
  }
  return params;
}

@Injectable({ providedIn: 'root' })
export class MedicosApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/medicos`;

  listar(tipo?: TipoMedico | null) {
    return this.http.get<Medico[]>(this.url, { params: parametros({ tipo }) });
  }
  obtener(id: number) {
    return this.http.get<Medico>(`${this.url}/${id}`);
  }
  registrar(datos: MedicoRequest) {
    return this.http.post<Medico>(this.url, datos);
  }
  actualizar(id: number, datos: MedicoRequest) {
    return this.http.put<Medico>(`${this.url}/${id}`, datos);
  }
  definirHorario(id: number, horario: Horario[]) {
    return this.http.put<Medico>(`${this.url}/${id}/horario`, horario);
  }
  agenda(id: number, fecha: string) {
    return this.http.get<Consulta[]>(`${this.url}/${id}/agenda`, { params: parametros({ fecha }) });
  }
}

@Injectable({ providedIn: 'root' })
export class PersonalApoyoApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/personal-apoyo`;

  listar(tipo?: TipoPersonalApoyo | null) {
    return this.http.get<PersonalApoyo[]>(this.url, { params: parametros({ tipo }) });
  }
  obtener(id: number) {
    return this.http.get<PersonalApoyo>(`${this.url}/${id}`);
  }
  registrar(datos: PersonalApoyoRequest) {
    return this.http.post<PersonalApoyo>(this.url, datos);
  }
  actualizar(id: number, datos: PersonalApoyoRequest) {
    return this.http.put<PersonalApoyo>(`${this.url}/${id}`, datos);
  }
}

@Injectable({ providedIn: 'root' })
export class PacientesApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/pacientes`;

  listar(medicoId?: number | null) {
    return this.http.get<Paciente[]>(this.url, { params: parametros({ medicoId }) });
  }
  obtener(id: number) {
    return this.http.get<Paciente>(`${this.url}/${id}`);
  }
  registrar(datos: PacienteRequest) {
    return this.http.post<Paciente>(this.url, datos);
  }
  actualizar(id: number, datos: PacienteRequest) {
    return this.http.put<Paciente>(`${this.url}/${id}`, datos);
  }
  historial(id: number) {
    return this.http.get<Consulta[]>(`${this.url}/${id}/consultas`);
  }
}

@Injectable({ providedIn: 'root' })
export class ConsultasApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/consultas`;

  agendar(datos: AgendarConsultaRequest) {
    return this.http.post<Consulta>(this.url, datos);
  }
  registrarAtencion(id: number, datos: RegistrarAtencionRequest) {
    return this.http.post<Consulta>(`${this.url}/${id}/atencion`, datos);
  }
  cancelar(id: number) {
    return this.http.post<Consulta>(`${this.url}/${id}/cancelar`, null);
  }
}

@Injectable({ providedIn: 'root' })
export class SustitucionesApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/sustituciones`;

  listar(medicoId?: number | null, soloEnCurso = false) {
    return this.http.get<Sustitucion[]>(this.url, { params: parametros({ medicoId, soloEnCurso }) });
  }
  iniciar(datos: IniciarSustitucionRequest) {
    return this.http.post<Sustitucion>(this.url, datos);
  }
  finalizar(id: number, fechaBaja: string) {
    return this.http.post<Sustitucion>(`${this.url}/${id}/finalizar`, { fechaBaja });
  }
}

@Injectable({ providedIn: 'root' })
export class VacacionesApi {
  private readonly http = inject(HttpClient);
  private readonly base = inject(API_URL);
  private readonly url = `${this.base}/vacaciones`;

  listar(estado?: EstadoVacaciones | null) {
    return this.http.get<PeriodoVacaciones[]>(this.url, { params: parametros({ estado }) });
  }
  historial(empleadoId: number) {
    return this.http.get<VacacionesAnio[]>(`${this.base}/empleados/${empleadoId}/vacaciones`);
  }
  solicitar(datos: SolicitarVacacionesRequest) {
    return this.http.post<PeriodoVacaciones>(this.url, datos);
  }
  aprobar(id: number) {
    return this.http.post<PeriodoVacaciones>(`${this.url}/${id}/aprobar`, null);
  }
  rechazar(id: number) {
    return this.http.post<PeriodoVacaciones>(`${this.url}/${id}/rechazar`, null);
  }
  registrarDisfrute(id: number) {
    return this.http.post<PeriodoVacaciones>(`${this.url}/${id}/disfrute`, null);
  }
}
