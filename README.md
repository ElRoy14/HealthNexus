# HealthNexus — Gestión de un centro de salud

Proyecto de **IDS-334 Lenguaje de Programación III** (Equipo 2). Gestiona la información de los médicos, el resto del
personal y los pacientes de un centro de salud: horarios de consulta, sustituciones entre médicos, vacaciones del
personal y consultas con su diagnóstico.

Backend en **C# / .NET 10** organizado con **Clean Architecture** y frontend en **Angular 21**, conectados por una
API REST.

**Para empezar, lee la [explicación del proyecto](docs/00-explicacion-del-proyecto.md)**: las piezas, cómo viaja una
petición desde la pantalla hasta la base de datos y cómo ponerlo en marcha.

## Qué resuelve

| Módulo | Funcionalidad |
|---|---|
| Médicos | Alta y modificación (titular, interino o sustituto), nº de colegiado y horario de consulta distinto cada día. |
| Personal de apoyo | ATS, ATS de zona, auxiliares de enfermería, celadores y administrativos. |
| Pacientes | Datos personales y médico que les corresponde. |
| Sustituciones | Qué sustituto cubre a qué titular o interino, con fechas de alta y baja. El historial se conserva. |
| Vacaciones | Solicitud → aprobación → disfrute, para todo el personal, con antigüedad mínima de 1 año e historial por año. |
| Consultas | El paciente agenda con un médico dentro de su horario y el médico registra el diagnóstico (historial médico). |

## Estado del proyecto

| Capa | Proyecto | Estado |
|---|---|---|
| Dominio | `HealthNexus.Domain` | Completo |
| Aplicación | `HealthNexus.Application` | Completo: 6 servicios de casos de uso y sus interfaces |
| Infraestructura | `HealthNexus.Infrastructure` | Completo: EF Core + SQL Server, 6 repositorios y la migración inicial |
| Presentación (API) | `HealthNexus.WebApi` | Completo: 6 controladores REST, errores ProblemDetails y Swagger; sirve el frontend compilado |
| Presentación (frontend) | `frontend/` | Completo: Angular 21, seis secciones conectadas a la API |

## Documentación

0. [**Explicación del proyecto**](docs/00-explicacion-del-proyecto.md): visión de conjunto, integración y puesta en marcha.
1. [Arquitectura general](docs/01-arquitectura.md): capas, regla de dependencias y cómo colaboran.
2. [Capa de Dominio](docs/02-dominio.md): entidades, jerarquía y reglas de negocio.
3. [Capa de Aplicación](docs/03-aplicacion.md): casos de uso, interfaces y DTOs.
4. [Capa de Infraestructura](docs/04-infraestructura.md): modelo de la base de datos, repositorios y migraciones.
5. [Capa de Presentación: WebApi](docs/05-webapi.md): endpoints, formato JSON, errores y cómo arrancar.
6. [Capa de Presentación: Frontend](docs/06-frontend.md): pantallas, cliente de la API e integración.
7. [Observaciones del profesor](docs/07-observaciones.md): cómo se atendió cada una.

## Puesta en marcha

Requisitos: **.NET SDK 10**, **SQL Server** (LocalDB basta), la herramienta **`dotnet-ef` 10** y **Node.js 22**.
En Visual Studio hace falta la versión 2026 (VS 2022 no soporta .NET 10).

```powershell
# Primera vez: crear la base de datos e instalar el frontend
dotnet ef database update -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure
cd frontend; npm install; cd ..

# Desarrollo: dos terminales
dotnet run --project src/HealthNexus.WebApi     # API en http://localhost:8080 (Swagger en /swagger)
cd frontend; npm start                          # aplicación en http://localhost:4200

# O todo junto en http://localhost:8080
cd frontend; npm run build; cd ..
dotnet run --project src/HealthNexus.WebApi
```

Pruebas: `dotnet test` (reglas del Dominio) y `npm test` dentro de `frontend/`.
