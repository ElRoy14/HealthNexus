using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Consultas;

/// <summary>
/// Casos de uso de consultas: el paciente agenda con un médico dentro de su horario,
/// el médico registra el diagnóstico y se consulta el historial médico del paciente.
/// </summary>
public class ConsultaService
{
    private readonly IConsultaRepository _consultas;
    private readonly IPacienteRepository _pacientes;
    private readonly IMedicoRepository _medicos;
    private readonly IUnitOfWork _unitOfWork;

    public ConsultaService(
        IConsultaRepository consultas,
        IPacienteRepository pacientes,
        IMedicoRepository medicos,
        IUnitOfWork unitOfWork)
    {
        _consultas = consultas;
        _pacientes = pacientes;
        _medicos = medicos;
        _unitOfWork = unitOfWork;
    }

    public async Task<ConsultaResponse> AgendarAsync(AgendarConsultaRequest datos)
    {
        var paciente = await BuscarPacienteAsync(datos.PacienteId);
        var medico = await BuscarMedicoAsync(datos.MedicoId);

        // El Dominio valida: fecha futura, dentro del horario del médico y, si es sustituto, que esté activo.
        var consulta = Consulta.Agendar(paciente, medico, datos.FechaHora, datos.Motivo, DateTime.Now);

        if (await _consultas.ExisteProgramadaAsync(medico.Id, datos.FechaHora))
            throw new ReglaNegocioException($"{medico.Nombre} ya tiene una consulta programada a esa hora.");

        _consultas.Agregar(consulta);
        await _unitOfWork.GuardarCambiosAsync();
        return ConsultaResponse.Desde(consulta);
    }

    /// <summary>Registra el diagnóstico; la consulta pasa a realizada y queda en el historial del paciente.</summary>
    public async Task<ConsultaResponse> RegistrarAtencionAsync(int id, RegistrarAtencionRequest datos)
    {
        var consulta = await BuscarConsultaAsync(id);
        consulta.RegistrarAtencion(datos.Diagnostico, datos.Observaciones, DateTime.Now);

        await _unitOfWork.GuardarCambiosAsync();
        return ConsultaResponse.Desde(consulta);
    }

    public async Task<ConsultaResponse> CancelarAsync(int id)
    {
        var consulta = await BuscarConsultaAsync(id);
        consulta.Cancelar();

        await _unitOfWork.GuardarCambiosAsync();
        return ConsultaResponse.Desde(consulta);
    }

    /// <summary>Historial médico del paciente: todas sus consultas, con cualquier médico.</summary>
    public async Task<List<ConsultaResponse>> HistorialPacienteAsync(int pacienteId)
    {
        await BuscarPacienteAsync(pacienteId);
        var consultas = await _consultas.ListarPorPacienteAsync(pacienteId);
        return consultas.Select(ConsultaResponse.Desde).ToList();
    }

    /// <summary>Consultas de un médico en un día.</summary>
    public async Task<List<ConsultaResponse>> AgendaMedicoAsync(int medicoId, DateOnly fecha)
    {
        await BuscarMedicoAsync(medicoId);
        var consultas = await _consultas.ListarPorMedicoAsync(medicoId, fecha);
        return consultas.Select(ConsultaResponse.Desde).ToList();
    }

    private async Task<Consulta> BuscarConsultaAsync(int id)
    {
        var consulta = await _consultas.ObtenerAsync(id);
        if (consulta is null)
            throw new NoEncontradoException("Consulta", id);
        return consulta;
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
}
