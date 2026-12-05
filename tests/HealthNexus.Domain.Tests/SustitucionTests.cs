using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Tests;

public class SustitucionTests
{
    private static readonly DateOnly Hoy = new(2026, 11, 13);

    private static Medico Medico(TipoMedico tipo, string nombre = "Dr. Prueba") => new() { Nombre = nombre, Tipo = tipo };

    [Theory]
    [InlineData(TipoMedico.Titular)]
    [InlineData(TipoMedico.Interino)]
    public void Sustituto_puede_sustituir_a_titular_o_interino(TipoMedico tipoSustituido)
    {
        var sustituto = Medico(TipoMedico.Sustituto);
        var sustituido = Medico(tipoSustituido);

        var s = sustituto.IniciarSustitucion(sustituido, Hoy);

        Assert.Same(sustituido, s.MedicoSustituido);
        Assert.True(sustituto.EstaRealizandoSustitucion);
        Assert.True(sustituido.EstaSiendoSustituido);
    }

    [Theory]
    [InlineData(TipoMedico.Titular, TipoMedico.Interino)]
    [InlineData(TipoMedico.Interino, TipoMedico.Titular)]
    [InlineData(TipoMedico.Sustituto, TipoMedico.Sustituto)]
    public void Reglas_de_sustitucion_por_tipo_de_medico(TipoMedico sustituto, TipoMedico sustituido) =>
        Assert.Throws<ReglaNegocioException>(() => Medico(sustituto).IniciarSustitucion(Medico(sustituido), Hoy));

    [Fact]
    public void Un_sustituto_no_puede_hacer_dos_sustituciones_a_la_vez()
    {
        var sustituto = Medico(TipoMedico.Sustituto);
        sustituto.IniciarSustitucion(Medico(TipoMedico.Titular), Hoy);

        Assert.Throws<ReglaNegocioException>(() => sustituto.IniciarSustitucion(Medico(TipoMedico.Titular), Hoy));
    }

    [Fact]
    public void Un_medico_ya_sustituido_no_puede_tener_otro_sustituto()
    {
        var titular = Medico(TipoMedico.Titular);
        Medico(TipoMedico.Sustituto).IniciarSustitucion(titular, Hoy);

        Assert.Throws<ReglaNegocioException>(() => Medico(TipoMedico.Sustituto).IniciarSustitucion(titular, Hoy));
    }

    [Fact]
    public void Al_finalizar_se_conserva_el_historial_y_deja_de_estar_activo()
    {
        var sustituto = Medico(TipoMedico.Sustituto);
        var titular = Medico(TipoMedico.Titular);
        var primera = sustituto.IniciarSustitucion(titular, Hoy);

        primera.Finalizar(Hoy.AddDays(10));

        Assert.False(sustituto.EstaRealizandoSustitucion);
        Assert.False(titular.EstaSiendoSustituido);
        Assert.Single(sustituto.SustitucionesRealizadas);

        // Una nueva alta posterior a la última baja lo vuelve a activar.
        sustituto.IniciarSustitucion(Medico(TipoMedico.Interino), Hoy.AddDays(20));
        Assert.True(sustituto.EstaRealizandoSustitucion);
        Assert.Equal(2, sustituto.SustitucionesRealizadas.Count);
    }

    [Fact]
    public void La_nueva_alta_debe_ser_posterior_a_la_ultima_baja()
    {
        var sustituto = Medico(TipoMedico.Sustituto);
        sustituto.IniciarSustitucion(Medico(TipoMedico.Titular), Hoy).Finalizar(Hoy.AddDays(10));

        Assert.Throws<ReglaNegocioException>(() => sustituto.IniciarSustitucion(Medico(TipoMedico.Titular), Hoy.AddDays(5)));
    }

    [Fact]
    public void La_baja_no_puede_ser_anterior_al_alta() =>
        Assert.Throws<ReglaNegocioException>(() =>
            Medico(TipoMedico.Sustituto).IniciarSustitucion(Medico(TipoMedico.Titular), Hoy).Finalizar(Hoy.AddDays(-1)));
}
