namespace HealthNexus.Domain.Common;

/// <summary>
/// Longitud máxima de cada texto. Las usan la base de datos (tamaño de las columnas) y la validación de los
/// datos de entrada, para que las dos acepten exactamente lo mismo.
/// </summary>
public static class Longitudes
{
    public const int Nombre = 150;
    public const int Direccion = 200;
    public const int Telefono = 20;
    public const int CodigoPostal = 10;
    public const int Nif = 15;
    public const int NumeroSeguridadSocial = 20;
    public const int Municipio = 100;
    public const int Provincia = 100;
    public const int NumeroColegiado = 20;
    public const int Motivo = 500;
    public const int Diagnostico = 2000;
    public const int Observaciones = 2000;
}
