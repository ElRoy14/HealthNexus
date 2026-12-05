# Explicación del proyecto HealthNexus

Este documento explica cómo está hecho HealthNexus y cómo ponerlo en marcha. Los documentos 1 a 7 detallan cada
capa; aquí se ve el conjunto.

## Qué es

HealthNexus gestiona un centro de salud: médicos y su horario de consulta, personal de apoyo, pacientes,
sustituciones entre médicos, vacaciones del personal y consultas con su diagnóstico. Lo usa el personal del
centro desde el navegador.

## Las piezas

| Pieza | Tecnología | Responsabilidad |
|---|---|---|
| **Frontend** (`frontend/`) | Angular 21 | Pantallas y formularios. Pide y envía datos a la API en JSON. |
| **WebApi** (`src/HealthNexus.WebApi`) | ASP.NET Core 10 | Recibe las peticiones HTTP, llama al caso de uso y traduce el resultado o el error a una respuesta HTTP. Sirve también el frontend compilado. |
| **Aplicación** (`src/HealthNexus.Application`) | C# | Casos de uso: busca lo necesario, pide al Dominio que decida y guarda. |
| **Dominio** (`src/HealthNexus.Domain`) | C# | Entidades y **reglas de negocio** del centro de salud. No depende de nada. |
| **Infraestructura** (`src/HealthNexus.Infrastructure`) | EF Core 10 | Base de datos SQL Server: tablas, repositorios y migraciones. |
| **Base de datos** | SQL Server (LocalDB) | Guarda todo. Se crea con la migración `Inicial`. |

Las dependencias solo apuntan hacia el Dominio (Clean Architecture). Por eso las reglas se pueden probar sin base
de datos ni servidor web, y cambiar de base de datos solo afectaría a la Infraestructura.

## El recorrido de una petición

Ejemplo: la recepcionista abre la agenda del Dr. Pérez y agenda una consulta para el lunes a las 9:30.

```mermaid
sequenceDiagram
    actor U as Recepcionista
    participant F as Frontend (Agenda)
    participant W as WebApi (ConsultasController)
    participant A as Aplicación (ConsultaService)
    participant D as Dominio (Consulta, Medico)
    participant I as Infraestructura (EF Core)
    participant DB as SQL Server

    U->>F: Pulsa el hueco de las 9:30 y rellena el motivo
    F->>W: POST /api/consultas { pacienteId, medicoId, fechaHora, motivo }
    W->>W: Valida el formato del JSON (obligatorios, longitudes)
    W->>A: AgendarAsync(datos)
    A->>I: Buscar paciente y médico (con su horario)
    I->>DB: SELECT
    A->>D: Consulta.Agendar(paciente, medico, fechaHora, motivo, ahora)
    Note over D: ¿Es una fecha futura?<br/>¿El médico pasa consulta a esa hora?<br/>¿Si es sustituto, está activo?
    A->>I: ¿El médico ya tiene una consulta a esa hora?
    A->>I: Agregar y GuardarCambiosAsync()
    I->>DB: INSERT INTO Consultas
    A-->>W: ConsultaResponse
    W-->>F: 201 Created + JSON de la consulta
    F-->>U: El hueco aparece ocupado con el sello "Programada"
```

Si una regla falla, por ejemplo el médico no pasa consulta los lunes por la tarde, el Dominio lanza una
`ReglaNegocioException`, no se guarda nada y la respuesta es:

```json
{ "status": 422, "title": "Regla de negocio incumplida", "detail": "Dr. Pérez no pasa consulta el lunes 07/12/2026 a las 15:00." }
```

El frontend muestra ese `detail` en el formulario tal cual. Si el problema es de formato (un campo vacío, un texto
demasiado largo), la respuesta es un 400 con un mensaje para cada campo, y cada uno aparece bajo su control.

| Código | Significa | Quién lo decide |
|---|---|---|
| 400 | Datos con formato incorrecto | WebApi (atributos de validación de los DTOs) |
| 404 | El registro no existe | Aplicación |
| 422 | Datos correctos que incumplen una regla del centro | Dominio, Aplicación o un índice único de la base de datos |
| 500 | Error inesperado | — |

## Cómo se integran el frontend y la API

El frontend llama siempre a la dirección relativa `/api`. Hay dos formas de ejecutarlo:

- **Desarrollo:** `ng serve` (puerto 4200) muestra el frontend y reenvía cada petición `/api` a la WebApi
  (puerto 8080), según `frontend/proxy.conf.json`. Los cambios del frontend se ven al guardar.
- **Publicado:** `npm run build` compila el frontend dentro de `src/HealthNexus.WebApi/wwwroot`. La WebApi
  sirve entonces la aplicación completa en un solo puerto (8080): `/api/...` va a los controladores y el resto
  de rutas a Angular.

En los dos casos el navegador ve un único sitio, así que no hay problemas de CORS ni direcciones que cambiar.
Detalle en [Frontend: integración con la API](06-frontend.md#integración-con-la-api).

## Cómo ponerlo en marcha

### Requisitos

| Herramienta | Versión | Para qué |
|---|---|---|
| .NET SDK | 10 | Compilar y ejecutar la API |
| Visual Studio | 2026 (opcional) | VS 2022 no soporta .NET 10 |
| SQL Server | LocalDB basta | Base de datos |
| `dotnet-ef` | 10 | Crear la base de datos (`dotnet tool install --global dotnet-ef`) |
| Node.js y npm | Node 22 | Compilar y ejecutar el frontend |

### Primera vez

Desde la raíz del repositorio:

```powershell
# 1. Crear la base de datos HealthNexus en LocalDB
dotnet ef database update -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure

# 2. Instalar las dependencias del frontend
cd frontend
npm install
cd ..
```

Para usar otro SQL Server, se cambia `ConnectionStrings:HealthNexus` en
`src/HealthNexus.WebApi/appsettings.json` y, para el paso 1, se define la variable de entorno
`HEALTHNEXUS_CONNECTION` con la misma cadena.

### Opción A: desarrollo (dos terminales)

```powershell
# Terminal 1: la API en http://localhost:8080 (Swagger en /swagger)
dotnet run --project src/HealthNexus.WebApi

# Terminal 2: el frontend en http://localhost:4200
cd frontend
npm start
```

Se abre **http://localhost:4200**.

### Opción B: todo junto (una terminal)

```powershell
cd frontend
npm run build      # deja el frontend en src/HealthNexus.WebApi/wwwroot
cd ..
dotnet run --project src/HealthNexus.WebApi
```

Se abre **http://localhost:8080**.

En Visual Studio: abrir `HealthNexus.sln`, marcar `HealthNexus.WebApi` como proyecto de inicio y pulsar F5.
Abre Swagger; si antes se ejecutó `npm run build`, la aplicación está en la raíz del mismo puerto.

### Primeros pasos en la aplicación

La base de datos empieza vacía. Para ver la agenda funcionando:

1. **Médicos → Nuevo médico**: registrar un médico titular con fecha de ingreso de hace más de un año.
2. En su ficha, **definir el horario**: por ejemplo, lunes a viernes de 08:00 a 14:00.
3. **Pacientes → Nuevo paciente**: registrarlo con ese médico asignado.
4. **Agenda**: elegir el médico y un día con horario, pulsar un hueco libre y agendar la consulta.
5. Pulsar la consulta para registrar el diagnóstico. Aparece en el historial de la ficha del paciente.

## Pruebas

```powershell
dotnet test              # 23 pruebas de las reglas del Dominio
cd frontend; npm test    # 11 pruebas del frontend (Vitest)
```

Además, todos los endpoints se probaron de punta a punta durante el desarrollo, y la integración se comprobó con
la base de datos SQL Server real: el frontend servido por la API, las rutas de Angular al recargar la página y
las peticiones `/api` a través del proxy de `ng serve`.

## Estado y siguientes pasos

| Capa | Estado |
|---|---|
| Dominio, Aplicación, Infraestructura, WebApi | Completas |
| Frontend | Completo: las seis secciones, conectado a la API |

Pendiente para una siguiente etapa:

- **Usuarios y roles**: hoy cualquiera puede aprobar vacaciones o registrar un diagnóstico.
- **Pruebas automáticas** de la Aplicación y de la API (el proyecto `HealthNexus.Application.Tests` está vacío).
- Las simplificaciones descritas en [Observaciones](07-observaciones.md#simplificaciones-conscientes-posibles-mejoras):
  duración de las consultas, límite de días de vacaciones por año y quién aprueba.

## Índice de la documentación

1. [Arquitectura general](01-arquitectura.md)
2. [Capa de Dominio](02-dominio.md)
3. [Capa de Aplicación](03-aplicacion.md)
4. [Capa de Infraestructura](04-infraestructura.md)
5. [Capa de Presentación: WebApi](05-webapi.md)
6. [Capa de Presentación: Frontend](06-frontend.md)
7. [Observaciones del profesor](07-observaciones.md)
