// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Sprites;

namespace Pokekeep.Mobile.Ui.Herramientas.Incursiones;

/// <summary>Un posible Pokémon de una incursión, con su sprite.</summary>
public sealed class CandidatoIncursionVm(CandidatoIncursion c, ModoSprites modo)
{
    public int Especie => c.Especie;
    public int Forma => c.Forma;
    public int Contexto => (int)EntityContext.Gen9;
    public ModoSprites Modo { get; } = modo;
    public bool Variocolor => c.Variocolor;
    public string Texto => IdiomaInterfaz.F("Incursiones.Candidato", c.Estrellas, c.Nombre);
}

/// <summary>Una fila: dónde está la incursión, si es variocolor y qué puede salir.</summary>
public sealed class IncursionVm
{
    public IncursionVm(IncursionVista i, ModoSprites modo)
    {
        Datos = i;
        Titulo = IdiomaInterfaz.F("Incursiones.Fila", NombreOrigen(i.Origen), i.Numero);
        Detalle = IdiomaInterfaz.F("Incursiones.Detalle", i.Zona, i.Semilla.ToString("X8", CultureInfo.InvariantCulture), Contenido(i.Contenido));
        Candidatos = [.. i.Candidatos.Select(c => new CandidatoIncursionVm(c, modo))];
        Nota = !i.Calculable ? IdiomaInterfaz.T("Incursiones.Evento")
            : i.Candidatos.Count == 0 ? IdiomaInterfaz.T("Incursiones.SinCandidatos") : string.Empty;
        TextoVariocolor = i.Variocolor ? IdiomaInterfaz.T("Incursiones.EsVariocolor") : IdiomaInterfaz.T("Incursiones.NoVariocolor");
        Accesible = $"{Titulo}. {TextoVariocolor}. {string.Join(", ", Candidatos.Select(c => c.Texto))} {Nota}".Trim();
    }

    public IncursionVista Datos { get; }
    public string Titulo { get; }
    public string Detalle { get; }
    public bool Variocolor => Datos.Variocolor;
    public string TextoVariocolor { get; }
    public IReadOnlyList<CandidatoIncursionVm> Candidatos { get; }
    public string Nota { get; }
    public bool HayNota => Nota.Length > 0;
    public string Accesible { get; }

    private static string NombreOrigen(TeraRaidOrigin origen) => origen switch
    {
        TeraRaidOrigin.Kitakami => IdiomaInterfaz.T("Incursiones.Kitakami"),
        TeraRaidOrigin.BlueberryAcademy => IdiomaInterfaz.T("Incursiones.Arandano"),
        _ => IdiomaInterfaz.T("Incursiones.Paldea"),
    };

    private static string Contenido(TeraRaidContentType t) => t switch
    {
        TeraRaidContentType.Base05 => IdiomaInterfaz.T("IncursionesPaldea.BaseEstrellas"),
        TeraRaidContentType.Black6 => IdiomaInterfaz.T("IncursionesPaldea.CristalNegroEstrellas"),
        TeraRaidContentType.Distribution => IdiomaInterfaz.T("IncursionesPaldea.DistribucionEvento"),
        TeraRaidContentType.Might7 => IdiomaInterfaz.T("IncursionesPaldea.PoderosaEstrellas"),
        _ => IdiomaInterfaz.F("Form.SinNombre", (uint)t),
    };
}

/// <summary>
/// I-08: «Más &gt; Herramientas &gt; Incursiones variocolor». Lee las incursiones activas de la partida (Paldea, Kitakami y Arándano) y dice cuáles saldrán variocolor y qué Pokémon puede salir en cada una
/// (<see cref="BuscadorIncursiones"/>). Para cambiarlas está «Partida &gt; Incursiones», que es donde se editan las semillas. Solo lee.
/// </summary>
public sealed partial class IncursionesVariocolorViewModel : HerramientaViewModel
{
    private readonly IReadOnlyList<IncursionVista> _todas;
    private readonly ModoSprites _modo;

    public IncursionesVariocolorViewModel(ContextoHerramienta contexto, Action volver) : base(contexto, volver)
    {
        var sesion = Sesion ?? throw new InvalidOperationException(DefHerramienta.SinPartida);
        var sav = sesion.Guardado as SAV9SV ?? throw new InvalidOperationException(IdiomaInterfaz.T("Incursiones.SoloSV"));
        _modo = sesion.ModoSprites;
        _todas = BuscadorIncursiones.Buscar(sav, sesion.Textos);
        Filtrar();
    }

    public override string Titulo => IdiomaInterfaz.T("Incursiones.Titulo");
    public string Subtitulo => IdiomaInterfaz.T("Incursiones.Subtitulo");
    public ObservableCollection<IncursionVm> Filas { get; } = [];

    [ObservableProperty] private bool _soloVariocolor;
    [ObservableProperty] private string _resumen = string.Empty;
    [ObservableProperty] private bool _sinFilas;

    public int Activas => _todas.Count;
    public int Variocolores => _todas.Count(i => i.Variocolor);

    partial void OnSoloVariocolorChanged(bool value) => Filtrar();

    private void Filtrar()
    {
        Filas.Clear();
        foreach (var i in _todas.Where(i => !SoloVariocolor || i.Variocolor).OrderByDescending(i => i.Variocolor)) Filas.Add(new IncursionVm(i, _modo));
        Resumen = _todas.Count == 0 ? IdiomaInterfaz.T("Incursiones.Ninguna") : IdiomaInterfaz.F("Incursiones.Resumen", IdiomaInterfaz.P("Incursiones.Activas", Activas), IdiomaInterfaz.P("Incursiones.Variocolores", Variocolores));
        SinFilas = Filas.Count == 0;
    }
}
