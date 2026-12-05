# 4. Capa de Infraestructura (`HealthNexus.Infrastructure`)

Implementa las interfaces que declara la Aplicación (`IUnitOfWork` y los seis repositorios) con
**Entity Framework Core 10** y **SQL Server**. Es la única capa que sabe que existe una base de datos.

## Estructura

```
HealthNexus.Infrastructure/
├── DependencyInjection.cs            # AddInfrastructure(configuration)
├── Persistence/
│   ├── HealthNexusDbContext.cs       # DbContext + IUnitOfWork
│   ├── HealthNexusDbContextFactory.cs# solo para `dotnet ef` (migraciones)
│   ├── Configurations/               # una clase por entidad: tablas, columnas, relaciones, índices
│   └── Migrations/                   # migración "Inicial"
└── Repositories/                     # una clase por interfaz de Application/Interfaces
```

## Modelo de la base de datos

```mermaid
erDiagram
    Empleados ||--o| Medicos : "es (TPT)"
    Empleados ||--o| PersonalApoyo : "es (TPT)"
    Empleados ||--o{ PeriodosVacaciones : "solicita"
    Medicos ||--o{ HorariosConsulta : "pasa consulta"
    Medicos ||--o{ Sustituciones : "sustituye (MedicoSustitutoId)"
    Medicos ||--o{ Sustituciones : "es sustituido (MedicoSustituidoId)"
    Medicos ||--o{ Pacientes : "le corresponden"
    Medicos ||--o{ Consultas : "atiende"
    Pacientes ||--o{ Consultas : "historial"

    Empleados {
        int Id PK
        nvarchar Nombre
        nvarchar Direccion
        nvarchar Telefono
        nvarchar CodigoPostal
        nvarchar Nif UK
        nvarchar NumeroSeguridadSocial
        nvarchar Municipio
        nvarchar Provincia
        date FechaIngreso
        decimal Salario "CHECK >= 0"
    }
    Medicos {
        int Id PK, FK
        nvarchar NumeroColegiado UK
        int Tipo "TipoMedico"
    }
    PersonalApoyo {
        int Id PK, FK
        int Tipo "TipoPersonalApoyo"
    }
    Pacientes {
        int Id PK
        int MedicoId FK
        nvarchar Nombre
        nvarchar Direccion
        nvarchar Telefono
        nvarchar CodigoPostal
        nvarchar Nif UK
        nvarchar NumeroSeguridadSocial
    }
    HorariosConsulta {
        int Id PK
        int MedicoId FK
        int DiaSemana
        time HoraInicio "CHECK < HoraFin"
        time HoraFin
    }
    Sustituciones {
        int Id PK
        int MedicoSustitutoId FK
        int MedicoSustituidoId FK
        date FechaAlta
        date FechaBaja "NULL = en curso"
    }
    PeriodosVacaciones {
        int Id PK
        int EmpleadoId FK
        date FechaSolicitud
        date FechaInicio
        date FechaFin "CHECK >= FechaInicio"
        int Estado "EstadoVacaciones"
    }
    Consultas {
        int Id PK
        int PacienteId FK
        int MedicoId FK
        datetime2 FechaHora
        nvarchar Motivo
        nvarchar Diagnostico "NULL hasta atender"
        nvarchar Observaciones
        int Estado "EstadoConsulta"
    }
```

Los enums se guardan como enteros con los valores que tienen en el Dominio (por ejemplo `TipoMedico.Sustituto = 3`).
`DiaSemana` usa `DayOfWeek` de .NET (0 = domingo … 6 = sábado).

## Decisiones del modelo

| Decisión | Por qué |
|---|---|
| **Herencia en tablas separadas (TPT)**: `Empleados` + `Medicos` + `PersonalApoyo`, unidas por el mismo `Id`. | Las tablas que deben apuntar a un médico (horarios, sustituciones, pacientes, consultas) tienen su clave foránea hacia `Medicos`, así la base de datos impide asignarle un paciente a un celador. Además no quedan columnas vacías (un ATS no tiene nº de colegiado). |
| **`Persona` no tiene tabla**: sus columnas se repiten en `Empleados` y `Pacientes`. | Empleados y pacientes no comparten relaciones, y en tablas separadas un empleado puede ser también paciente con el mismo NIF. |
| **Sin borrado en cascada** (`NO ACTION`) en vacaciones, sustituciones, pacientes y consultas. | El enunciado pide conservar el historial. Además, `Consultas` tiene dos caminos hacia `Medicos` (directo y a través de `Pacientes`), y SQL Server no admite dos cascadas que lleguen a la misma tabla. |
| **Cascada solo en `HorariosConsulta`**. | `Medico.DefinirHorario` reemplaza las franjas, y EF debe borrar las que se quitan. |
| **Longitudes máximas** en todos los textos (`Nif` 15, `Nombre` 150, `Motivo` 500, `Diagnostico` 2000…), definidas una sola vez en `Domain/Common/Longitudes.cs`. | SQL Server no admite índices únicos sobre `nvarchar(max)`, y así la base de datos rechaza datos desproporcionados. La validación de los DTOs usa las mismas constantes, así que un texto demasiado largo se rechaza con un 400 antes de llegar a la base de datos. |
| `Salario` como `decimal(12,2)`. | Dinero con 2 decimales y sin errores de redondeo. |

## Reglas que también protege la base de datos

El Dominio y la Aplicación ya validan estas reglas. La base de datos las vuelve a comprobar como última barrera,
por ejemplo si dos usuarios hacen lo mismo al mismo tiempo.

| Regla | Restricción |
|---|---|
| NIF único entre empleados y entre pacientes; nº de colegiado único. | `IX_Empleados_Nif`, `IX_Pacientes_Nif`, `IX_Medicos_NumeroColegiado` (únicos) |
| Un médico no tiene dos consultas programadas a la misma hora (las canceladas no cuentan). | `IX_Consultas_MedicoHoraProgramada`: único sobre `(MedicoId, FechaHora)` donde `Estado = 1` |
| Un sustituto hace una sola sustitución a la vez. | `IX_Sustituciones_SustitutoEnCurso`: único sobre `MedicoSustitutoId` donde `FechaBaja IS NULL` |
| Un médico tiene como máximo un sustituto a la vez. | `IX_Sustituciones_SustituidoEnCurso`: único sobre `MedicoSustituidoId` donde `FechaBaja IS NULL` |
| Un médico no se sustituye a sí mismo; la baja no es anterior al alta. | `CK_Sustituciones_MedicosDistintos`, `CK_Sustituciones_Fechas` |
| Franja de horario con inicio anterior al fin; vacaciones con fin ≥ inicio; salario ≥ 0. | `CK_HorariosConsulta_Horas`, `CK_PeriodosVacaciones_Fechas`, `CK_Empleados_Salario` |

Si se repite un valor de un índice único, `HealthNexusDbContext.GuardarCambiosAsync` convierte el error de
SQL Server en una `ReglaNegocioException` con un mensaje claro ("Ya existe un empleado con ese NIF."), y el
usuario recibe el mismo tipo de error que con las demás reglas (422 en la WebApi). Si se incumple una
restricción `CHECK`, EF Core lanza `DbUpdateException` (error 500). No debería ocurrir, porque el Dominio
comprueba esas mismas condiciones antes de guardar.

## Repositorios: qué carga cada uno

Las reglas del Dominio trabajan con las colecciones que tienen en memoria, así que cada repositorio carga
(`Include`) exactamente lo que esas reglas necesitan. Si faltara una, la regla daría un resultado incorrecto
sin avisar: por ejemplo, sin `SustitucionesRealizadas`, `EstaRealizandoSustitucion` sería siempre falso.

| Método | Carga | Lo necesita |
|---|---|---|
| `MedicoRepository.ObtenerAsync` | `Horarios`, `SustitucionesRealizadas`, `SustitucionesRecibidas` | `PasaConsultaEn`, `IniciarSustitucion`, `EstaRealizandoSustitucion`, `EstaSiendoSustituido` |
| `MedicoRepository.ListarAsync` | `Horarios`, `SustitucionesRealizadas` | `MedicoResponse` (horario y si está sustituyendo) |
| `EmpleadoRepository.ObtenerConVacacionesAsync` | `Vacaciones` | `SolicitarVacaciones` (revisar solapes) y el historial anual |
| `EmpleadoRepository.ObtenerVacacionesAsync` | `Empleado` | Nombre en `PeriodoVacacionesResponse` |
| `EmpleadoRepository.ListarVacacionesAsync` | `Empleado` | Bandeja de vacaciones (filtrada por estado) |
| `PacienteRepository` | `Medico` | Nombre del médico asignado en `PacienteResponse` |
| `SustitucionRepository` | `MedicoSustituto`, `MedicoSustituido` | Nombres en `SustitucionResponse` |
| `ConsultaRepository` | `Paciente`, `Medico` | Nombres en `ConsultaResponse` |

Los listados se leen con `AsNoTracking()` (solo lectura). Los métodos `Obtener…` devuelven entidades con
seguimiento de cambios, porque el servicio las modifica y luego llama a `GuardarCambiosAsync()`.

## Unidad de trabajo

`HealthNexusDbContext` implementa `IUnitOfWork`. Todos los repositorios de una misma petición comparten la
misma instancia del contexto (registro *scoped*), y `GuardarCambiosAsync()` guarda todos los cambios en una
sola transacción. Por eso `ISustitucionRepository` no necesita `Agregar`: la sustitución que crea
`medico.IniciarSustitucion(...)` se guarda junto con el médico.

## Registro

```csharp
builder.Services.AddApplication().AddInfrastructure(builder.Configuration);
```

`AddInfrastructure` lee la cadena de conexión **`ConnectionStrings:HealthNexus`**. Si no existe, lanza un
error al arrancar. La WebApi la define en su `appsettings.json` (ver [WebApi](05-webapi.md#configuración)).

## Migraciones

La migración **`Inicial`** está en `Persistence/Migrations`. Cada integrante la aplica una vez en su propio
SQL Server para crear la base de datos. Comandos (desde la raíz de la solución):

```powershell
# Ver el SQL que ejecutaría la migración, sin tocar la base de datos
dotnet ef migrations script -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure

# Aplicarla (crea la base de datos HealthNexus en LocalDB)
dotnet ef database update -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure

# Tras cambiar una entidad o una configuración: crear una nueva migración
dotnet ef migrations add <Nombre> -p src/HealthNexus.Infrastructure -s src/HealthNexus.Infrastructure -o Persistence/Migrations
```

Las herramientas usan `HealthNexusDbContextFactory`, que se conecta a
`(localdb)\MSSQLLocalDB` (base de datos `HealthNexus`). Para usar otro servidor, se define antes la variable de
entorno `HEALTHNEXUS_CONNECTION` con la cadena de conexión. Requiere la herramienta `dotnet-ef` 10
(`dotnet tool install --global dotnet-ef`).

Siguiente: [5. Capa de Presentación: WebApi](05-webapi.md)
