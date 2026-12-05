# 6. Capa de Presentación: Frontend (`frontend/`)

Aplicación **Angular 21** con la que trabaja el personal del centro de salud. No contiene reglas de negocio:
muestra lo que devuelve la API, envía los formularios y enseña los errores que la API responde. Las reglas
(horario del médico, antigüedad para vacaciones, tipos de sustitución…) se siguen decidiendo en el Dominio.

## Pantallas

La navegación son pestañas de carpeta, una por módulo. Cada pantalla tiene su propia URL, así que se puede
recargar o compartir un enlace directo.

| Pestaña | Ruta | Qué se hace | Endpoints que usa |
|---|---|---|---|
| **Agenda** | `/agenda?medico=3&fecha=2026-12-07` | Hoja del día de un médico, con su horario en huecos de 15 minutos. Se pulsa un hueco libre para **agendar** y una consulta para **registrar el diagnóstico** o **cancelarla**. | `GET /medicos`, `GET /medicos/{id}/agenda`, `GET /pacientes`, `POST /consultas`, `POST /consultas/{id}/atencion`, `POST /consultas/{id}/cancelar` |
| **Pacientes** | `/pacientes`, `/pacientes/{id}`, `/pacientes/nuevo` | Lista (filtrable por médico), alta, ficha con sus datos y su **historial médico**. Desde la ficha se agenda una consulta. | `GET/POST/PUT /pacientes`, `GET /pacientes/{id}/consultas` |
| **Médicos** | `/medicos`, `/medicos/{id}`, `/medicos/nuevo` | Lista (filtrable por tipo), alta y ficha con el **horario semanal**, que puede ser distinto cada día. | `GET/POST/PUT /medicos`, `PUT /medicos/{id}/horario` |
| **Personal de apoyo** | `/personal`, `/personal/{id}`, `/personal/nuevo` | ATS, auxiliares, celadores y administrativos. | `GET/POST/PUT /personal-apoyo` |
| **Sustituciones** | `/sustituciones` | Historial de quién sustituye a quién. Se **inicia** una sustitución y se le **da de baja** con fecha. | `GET/POST /sustituciones`, `POST /sustituciones/{id}/finalizar` |
| **Vacaciones** | `/vacaciones?empleado=3` | Bandeja de **solicitudes por aprobar** (aprobar o rechazar) e historial por año de cada empleado (solicitar, registrar disfrute). | `GET /vacaciones?estado=Solicitadas`, `GET /empleados/{id}/vacaciones`, `POST /vacaciones/...` |

## Estructura

```
frontend/
├── angular.json                 # build → ../src/HealthNexus.WebApi/wwwroot; ng serve usa proxy.conf.json
├── proxy.conf.json              # en desarrollo, reenvía /api a http://localhost:8080
└── src/
    ├── styles.css               # colores, tipografía y componentes visuales comunes
    └── app/
        ├── app.ts / app.html    # marco: cabecera, pestañas y avisos
        ├── app.routes.ts        # una ruta por pantalla, cargada solo cuando se visita (lazy loading)
        ├── app.config.ts        # HttpClient, router, idioma español
        ├── core/
        │   ├── api.ts           # un servicio por controlador de la API (MedicosApi, ConsultasApi…)
        │   ├── modelos.ts       # tipos TypeScript iguales a los DTOs de la API
        │   ├── problema.ts      # interpreta los errores ProblemDetails (400/404/422/500)
        │   ├── formularios.ts   # controles de los datos personales con las mismas reglas que la API
        │   ├── fechas.ts        # fechas como texto local, sin zonas horarias
        │   ├── etiquetas.ts     # nombres para mostrar de los enums y color de cada estado
        │   └── avisos.ts        # mensajes breves de confirmación o error
        ├── shared/
        │   ├── panel.ts         # panel lateral para formularios (elemento nativo <dialog>)
        │   ├── sello.ts         # estado de un registro dibujado como un sello de goma
        │   ├── campos-persona.ts# campos comunes a médicos, personal y pacientes
        │   ├── error-campo.ts   # mensaje de error bajo cada campo
        │   └── semana.ts        # los siete días en miniatura, marcando los de consulta
        └── agenda/ pacientes/ medicos/ personal/ sustituciones/ vacaciones/
```

## Cómo habla con la API

Cada controlador de la WebApi tiene un servicio equivalente en [`core/api.ts`](../frontend/src/app/core/api.ts),
y cada DTO un tipo en [`core/modelos.ts`](../frontend/src/app/core/modelos.ts) con los mismos nombres de campo
(camelCase) y los enums como texto (`'Sustituto'`, `'Programada'`). Así, un cambio en la API se refleja en un
solo sitio del frontend.

```ts
@Injectable({ providedIn: 'root' })
export class ConsultasApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/consultas`;

  agendar(datos: AgendarConsultaRequest) {
    return this.http.post<Consulta>(this.url, datos);
  }
}
```

### Errores

Todas las respuestas de error de la API usan ProblemDetails, así que el frontend las trata con una sola función,
[`interpretarError`](../frontend/src/app/core/problema.ts):

| Respuesta | Qué ve el usuario |
|---|---|
| **400** | Cada mensaje de `errors` aparece **bajo su campo** del formulario (`aplicarErrores`), porque la API usa las mismas claves que el formulario (`nif`, `[0].horaInicio`). |
| **404 / 422** | El `detail` de la API en el formulario o en un aviso, por ejemplo *"Dr. Pérez no pasa consulta el lunes 07/12/2026 a las 15:00."* |
| **Sin conexión** | *"No se pudo conectar con el servidor. Comprueba que la API está en marcha…"* |

Los formularios también comprueban los obligatorios y las longitudes máximas antes de enviar (mismas constantes
que `Domain/Common/Longitudes.cs`). Es solo para responder al instante: la API lo vuelve a comprobar siempre.

### Fechas

Las fechas viajan como texto (`'2026-12-07'`, `'09:30:00'`, `'2026-12-07T09:30:00'`) y se tratan como hora
local del centro, igual que en la API. Nunca se convierten a UTC, para que una cita de las 9:30 no aparezca a
otra hora por la zona horaria del navegador.

## Integración con la API

El frontend llama siempre a la dirección relativa **`/api`** (token `API_URL` en `core/api.ts`). Para el
navegador, la aplicación y la API son el mismo sitio, tanto en desarrollo como publicadas.

```mermaid
flowchart LR
    subgraph Desarrollo
        B1[Navegador<br/>localhost:4200] --> NG[ng serve]
        NG -- "/api/*  (proxy.conf.json)" --> API1[WebApi<br/>localhost:8080]
    end
    subgraph Publicado
        B2[Navegador<br/>localhost:8080] --> API2[WebApi]
        API2 -- "/api/*" --> C[Controladores]
        API2 -- "resto de rutas" --> W["wwwroot/<br/>(Angular compilado)"]
    end
```

| Modo | Cómo se arranca | Ventaja |
|---|---|---|
| **Desarrollo** | API con `dotnet run` y frontend con `npm start`. Se abre **http://localhost:4200**. | Los cambios del frontend se ven al guardar. `ng serve` reenvía `/api` a la API, así que no hace falta CORS ni cambiar direcciones. |
| **Publicado** | `npm run build` deja el frontend en `src/HealthNexus.WebApi/wwwroot`; luego `dotnet run`. Se abre **http://localhost:8080**. | Un solo programa y un solo puerto. La WebApi devuelve `index.html` en las rutas de Angular (ver [WebApi](05-webapi.md#archivos-del-frontend)). |

Para usar una API en otra dirección, se cambia el token en `app.config.ts`
(`{ provide: API_URL, useValue: 'https://…/api' }`) y se añade ese origen en `Cors:OrigenesPermitidos`.

## Decisiones técnicas

| Decisión | Por qué |
|---|---|
| Componentes *standalone*, **signals** y el nuevo control de flujo (`@if`, `@for`) | Es la forma actual de Angular. Sin `NgModule` ni `zone.js` (aplicación *zoneless*). |
| Formularios reactivos tipados | Los controles tienen el mismo tipo que el DTO que se envía. |
| `withComponentInputBinding()` | Los parámetros de la URL (`:id`, `?medico=3`) llegan como `input()` del componente. |
| Rutas con `loadComponent` | Cada pantalla se descarga solo cuando se visita. |
| Idioma `es` (`LOCALE_ID`) | Fechas como "lunes, 7 de diciembre" y números con formato español. |
| Panel lateral con `<dialog>` nativo | Mantiene el foco dentro, se cierra con Escape y lo anuncian los lectores de pantalla. |

## Diseño visual

La aplicación imita el material de un consultorio: pestañas de carpeta para los módulos, hojas con renglones,
tinta azul de bolígrafo y **sellos de goma** para los estados. El color del sello dice si algo está pendiente
(solicitadas, programada), vigente (planificadas, en curso), resuelto (atendida, disfrutadas) o anulado
(cancelada, rechazadas).

La pantalla principal es la **agenda del día**: las horas van en el margen, a la izquierda de una línea roja, y
cada renglón es un hueco de 15 minutos. Las pausas del horario partido y el fin de la jornada se marcan en la
hoja. Los huecos que ya pasaron no se ofrecen para agendar.

La tipografía es **Atkinson Hyperlegible**, diseñada para lectores con baja visión. Se instala con el proyecto
(`@fontsource`), no se descarga de internet.

## Pruebas

```powershell
cd frontend
npm test        # Vitest: 11 pruebas
```

| Archivo | Qué prueba |
|---|---|
| `agenda/hoja-dia.spec.ts` | Construcción de la hoja del día: huecos de 15 minutos, pausas, consultas a horas intermedias o fuera del horario, huecos pasados. |
| `core/problema.spec.ts` | Interpretación de los errores 400, 422 y sin conexión, y su colocación en el formulario. |
| `app.spec.ts` | El marco de la aplicación se crea y muestra las pestañas. |

## Requisitos

- **Node.js 22** y npm. Angular 21 se eligió porque Angular 22 pide Node 22.22 o superior.
- Instalar dependencias la primera vez: `npm install` dentro de `frontend/`.

Siguiente: [7. Observaciones del profesor](07-observaciones.md)
