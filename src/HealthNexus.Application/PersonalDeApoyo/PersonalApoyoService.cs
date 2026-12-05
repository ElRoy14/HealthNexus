using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.PersonalDeApoyo;

/// <summary>Casos de uso del personal que no es médico: registrar, actualizar y consultar.</summary>
public class PersonalApoyoService
{
    private readonly IPersonalApoyoRepository _personal;
    private readonly IEmpleadoRepository _empleados;
    private readonly IUnitOfWork _unitOfWork;

    public PersonalApoyoService(IPersonalApoyoRepository personal, IEmpleadoRepository empleados, IUnitOfWork unitOfWork)
    {
        _personal = personal;
        _empleados = empleados;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PersonalApoyoResponse>> ListarAsync(TipoPersonalApoyo? tipo = null)
    {
        var personal = await _personal.ListarAsync(tipo);
        return personal.Select(PersonalApoyoResponse.Desde).ToList();
    }

    public async Task<PersonalApoyoResponse> ObtenerAsync(int id)
    {
        var empleado = await BuscarEmpleadoAsync(id);
        return PersonalApoyoResponse.Desde(empleado);
    }

    public async Task<PersonalApoyoResponse> RegistrarAsync(PersonalApoyoRequest datos)
    {
        await ValidarNifAsync(datos.Nif, null);

        var empleado = new PersonalApoyo();
        CopiarDatos(datos, empleado);

        _personal.Agregar(empleado);
        await _unitOfWork.GuardarCambiosAsync();
        return PersonalApoyoResponse.Desde(empleado);
    }

    public async Task<PersonalApoyoResponse> ActualizarAsync(int id, PersonalApoyoRequest datos)
    {
        var empleado = await BuscarEmpleadoAsync(id);
        await ValidarNifAsync(datos.Nif, id);

        CopiarDatos(datos, empleado);
        await _unitOfWork.GuardarCambiosAsync();
        return PersonalApoyoResponse.Desde(empleado);
    }

    private async Task<PersonalApoyo> BuscarEmpleadoAsync(int id)
    {
        var empleado = await _personal.ObtenerAsync(id);
        if (empleado is null)
            throw new NoEncontradoException("Empleado", id);
        return empleado;
    }

    private async Task ValidarNifAsync(string nif, int? id)
    {
        if (await _empleados.NifEnUsoAsync(nif, id))
            throw new ReglaNegocioException($"Ya existe un empleado con el NIF {nif}.");
    }

    private static void CopiarDatos(PersonalApoyoRequest datos, PersonalApoyo empleado)
    {
        empleado.Nombre = datos.Nombre;
        empleado.Direccion = datos.Direccion;
        empleado.Telefono = datos.Telefono;
        empleado.Municipio = datos.Municipio;
        empleado.Provincia = datos.Provincia;
        empleado.CodigoPostal = datos.CodigoPostal;
        empleado.Nif = datos.Nif;
        empleado.NumeroSeguridadSocial = datos.NumeroSeguridadSocial;
        empleado.FechaIngreso = datos.FechaIngreso;
        empleado.Salario = datos.Salario;
        empleado.Tipo = datos.Tipo;
    }
}
