using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Pacientes;

/// <summary>Casos de uso de pacientes: registrar, actualizar (incluido cambiar de médico) y consultar.</summary>
public class PacienteService
{
    private readonly IPacienteRepository _pacientes;
    private readonly IMedicoRepository _medicos;
    private readonly IUnitOfWork _unitOfWork;

    public PacienteService(IPacienteRepository pacientes, IMedicoRepository medicos, IUnitOfWork unitOfWork)
    {
        _pacientes = pacientes;
        _medicos = medicos;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PacienteResponse>> ListarAsync(int? medicoId = null)
    {
        var pacientes = await _pacientes.ListarAsync(medicoId);
        return pacientes.Select(PacienteResponse.Desde).ToList();
    }

    public async Task<PacienteResponse> ObtenerAsync(int id)
    {
        var paciente = await BuscarPacienteAsync(id);
        return PacienteResponse.Desde(paciente);
    }

    public async Task<PacienteResponse> RegistrarAsync(PacienteRequest datos)
    {
        await ValidarNifAsync(datos.Nif, null);
        var medico = await BuscarMedicoAsync(datos.MedicoId);

        var paciente = new Paciente();
        CopiarDatos(datos, medico, paciente);

        _pacientes.Agregar(paciente);
        await _unitOfWork.GuardarCambiosAsync();
        return PacienteResponse.Desde(paciente);
    }

    public async Task<PacienteResponse> ActualizarAsync(int id, PacienteRequest datos)
    {
        var paciente = await BuscarPacienteAsync(id);
        await ValidarNifAsync(datos.Nif, id);
        var medico = await BuscarMedicoAsync(datos.MedicoId);

        CopiarDatos(datos, medico, paciente);
        await _unitOfWork.GuardarCambiosAsync();
        return PacienteResponse.Desde(paciente);
    }

    private async Task<Paciente> BuscarPacienteAsync(int id)
    {
        var paciente = await _pacientes.ObtenerAsync(id);
        if (paciente is null)
            throw new NoEncontradoException("Paciente", id);
        return paciente;
    }

    private async Task<Medico> BuscarMedicoAsync(int id)
    {
        var medico = await _medicos.ObtenerAsync(id);
        if (medico is null)
            throw new NoEncontradoException("Médico", id);
        return medico;
    }

    private async Task ValidarNifAsync(string nif, int? id)
    {
        if (await _pacientes.NifEnUsoAsync(nif, id))
            throw new ReglaNegocioException($"Ya existe un paciente con el NIF {nif}.");
    }

    private static void CopiarDatos(PacienteRequest datos, Medico medico, Paciente paciente)
    {
        paciente.Nombre = datos.Nombre;
        paciente.Direccion = datos.Direccion;
        paciente.Telefono = datos.Telefono;
        paciente.CodigoPostal = datos.CodigoPostal;
        paciente.Nif = datos.Nif;
        paciente.NumeroSeguridadSocial = datos.NumeroSeguridadSocial;
        paciente.MedicoId = medico.Id;
        paciente.Medico = medico;
    }
}
