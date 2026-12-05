using System.ComponentModel.DataAnnotations;
using HealthNexus.Application.Common;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Medicos;

/// <summary>Una franja del horario de consulta.</summary>
public record HorarioDto(
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = MensajesValidacion.ValorNoValido)] DayOfWeek DiaSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFin);

/// <summary>Datos que llegan para registrar o actualizar un médico.</summary>
public record MedicoRequest(
    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Nombre, ErrorMessage = MensajesValidacion.Longitud)]
    string Nombre,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Direccion, ErrorMessage = MensajesValidacion.Longitud)]
    string Direccion,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Telefono, ErrorMessage = MensajesValidacion.Longitud)]
    string Telefono,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Municipio, ErrorMessage = MensajesValidacion.Longitud)]
    string Municipio,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Provincia, ErrorMessage = MensajesValidacion.Longitud)]
    string Provincia,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.CodigoPostal, ErrorMessage = MensajesValidacion.Longitud)]
    string CodigoPostal,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.Nif, ErrorMessage = MensajesValidacion.Longitud)]
    string Nif,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.NumeroSeguridadSocial, ErrorMessage = MensajesValidacion.Longitud)]
    string NumeroSeguridadSocial,

    DateOnly FechaIngreso,

    [Range(0, 9_999_999_999.99, ErrorMessage = MensajesValidacion.Rango)]
    decimal Salario,

    [Required(ErrorMessage = MensajesValidacion.Obligatorio)]
    [StringLength(Longitudes.NumeroColegiado, ErrorMessage = MensajesValidacion.Longitud)]
    string NumeroColegiado,

    [EnumDataType(typeof(TipoMedico), ErrorMessage = MensajesValidacion.ValorNoValido)]
    TipoMedico Tipo);

/// <summary>Datos que se devuelven de un médico.</summary>
public record MedicoResponse(
    int Id,
    string Nombre,
    string Direccion,
    string Telefono,
    string Municipio,
    string Provincia,
    string CodigoPostal,
    string Nif,
    string NumeroSeguridadSocial,
    DateOnly FechaIngreso,
    decimal Salario,
    string NumeroColegiado,
    TipoMedico Tipo,
    bool EstaRealizandoSustitucion,
    List<HorarioDto> Horarios)
{
    public static MedicoResponse Desde(Medico m) => new(
        m.Id, m.Nombre, m.Direccion, m.Telefono, m.Municipio, m.Provincia, m.CodigoPostal,
        m.Nif, m.NumeroSeguridadSocial, m.FechaIngreso, m.Salario, m.NumeroColegiado, m.Tipo,
        m.EstaRealizandoSustitucion,
        m.Horarios
            .OrderBy(h => h.DiaSemana).ThenBy(h => h.HoraInicio)
            .Select(h => new HorarioDto(h.DiaSemana, h.HoraInicio, h.HoraFin))
            .ToList());
}
