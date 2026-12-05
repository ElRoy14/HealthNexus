using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Tests;

public class VacacionesTests
{
    private static readonly DateOnly Hoy = new(2026, 11, 13);

    private static PersonalApoyo Empleado(DateOnly ingreso) =>
        new() { Nombre = "Ana", Tipo = TipoPersonalApoyo.Ats, FechaIngreso = ingreso };

    [Fact]
    public void Con_menos_de_un_anio_en_el_centro_no_puede_tomar_vacaciones()
    {
        var empleado = Empleado(Hoy.AddMonths(-2));

        Assert.Throws<ReglaNegocioException>(() => empleado.SolicitarVacaciones(Hoy.AddDays(7), Hoy.AddDays(14), Hoy));
    }

    [Fact]
    public void Puede_solicitar_para_cuando_cumpla_el_anio()
    {
        var empleado = Empleado(Hoy.AddMonths(-11));

        var v = empleado.SolicitarVacaciones(empleado.FechaDerechoVacaciones, empleado.FechaDerechoVacaciones.AddDays(6), Hoy);

        Assert.Equal(EstadoVacaciones.Solicitadas, v.Estado);
        Assert.Equal(7, v.Dias);
    }

    [Fact]
    public void No_se_permiten_periodos_solapados_salvo_con_rechazados()
    {
        var empleado = Empleado(Hoy.AddYears(-3));
        var primera = empleado.SolicitarVacaciones(Hoy.AddDays(10), Hoy.AddDays(20), Hoy);

        Assert.Throws<ReglaNegocioException>(() => empleado.SolicitarVacaciones(Hoy.AddDays(15), Hoy.AddDays(25), Hoy));

        primera.Rechazar();
        empleado.SolicitarVacaciones(Hoy.AddDays(15), Hoy.AddDays(25), Hoy);
    }

    [Fact]
    public void No_se_pueden_solicitar_fechas_pasadas_ni_invertidas()
    {
        var empleado = Empleado(Hoy.AddYears(-3));

        Assert.Throws<ReglaNegocioException>(() => empleado.SolicitarVacaciones(Hoy.AddDays(-5), Hoy, Hoy));
        Assert.Throws<ReglaNegocioException>(() => empleado.SolicitarVacaciones(Hoy.AddDays(9), Hoy.AddDays(5), Hoy));
    }

    [Fact]
    public void Ciclo_solicitada_planificada_disfrutada()
    {
        var v = Empleado(Hoy.AddYears(-3)).SolicitarVacaciones(Hoy.AddDays(1), Hoy.AddDays(5), Hoy);

        Assert.Throws<ReglaNegocioException>(() => v.RegistrarDisfrute(Hoy.AddDays(10))); // aún no aprobada
        v.Aprobar();
        Assert.Throws<ReglaNegocioException>(() => v.RegistrarDisfrute(Hoy.AddDays(2))); // aún no termina
        v.RegistrarDisfrute(Hoy.AddDays(5));

        Assert.Equal(EstadoVacaciones.Disfrutadas, v.Estado);
        Assert.Throws<ReglaNegocioException>(v.Rechazar);
    }
}
