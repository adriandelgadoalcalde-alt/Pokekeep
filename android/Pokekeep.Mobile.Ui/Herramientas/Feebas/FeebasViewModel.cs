// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Design;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Herramientas.Feebas;

/// <summary>Una casilla de Feebas en la lista: su número, dónde está y si la comunidad la da por imposible de pescar.</summary>
public sealed class CasillaFeebasVm(CasillaPesca c, ZonaFeebas zona)
{
    public CasillaPesca Datos { get; } = c;
    public string Titulo { get; } = IdiomaInterfaz.F("Feebas.Casilla", c.Numero);
    public string Detalle { get; } = IdiomaInterfaz.F("Feebas.Posicion", c.X, c.Y, Tramo(c, zona));
    public bool Dudosa { get; } = zona == ZonaFeebas.Ruta119 && LocalizadorFeebas.DudosasRuta119.Contains(c.Numero);
    public string Accesible => Dudosa ? $"{Titulo}. {Detalle}. {IdiomaInterfaz.T("Feebas.Dudosa")}" : $"{Titulo}. {Detalle}.";

    private static string Tramo(CasillaPesca c, ZonaFeebas zona) => zona == ZonaFeebas.Ruta119
        ? IdiomaInterfaz.T(c.Tramo switch { 0 => "Feebas.TramoNorte", 1 => "Feebas.TramoCentro", _ => "Feebas.TramoSur" })
        : IdiomaInterfaz.F("Feebas.Franja", c.Tramo + 1);
}

/// <summary>
/// I-21: «Más &gt; Herramientas &gt; Localizador de Feebas». Dice en qué casillas de la Ruta 119 (Rubí, Zafiro, Esmeralda) o del Monte Corona B1F (Diamante, Perla, Platino) se pesca Feebas con la semilla de la
/// partida (<see cref="LocalizadorFeebas"/>) y las marca en un mapa de la zona. En Sinnoh la semilla cambia cada día, así que se puede ver la de los días siguientes. Solo lee.
/// </summary>
public sealed partial class FeebasViewModel : HerramientaViewModel
{
    private readonly ZonaFeebas _zona;
    private readonly uint _semillaGuardada;

    public FeebasViewModel(ContextoHerramienta contexto, Action volver) : base(contexto, volver)
    {
        var sesion = Sesion ?? throw new InvalidOperationException(DefHerramienta.SinPartida);
        if (!LocalizadorFeebas.Aplica(sesion.Guardado)) throw new InvalidOperationException(IdiomaInterfaz.T("Feebas.SoloJuegos"));
        _zona = LocalizadorFeebas.Zona(sesion.Guardado);
        _semillaGuardada = LocalizadorFeebas.Semilla(sesion.Guardado);
        Recalcular();
    }

    public override string Titulo => IdiomaInterfaz.T("Feebas.Titulo");
    public bool EsCorona => _zona == ZonaFeebas.MonteCoronaB1F;
    public string Lugar => IdiomaInterfaz.T(EsCorona ? "Feebas.LugarCorona" : "Feebas.LugarRuta119");
    public string Mitad => IdiomaInterfaz.T("Feebas.Mitad");
    public string Validez => IdiomaInterfaz.T(EsCorona ? "Feebas.ValidezCorona" : "Feebas.ValidezRuta119");
    public ObservableCollection<CasillaFeebasVm> Casillas { get; } = [];

    [ObservableProperty] private IReadOnlyList<PuntoMapa> _puntos = [];
    [ObservableProperty] private string _subtitulo = string.Empty;
    [ObservableProperty] private string _resumen = string.Empty;
    [ObservableProperty] private string _textoDia = string.Empty;
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(DiaAnteriorCommand))] private int _dias;

    public ResultadoFeebas Resultado { get; private set; } = null!;

    partial void OnDiasChanged(int value) => Recalcular();

    [RelayCommand] private void DiaSiguiente() => Dias++;
    [RelayCommand(CanExecute = nameof(HayDiaAnterior))] private void DiaAnterior() => Dias--;
    private bool HayDiaAnterior() => Dias > 0;

    private void Recalcular()
    {
        Resultado = LocalizadorFeebas.Calcular(_zona, _semillaGuardada, Dias);
        Casillas.Clear();
        foreach (var c in Resultado.Casillas) Casillas.Add(new CasillaFeebasVm(c, _zona));
        Puntos = MapaFeebas.Puntos(Resultado);
        var semilla = Resultado.Semilla.ToString(EsCorona ? "X8" : "X4", CultureInfo.InvariantCulture);
        Subtitulo = IdiomaInterfaz.F("Feebas.Subtitulo", Lugar, semilla);
        Resumen = IdiomaInterfaz.F("Feebas.Resumen", IdiomaInterfaz.P("Feebas.Casillas", Casillas.Count));
        TextoDia = Dias == 0 ? IdiomaInterfaz.T("Feebas.DiaGuardado") : IdiomaInterfaz.P("Feebas.DiasDespues", Dias);
    }
}
