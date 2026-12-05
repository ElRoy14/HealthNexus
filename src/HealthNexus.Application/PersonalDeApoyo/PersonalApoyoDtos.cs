using System.ComponentModel.DataAnnotations;
using HealthNexus.Application.Common;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.PersonalDeApoyo;

/// <summary>Datos que llegan para registrar o actualizar un ATS, ATS de zona, auxiliar, celador o administrativo.</summary>
public record PersonalApoyoRequest(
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

    [EnumDataType(typeof(TipoPersonalApoyo), ErrorMessage = MensajesValidacion.ValorNoValido)]
    TipoPersonalApoyo Tipo);

/// <summary>Datos que se devuelven de un empleado de apoyo.</summary>
public record PersonalApoyoResponse(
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
    TipoPersonalApoyo Tipo)
{
    public static PersonalApoyoResponse Desde(PersonalApoyo e) => new(
        e.Id, e.Nombre, e.Direccion, e.Telefono, e.Municipio, e.Provincia, e.CodigoPostal,
        e.Nif, e.NumeroSeguridadSocial, e.FechaIngreso, e.Salario, e.Tipo);
}
