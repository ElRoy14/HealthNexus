# 1. Arquitectura general

HealthNexus está organizado con **Clean Architecture**: el código se divide en capas y las dependencias solo
apuntan hacia el centro (hacia el Dominio). Así las reglas del centro de salud no dependen de la base de datos,
del framework web ni del frontend.

```mermaid
flowchart LR
    NG["Frontend Angular<br/>frontend/"] -- "HTTP / JSON (/api)" --> P
    P["Presentación<br/>HealthNexus.WebApi<br/>(API REST)"] --> A["Aplicación<br/>HealthNexus.Application"]
    P -. "solo registra AddInfrastructure()" .-> I
    I["Infraestructura<br/>HealthNexus.Infrastructure<br/>(EF Core + SQL Server)"] --> A
    A --> D["Dominio<br/>HealthNexus.Domain"]
```

| Capa | Proyecto | Qué contiene | Estado |
|---|---|---|---|
| Dominio | `HealthNexus.Domain` | Entidades, enums y **reglas de negocio** | Completo |
| Aplicación | `HealthNexus.Application` | **Casos de uso** (servicios), DTOs e **interfaces** de repositorio | Completo |
| Infraestructura | `HealthNexus.Infrastructure` | `DbContext`, configuración de tablas, **repositorios** y migraciones | Completo |
| Presentación (API) | `HealthNexus.WebApi` | **Controladores REST**, traducción de errores a HTTP, Swagger; sirve también el frontend compilado | Completo |
| Presentación (frontend) | `frontend/` (Angular 21) | Pantallas que consumen la API | Completo ([ver Frontend](06-frontend.md)) |

## La regla de dependencias

- **Dominio** no depende de nadie. Una clase como `Medico` se puede usar y probar con un simple `new`.
- **Aplicación** depende solo del Dominio. Define **qué** necesita guardar o leer (`IMedicoRepository`,
  `IUnitOfWork`), pero no **cómo**.
- **Infraestructura** implementa esas interfaces con Entity Framework Core y SQL Server
  ([ver capa de Infraestructura](04-infraestructura.md)).
- **Presentación** (WebApi) recibe las peticiones HTTP y llama a los servicios de Aplicación
  ([ver WebApi](05-webapi.md)). El **frontend** Angular solo conoce la API: pide y envía JSON a `/api/...`
  ([ver Frontend](06-frontend.md)). Solo conoce la Infraestructura para registrarla al arrancar
  (`AddInfrastructure()`); los controladores nunca usan el `DbContext` ni los repositorios.

## Cómo trabajan juntos Aplicación y Dominio

Ejemplo: **agendar una consulta** ([ConsultaService.cs](../src/HealthNexus.Application/Consultas/ConsultaService.cs)).

```mermaid
sequenceDiagram
    participant UI as ConsultasController (WebApi)
    participant S as ConsultaService (Aplicación)
    participant R as Interfaces de repositorio
    participant D as Consulta / Medico (Dominio)

    UI->>S: AgendarAsync(datos)
    S->>R: BuscarPaciente, BuscarMedico
    S->>D: Consulta.Agendar(paciente, medico, fechaHora, motivo, ahora)
    Note over D: ¿fecha futura? ¿dentro del horario?<br/>¿si es sustituto, está activo?
    S->>R: ¿el médico ya tiene consulta a esa hora?
    S->>R: Agregar(consulta) y GuardarCambiosAsync()
    S-->>UI: ConsultaResponse
```

1. Quien llama envía un **DTO** con datos simples.
2. El servicio de Aplicación **orquesta**: busca lo necesario, le pide al Dominio que decida y guarda.
3. El Dominio **decide**: si una regla se incumple lanza `ReglaNegocioException` y no se guarda nada.

## Errores

| Excepción | Capa | Cuándo | Respuesta HTTP |
|---|---|---|---|
| — | WebApi | Los datos no tienen el formato correcto (campo vacío, texto demasiado largo…) | 400 |
| `NoEncontradoException` | Aplicación | El Id pedido no existe | 404 |
| `ReglaNegocioException` | Dominio | Se incumple una regla (un titular intenta sustituir, vacaciones sin antigüedad, consulta fuera de horario…). También la lanza la Infraestructura si la base de datos rechaza un dato duplicado. | 422 |
| Cualquier otra | — | Error inesperado | 500 |

## Estructura de carpetas

```
HealthNexus.sln
├── docs/                              # esta documentación
├── frontend/                          # aplicación Angular (ver 06-frontend.md)
│   ├── src/app/core/                  # cliente de la API, modelos, errores, fechas
│   ├── src/app/shared/                # componentes reutilizables (panel, sello, campos de persona)
│   ├── src/app/<módulo>/              # agenda, pacientes, medicos, personal, sustituciones, vacaciones
│   └── proxy.conf.json                # en desarrollo, reenvía /api a la WebApi
├── src/
│   ├── HealthNexus.Domain/
│   │   ├── Common/                    # EntidadBase, ReglaNegocioException, Dias, Longitudes
│   │   ├── Entities/                  # Persona, Empleado, Medico, PersonalApoyo, Paciente,
│   │   │                              # HorarioConsulta, Sustitucion, PeriodoVacaciones, Consulta
│   │   └── Enums/                     # TipoMedico, TipoPersonalApoyo, EstadoVacaciones, EstadoConsulta
│   ├── HealthNexus.Application/
│   │   ├── Interfaces/                # I*Repository, IUnitOfWork
│   │   ├── Common/                    # NoEncontradoException, MensajesValidacion
│   │   ├── Medicos/ PersonalDeApoyo/ Pacientes/ Sustituciones/ Vacaciones/ Consultas/
│   │   │                              # cada carpeta: un servicio + sus DTOs
│   │   └── DependencyInjection.cs     # AddApplication()
│   ├── HealthNexus.Infrastructure/
│   │   ├── Persistence/               # HealthNexusDbContext, Configurations/, Migrations/
│   │   ├── Repositories/              # implementación de cada I*Repository
│   │   └── DependencyInjection.cs     # AddInfrastructure()
│   └── HealthNexus.WebApi/
│       ├── Controllers/               # un controlador REST por módulo
│       ├── Errores/                   # excepciones y validación → respuestas HTTP (ProblemDetails)
│       ├── wwwroot/                   # frontend compilado por `ng build` (no se sube al repositorio)
│       └── Program.cs                 # registro de capas, JSON, CORS, OpenAPI/Swagger, archivos del frontend
└── tests/
    ├── HealthNexus.Domain.Tests/      # pruebas de las reglas de negocio
    └── HealthNexus.Application.Tests/ # vacía
```

Siguiente: [2. Capa de Dominio](02-dominio.md)
