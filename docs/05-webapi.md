# 5. Capa de Presentación: WebApi (`HealthNexus.WebApi`)

API REST con **ASP.NET Core 10** que expone los casos de uso al frontend Angular. No contiene reglas de
negocio: cada acción recibe un DTO, llama a un servicio de Aplicación y devuelve su respuesta. Además sirve los
archivos del frontend compilado, para que la aplicación completa se publique como un solo sitio.

## Estructura

```
HealthNexus.WebApi/
├── Program.cs                       # registro de capas, JSON, errores, CORS, OpenAPI y frontend
├── appsettings.json                 # cadena de conexión y orígenes CORS permitidos
├── wwwroot/                         # frontend compilado (lo genera `ng build`; no está en git)
├── Controllers/                     # un controlador por módulo
└── Errores/
    ├── ManejadorExcepciones.cs      # excepciones → 404 / 422 / 500
    └── RespuestaValidacion.cs       # datos inválidos → 400
```

## Cómo arrancar

```powershell
# 1. Crear la base de datos (una sola vez y tras cada migración nueva)
dotnet ef database update -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure

# 2. Arrancar la API
dotnet run --project src/HealthNexus.WebApi
```

La API queda en **http://localhost:8080**. En desarrollo, **http://localhost:8080/swagger** muestra todos
los endpoints y permite probarlos. El documento OpenAPI está en `/openapi/v1.json`.

Si antes se compiló el frontend (`npm run build` en `frontend/`), la misma dirección **http://localhost:8080**
abre la aplicación Angular. Ver [Frontend: integración con la API](06-frontend.md#integración-con-la-api).

## Endpoints

| Método | Ruta | Caso de uso | Respuesta |
|---|---|---|---|
| **Médicos** | | | |
| GET | `/api/medicos?tipo=Sustituto` | Listar (filtro opcional por tipo) | 200 |
| GET | `/api/medicos/{id}` | Obtener | 200 / 404 |
| POST | `/api/medicos` | Registrar | 201 + `Location` |
| PUT | `/api/medicos/{id}` | Actualizar | 200 |
| PUT | `/api/medicos/{id}/horario` | Reemplazar el horario semanal | 200 |
| GET | `/api/medicos/{id}/agenda?fecha=2026-12-10` | Consultas del día (sin fecha: hoy) | 200 |
| **Personal de apoyo** | | | |
| GET | `/api/personal-apoyo?tipo=Celador` | Listar (filtro opcional por tipo) | 200 |
| GET | `/api/personal-apoyo/{id}` | Obtener | 200 / 404 |
| POST | `/api/personal-apoyo` | Registrar | 201 + `Location` |
| PUT | `/api/personal-apoyo/{id}` | Actualizar | 200 |
| **Pacientes** | | | |
| GET | `/api/pacientes?medicoId=3` | Listar (filtro opcional por médico asignado) | 200 |
| GET | `/api/pacientes/{id}` | Obtener | 200 / 404 |
| POST | `/api/pacientes` | Registrar | 201 + `Location` |
| PUT | `/api/pacientes/{id}` | Actualizar (incluido cambiar de médico) | 200 |
| GET | `/api/pacientes/{id}/consultas` | Historial médico | 200 |
| **Sustituciones** | | | |
| GET | `/api/sustituciones?medicoId=3&soloEnCurso=true` | Historial (filtros opcionales) | 200 |
| POST | `/api/sustituciones` | Iniciar | 201 |
| POST | `/api/sustituciones/{id}/finalizar` | Dar de baja (`{ "fechaBaja": "2026-12-20" }`) | 200 |
| **Vacaciones** | | | |
| GET | `/api/vacaciones?estado=Solicitadas` | Listar (filtro opcional por estado) | 200 |
| POST | `/api/vacaciones` | Solicitar | 201 |
| POST | `/api/vacaciones/{id}/aprobar` | Aprobar → Planificadas | 200 |
| POST | `/api/vacaciones/{id}/rechazar` | Rechazar | 200 |
| POST | `/api/vacaciones/{id}/disfrute` | Registrar como disfrutadas | 200 |
| GET | `/api/empleados/{id}/vacaciones` | Historial por año | 200 |
| **Consultas** | | | |
| POST | `/api/consultas` | Agendar | 201 |
| POST | `/api/consultas/{id}/atencion` | Registrar diagnóstico | 200 |
| POST | `/api/consultas/{id}/cancelar` | Cancelar | 200 |

Los cambios de estado (aprobar, cancelar, finalizar…) son `POST` a una acción con nombre, en lugar de un
`PUT` genérico. Así cada uno pasa por su regla del Dominio. No hay `DELETE`: el historial se conserva.

## Formato de los datos (JSON)

| Tipo | Formato | Ejemplo |
|---|---|---|
| Nombres de campo | camelCase | `numeroColegiado`, `fechaIngreso` |
| Enums del Dominio | texto, no números | `"tipo": "Sustituto"`, `"estado": "Programada"` |
| Día de la semana | nombre en inglés (`DayOfWeek` de .NET) | `"diaSemana": "Monday"` |
| Fecha | `yyyy-MM-dd` | `"fechaIngreso": "2020-01-15"` |
| Hora | `HH:mm:ss` | `"horaInicio": "08:00:00"` |
| Fecha y hora de una consulta | hora local del centro, **sin zona horaria** | `"fechaHora": "2026-12-10T09:30:00"` |

Ejemplo, agendar una consulta:

```http
POST /api/consultas
Content-Type: application/json

{ "pacienteId": 1, "medicoId": 1, "fechaHora": "2026-12-07T09:00:00", "motivo": "Dolor de cabeza" }
```

## Errores

Todos los errores tienen formato **ProblemDetails** (RFC 9457), con los campos `status`, `title` y
`detail`. Así Angular puede tratarlos todos igual y mostrar `detail` al usuario.

| Código | Cuándo | Origen | Ejemplo de `detail` |
|---|---|---|---|
| **400** | Los datos no tienen el formato correcto: campo obligatorio vacío, texto demasiado largo, enum desconocido. Incluye `errors` campo por campo. | Validación de los DTOs ([RespuestaValidacion](../src/HealthNexus.WebApi/Errores/RespuestaValidacion.cs)) | `"errors": { "nif": ["El campo Nif admite como máximo 15 caracteres."] }` |
| **404** | El Id pedido no existe. | `NoEncontradoException` | `Médico con Id 999 no existe.` |
| **422** | Los datos son correctos, pero incumplen una regla del centro de salud. | `ReglaNegocioException` (Dominio, Aplicación o un índice único de la base de datos) | `Dr. Pérez no pasa consulta el lunes 07/12/2026 a las 15:00.` |
| **500** | Error inesperado. El detalle técnico va al log, no al usuario. | Cualquier otra excepción | `Ocurrió un error inesperado…` |

Ejemplo de 400:

```json
{
  "title": "Los datos enviados no son válidos.",
  "status": 400,
  "errors": {
    "nombre": ["El campo Nombre es obligatorio."],
    "tipo": ["El campo Tipo no tiene un valor válido."]
  }
}
```

Las claves de `errors` usan los mismos nombres que el JSON (`nombre`, `[0].diaSemana` en el horario), para que
Angular sepa qué control del formulario marcar. Si el JSON no se puede leer (por ejemplo `"tipo": 1` en
lugar de `"Sustituto"`), la clave empieza por `$.` y el mensaje lo genera .NET en inglés.

### Validación: quién comprueba qué

| Nivel | Qué comprueba | Respuesta |
|---|---|---|
| DTO (atributos `[Required]`, `[StringLength]`, `[Range]`, `[EnumDataType]`) | Formato: obligatorios, longitudes máximas (las mismas que las columnas, ver `Domain/Common/Longitudes.cs`), salario ≥ 0, enums válidos. | 400 |
| Aplicación | Lo que necesita consultar la base de datos: Id existente, NIF y nº de colegiado únicos, médico ocupado a esa hora. | 404 / 422 |
| Dominio | Las reglas del centro: tipos de médico, horario, antigüedad, estados. | 422 |
| Base de datos | Última barrera ante peticiones simultáneas (índices únicos). La Infraestructura convierte el error en una `ReglaNegocioException`. | 422 |

## Archivos del frontend

`Program.cs` sirve el contenido de `wwwroot/` (`UseDefaultFiles` y `UseStaticFiles`). Cualquier ruta que no
empiece por `api/` ni sea un archivo, por ejemplo `/pacientes/3`, devuelve `index.html` (`MapFallbackToFile`)
para que la resuelva el enrutador de Angular. Así se puede recargar la página o abrir un enlace directo. Una ruta
`/api/...` que no existe sigue devolviendo un 404 en formato ProblemDetails.

## CORS

En desarrollo, `ng serve` reenvía las peticiones `/api` a la API (`frontend/proxy.conf.json`), así que para el
navegador todo viene del mismo origen y no hace falta CORS. La política queda configurada para quien llame a la
API directamente desde otro origen (por ejemplo, un frontend publicado aparte). Los orígenes permitidos se
configuran en `appsettings.json`:

```json
"Cors": { "OrigenesPermitidos": [ "http://localhost:4200" ] }
```

## Configuración

| Clave | Valor por defecto | Para qué |
|---|---|---|
| `ConnectionStrings:HealthNexus` | LocalDB, base de datos `HealthNexus` | Conexión de EF Core |
| `Cors:OrigenesPermitidos` | `http://localhost:4200` | Orígenes que pueden llamar a la API directamente |

## Pendiente

- **Autenticación y roles**: hoy cualquiera puede aprobar vacaciones o registrar un diagnóstico.
- **Pruebas automáticas de la API**: los flujos de esta tabla se probaron de punta a punta (con una base de
  datos SQLite en memoria), pero esa prueba no forma parte de la solución.

Siguiente: [6. Capa de Presentación: Frontend](06-frontend.md)
