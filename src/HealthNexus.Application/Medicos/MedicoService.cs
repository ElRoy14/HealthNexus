using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Application.Medicos;

/// <summary>Casos de uso de médicos: registrar, actualizar, consultar y definir su horario.</summary>
public class MedicoService
{
    private readonly IMedicoRepository _medicos;
    private readonly IEmpleadoRepository _empleados;
    private readonly IUnitOfWork _unitOfWork;

    public MedicoService(IMedicoRepository medicos, IEmpleadoRepository empleados, IUnitOfWork unitOfWork)
    {
        _medicos = medicos;
        _empleados = empleados;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<MedicoResponse>> ListarAsync(TipoMedico? tipo = null)
    {
        var medicos = await _medicos.ListarAsync(tipo);
        return medicos.Select(MedicoResponse.Desde).ToList();
    }

    public async Task<MedicoResponse> ObtenerAsync(int id)
    {
        var medico = await BuscarMedicoAsync(id);
        return MedicoResponse.Desde(medico);
    }

    public async Task<MedicoResponse> RegistrarAsync(MedicoRequest datos)
    {
        await ValidarDatosUnicosAsync(datos, null);

        var medico = new Medico();
        CopiarDatos(datos, medico);

        _medicos.Agregar(medico);
        await _unitOfWork.GuardarCambiosAsync();
        return MedicoResponse.Desde(medico);
    }

    public async Task<MedicoResponse> ActualizarAsync(int id, MedicoRequest datos)
    {
        var medico = await BuscarMedicoAsync(id);
        await ValidarDatosUnicosAsync(datos, id);

        bool cambiaDeTipo = medico.Tipo != datos.Tipo;
        if (cambiaDeTipo && (medico.EstaRealizandoSustitucion || medico.EstaSiendoSustituido))
            throw new ReglaNegocioException("No se puede cambiar el tipo de un médico con una sustitución en curso.");

        CopiarDatos(datos, medico);
        await _unitOfWork.GuardarCambiosAsync();
        return MedicoResponse.Desde(medico);
    }

    /// <summary>Reemplaza el horario semanal de consulta del médico.</summary>
    public async Task<MedicoResponse> DefinirHorarioAsync(int id, List<HorarioDto> horario)
    {
        var medico = await BuscarMedicoAsync(id);

        var franjas = horario.Select(h => new HorarioConsulta
        {
            DiaSemana = h.DiaSemana,
            HoraInicio = h.HoraInicio,
            HoraFin = h.HoraFin
        });
        medico.DefinirHorario(franjas); // el Dominio valida que no haya franjas solapadas

        await _unitOfWork.GuardarCambiosAsync();
        return MedicoResponse.Desde(medico);
    }

    private async Task<Medico> BuscarMedicoAsync(int id)
    {
        var medico = await _medicos.ObtenerAsync(id);
        if (medico is null)
            throw new NoEncontradoException("Médico", id);
        return medico;
    }

    private async Task ValidarDatosUnicosAsync(MedicoRequest datos, int? id)
    {
        if (await _empleados.NifEnUsoAsync(datos.Nif, id))
            throw new ReglaNegocioException($"Ya existe un empleado con el NIF {datos.Nif}.");

        if (await _medicos.NumeroColegiadoEnUsoAsync(datos.NumeroColegiado, id))
            throw new ReglaNegocioException($"Ya existe un médico con el número de colegiado {datos.NumeroColegiado}.");
    }

    private static void CopiarDatos(MedicoRequest datos, Medico medico)
    {
        medico.Nombre = datos.Nombre;
        medico.Direccion = datos.Direccion;
        medico.Telefono = datos.Telefono;
        medico.Municipio = datos.Municipio;
        medico.Provincia = datos.Provincia;
        medico.CodigoPostal = datos.CodigoPostal;
        medico.Nif = datos.Nif;
        medico.NumeroSeguridadSocial = datos.NumeroSeguridadSocial;
        medico.FechaIngreso = datos.FechaIngreso;
        medico.Salario = datos.Salario;
        medico.NumeroColegiado = datos.NumeroColegiado;
        medico.Tipo = datos.Tipo;
    }
}
