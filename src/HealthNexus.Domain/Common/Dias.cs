using System.Globalization;

namespace HealthNexus.Domain.Common;

/// <summary>Nombre del día de la semana en español, independiente del idioma del servidor.</summary>
public static class Dias
{
    private static readonly DateTimeFormatInfo Es = CultureInfo.GetCultureInfo("es").DateTimeFormat;

    public static string Nombre(DayOfWeek dia) => Es.GetDayName(dia);
}
