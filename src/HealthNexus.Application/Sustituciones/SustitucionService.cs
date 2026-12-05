using HealthNexus.Application.Common;
using HealthNexus.Application.Interfaces;
using HealthNexus.Domain.Entities;

namespace HealthNexus.Application.Sustituciones;

/// <summary>Casos de uso de sustituciones: dar de alta, dar de baja y ver el historial.</summary>
public class SustitucionService
{
    private readonly ISustitucionRepository _sustituciones;
    private readonly IMedicoRepository _medicos;
    private readonly IUnitOfWork _unitOfWork;

    public SustitucionService(ISustitucionRepository sustituciones, IMedicoRepository medicos, IUnitOfWork unitOfWork)
    {
        _sustituciones = sustituciones;
        _medicos = medicos;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Historial de sustituciones. Con <paramref name="medicoId"/>, las que hizo y las que recibió ese médico.</summary>
    public async Task<List<SustitucionResponse>> ListarAsync(int? medicoId = null, bool soloEnCurso = false)
    {
        var sustituciones = await _sustituciones.ListarAsync(medicoId, soloEnCurso);
        return sustituciones.Select(SustitucionResponse.Desde).ToList();
    }

    public async Task<SustitucionResponse> IniciarAsync(IniciarSustitucionRequest datos)
    {
        var sustituto = await BuscarMedicoAsync(datos.MedicoSustitutoId);
        var sustituido = await BuscarMedicoAsync(datos.MedicoSustituidoId);

        // El Dominio valida: solo un sustituto sustituye, y solo a un titular o interino.
        var sustitucion = sustituto.IniciarSustitucion(sustituido, datos.FechaAlta);

        await _unitOfWork.GuardarCambiosAsync();
        return SustitucionResponse.Desde(sustitucion);
    }

    /// <summary>Da de baja la sustitución. El registro no se borra: queda en el historial.</summary>
    public async Task<SustitucionResponse> FinalizarAsync(int id, DateOnly fechaBaja)
    {
        var sustitucion = await _sustituciones.ObtenerAsync(id);
        if (sustitucion is null)
            throw new NoEncontradoException("Sustitución", id);

        sustitucion.Finalizar(fechaBaja);

        await _unitOfWork.GuardarCambiosAsync();
        return SustitucionResponse.Desde(sustitucion);
    }

    private async Task<Medico> BuscarMedicoAsync(int id)
    {
        var medico = await _medicos.ObtenerAsync(id);
        if (medico is null)
            throw new NoEncontradoException("Médico", id);
        return medico;
    }
}
