namespace HealthNexus.Application.Interfaces;

/// <summary>Guarda en la base de datos, de una sola vez, todos los cambios hechos con los repositorios.</summary>
public interface IUnitOfWork
{
    Task GuardarCambiosAsync();
}
