using System.Text.Json.Serialization;
using HealthNexus.Application;
using HealthNexus.Infrastructure;
using HealthNexus.WebApi.Errores;

const string PoliticaCorsAngular = "Angular";

var builder = WebApplication.CreateBuilder(args);

// Capas internas: casos de uso (Aplicación) y base de datos (Infraestructura).
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers(opciones =>
        // Los campos obligatorios se marcan con [Required] en los DTOs. Sin esto, un JSON ilegible añadiría
        // además el error "The datos field is required.", que no aporta nada.
        opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    // Los enums viajan como texto ("Sustituto", "Programada"), no como números.
    .AddJsonOptions(opciones =>
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)))
    // Respuesta 400 cuando los datos no pasan la validación de los DTOs (ver RespuestaValidacion).
    .ConfigureApiBehaviorOptions(opciones =>
        opciones.InvalidModelStateResponseFactory = RespuestaValidacion.Crear);

// Errores con formato ProblemDetails (ver ManejadorExcepciones).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();

builder.Services.AddOpenApi();

// Durante el desarrollo, `ng serve` reenvía /api a esta API (proxy.conf.json), así que el navegador no necesita CORS.
// Esta política queda para quien llame a la API directamente desde otro origen (por defecto http://localhost:4200).
var origenesPermitidos = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
builder.Services.AddCors(opciones =>
    opciones.AddPolicy(PoliticaCorsAngular, politica =>
        politica.WithOrigins(origenesPermitidos).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones => opciones.SwaggerEndpoint("/openapi/v1.json", "HealthNexus API"));
}

app.UseCors(PoliticaCorsAngular);

// Frontend compilado: `ng build` lo deja en wwwroot. Así la API y la aplicación Angular se publican juntas.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// Cualquier ruta que no sea de la API ni un archivo (p. ej. /pacientes/3) la resuelve el enrutador de Angular.
app.MapFallbackToFile("{*ruta:regex(^(?!api/).*$)}", "index.html");

app.Run();
