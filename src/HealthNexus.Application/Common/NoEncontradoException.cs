namespace HealthNexus.Application.Common;

/// <summary>Se lanza cuando se pide un registro que no existe.</summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string entidad, int id)
        : base($"{entidad} con Id {id} no existe.")
    {
    }
}
