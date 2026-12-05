using HealthNexus.Domain.Common;
using HealthNexus.Domain.Entities;
using HealthNexus.Domain.Enums;

namespace HealthNexus.Domain.Tests;

public class ConsultaTests
{
    // Viernes 13/11/2026 a las 08:00.
    private static readonly DateTime Ahora = new(2026, 11, 13, 8, 0, 0);
    private static readonly DateTime LunesDiezAm = new(2026, 11, 16, 10, 0, 0);

    private static Medico MedicoConHorarioLunes(TipoMedico tipo = TipoMedico.Titular)
    {
        var medico = new Medico { Nombre = "Dra. López", Tipo = tipo };
        medico.DefinirHorario([new HorarioConsulta { DiaSemana = DayOfWeek.Monday, HoraInicio = new(9, 0), HoraFin = new(13, 0) }]);
        return medico;
    }

    private static readonly Paciente Paciente = new() { Nombre = "Juan" };

    [Fact]
    public void Se_agenda_dentro_del_horario_del_medico()
    {
        var c = Consulta.Agendar(Paciente, MedicoConHorarioLunes(), LunesDiezAm, "Dolor de cabeza", Ahora);

        Assert.Equal(EstadoConsulta.Programada, c.Estado);
    }

    [Theory]
    [InlineData(2026, 11, 16, 13, 0)] // justo a la hora de fin
    [InlineData(2026, 11, 16, 8, 59)] // antes de empezar
    [InlineData(2026, 11, 17, 10, 0)] // martes: no pasa consulta
    public void Fuera_del_horario_se_rechaza(int a, int m, int d, int h, int min) =>
        Assert.Throws<ReglaNegocioException>(() =>
            Consulta.Agendar(Paciente, MedicoConHorarioLunes(), new DateTime(a, m, d, h, min, 0), "Control", Ahora));

    [Fact]
    public void No_se_agenda_en_el_pasado() =>
        Assert.Throws<ReglaNegocioException>(() =>
            Consulta.Agendar(Paciente, MedicoConHorarioLunes(), LunesDiezAm, "Control", LunesDiezAm.AddHours(1)));

    [Fact]
    public void Un_sustituto_sin_sustitucion_activa_no_pasa_consulta()
    {
        var sustituto = MedicoConHorarioLunes(TipoMedico.Sustituto);
        Assert.Throws<ReglaNegocioException>(() => Consulta.Agendar(Paciente, sustituto, LunesDiezAm, "Control", Ahora));

        sustituto.IniciarSustitucion(new Medico { Tipo = TipoMedico.Titular }, DateOnly.FromDateTime(Ahora));
        Consulta.Agendar(Paciente, sustituto, LunesDiezAm, "Control", Ahora);
    }

    [Fact]
    public void El_diagnostico_se_registra_en_la_consulta_cuando_ya_llego_la_hora()
    {
        var c = Consulta.Agendar(Paciente, MedicoConHorarioLunes(), LunesDiezAm, "Dolor en un pie", Ahora);

        Assert.Throws<ReglaNegocioException>(() => c.RegistrarAtencion("Esguince", null, Ahora));
        c.RegistrarAtencion("Esguince leve", "Reposo 5 días", LunesDiezAm.AddMinutes(20));

        Assert.Equal(EstadoConsulta.Realizada, c.Estado);
        Assert.Equal("Esguince leve", c.Diagnostico);
        Assert.Throws<ReglaNegocioException>(c.Cancelar);
    }

    [Fact]
    public void El_horario_no_admite_franjas_solapadas_ni_invertidas()
    {
        var medico = new Medico();

        Assert.Throws<ReglaNegocioException>(() => medico.DefinirHorario(
        [
            new HorarioConsulta { DiaSemana = DayOfWeek.Monday, HoraInicio = new(9, 0), HoraFin = new(12, 0) },
            new HorarioConsulta { DiaSemana = DayOfWeek.Monday, HoraInicio = new(11, 0), HoraFin = new(14, 0) }
        ]));
        Assert.Throws<ReglaNegocioException>(() => medico.DefinirHorario(
            [new HorarioConsulta { DiaSemana = DayOfWeek.Tuesday, HoraInicio = new(15, 0), HoraFin = new(9, 0) }]));
    }
}
