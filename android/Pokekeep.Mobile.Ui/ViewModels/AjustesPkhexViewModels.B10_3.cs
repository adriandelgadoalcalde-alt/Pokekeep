// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Ajustes.Pkhex;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>
/// Bloque 10-3: las filas de opción de «Conversión» y «Guardados antiguos». En PKHeX son desplegables con TODO el enum (<c>GameVersion</c> tiene decenas de valores y <c>LanguageID</c> incluye «None»
/// o «UNUSED_6»), aunque el Core solo usa unos pocos (<c>SaveLanguageSettings.Apply</c> descarta una versión que no sea del juego; <c>EntityConverter.VirtualConsoleSourceGen1</c> solo admite las de Gen. 1).
/// Aquí la lista ofrece solo esos, con el nombre del juego en castellano: elegir uno que el Core descarta sería un ajuste que no hace nada.
/// </summary>
public static partial class FabricaFilasPkhex
{
    static partial void PersonalizadaB10_3(NodoAjustePkhex n, IAjustesPkhex a, Action<HojaViewModel> h, ref FilaPkhex? fila)
    {
        if (n.Clase == TipoAjustePkhex.PerfilesConsolaVirtual) { fila = new FilaPkhexPerfilesConsolaVirtual(n, a, h); return; }   // PK-SET-236
        if (OpcionesB10_3(n.Ruta) is { } valores) fila = new FilaPkhexOpcion(n, a, h, valores, () => OpcionesB10_3(n.Ruta)!);
    }

    /// <summary>Los valores que admite cada ajuste de opción del bloque (null = la fila normal con todo el enum).</summary>
    public static IReadOnlyList<(string Valor, string Etiqueta)>? OpcionesB10_3(string ruta) => ruta switch
    {
        "Converter.VirtualConsoleSourceGen1" => Versiones(GameVersion.RD, GameVersion.GN, GameVersion.BU, GameVersion.YW),
        "Converter.VirtualConsoleSourceGen2" => Versiones(GameVersion.GD, GameVersion.SI, GameVersion.C),
        "SaveLanguage.OverrideGen1.Version" => [SinElegir(GameVersion.RD, GameVersion.BU), .. Versiones(GameVersion.RD, GameVersion.GN, GameVersion.BU, GameVersion.YW)],
        "SaveLanguage.OverrideGen2.Version" => [SinElegir(GameVersion.GD, GameVersion.SI), .. Versiones(GameVersion.GD, GameVersion.SI)],
        "SaveLanguage.OverrideGen3RS.Version" => [SinElegir(GameVersion.R, GameVersion.S), .. Versiones(GameVersion.R, GameVersion.S)],
        "SaveLanguage.OverrideGen3FRLG.Version" => [SinElegir(GameVersion.FR, GameVersion.LG), .. Versiones(GameVersion.FR, GameVersion.LG)],
        "SaveLanguage.OverrideGen1.Language" or "SaveLanguage.OverrideGen2.Language" or "SaveLanguage.OverrideGen3RS.Language" or "SaveLanguage.OverrideGen3FRLG.Language" => IdiomasOccidentales,
        _ => null,
    };

    /// <summary>El valor de fábrica de las versiones (<c>GameVersion.Any</c>): <c>SaveLanguageSettings.Apply</c> no lo aplica y el Core deja la versión que tenga (la suya de fábrica al abrir la app; como en PKHeX). Por eso la etiqueta dice cuál es la DE FÁBRICA y no «la que se usará»: tras elegir otra y volver a «Sin elegir», sigue la elegida hasta reiniciar (auditoría, hallazgo 7).</summary>
    private static (string, string) SinElegir(params GameVersion[] versiones) => (nameof(GameVersion.Any),
        IdiomaInterfaz.F("Ajustes.Pkhex.SinElegir", string.Join(IdiomaInterfaz.T("Comun.ConjuncionY"), Versiones(versiones).Select(v => v.Item2))));

    private static (string, string)[] Versiones(params GameVersion[] v) => [.. v.Select(x => (x.ToString(), ProgramaPkhex.Textos.gamelist[(int)x]))];

    /// <summary>
    /// Idiomas de un guardado de Gen. 1-3 que el Core no sabe deducir. Las partidas japonesas (y las coreanas de Gen. 2) se reconocen solas por su tamaño o su codificación (<c>SaveLanguage.GetFallback</c>):
    /// el ajuste solo decide entre los idiomas occidentales.
    /// </summary>
    /// <remarks>Auditoría uso10 (A4): los nombres del Core («ENG (English)») no están traducidos; en castellano vuelven los de uso8 («Inglés»…) y en inglés los suyos.</remarks>
    private static (string, string)[] IdiomasOccidentales =>
    [
        (nameof(LanguageID.English), IdiomaInterfaz.T("ModeloForzarCarga.Ingles")), (nameof(LanguageID.French), IdiomaInterfaz.T("ModeloForzarCarga.Frances")),
        (nameof(LanguageID.Italian), IdiomaInterfaz.T("ModeloForzarCarga.Italiano")), (nameof(LanguageID.German), IdiomaInterfaz.T("ModeloForzarCarga.Aleman")),
        (nameof(LanguageID.Spanish), IdiomaInterfaz.T("ModeloForzarCarga.Espanol")),
    ];
}

/// <summary>Un perfil de la lista de «Perfiles de entrenador de la Consola Virtual»: su resumen y los botones de editar y quitar (48 dp).</summary>
public sealed class ElementoPerfilVc(VirtualTrainer12 perfil, int indice, Action<int> editar, Action<int> quitar) : ObservableObject
{
    public string Resumen => FilaPkhexPerfilesConsolaVirtual.Resumir(perfil);
    public int Indice { get; } = indice;
    public IRelayCommand EditarCommand { get; } = new RelayCommand(() => editar(indice));
    public IRelayCommand QuitarCommand { get; } = new RelayCommand(() => quitar(indice));
    public string AccesibleEditar => IdiomaInterfaz.F("Ajustes.Perfiles.EditarAccesible", Resumen);
    public string AccesibleQuitar => IdiomaInterfaz.F("Ajustes.Perfiles.QuitarAccesible", Resumen);
    public void ActualizarIdioma()
    {
        OnPropertyChanged(nameof(Resumen)); OnPropertyChanged(nameof(AccesibleEditar)); OnPropertyChanged(nameof(AccesibleQuitar));
    }
}

/// <summary>
/// <c>Converter.BankTrainers</c> (PKHeX 26.12.02, PK-SET-236): los perfiles de entrenador de la Consola Virtual de Gen. 1 y 2 que el Core usa al llevar un Pokémon de la Consola Virtual a Gen. 7
/// (<c>BankStorageFacade.StartTransfer</c>: mismo TID y mismo nombre; del perfil sale la versión y el idioma de origen). En el escritorio es la cuadrícula de colecciones de PKHeX, que admite cualquier valor;
/// aquí el editor solo deja lo que el Core puede usar: versión entre Rojo, Verde, Azul, Amarillo, Oro, Plata y Cristal; idioma del juego (o «cualquiera»); TID de 0 a 65535 y un nombre con el largo de
/// Gen. 1 y 2 (5 caracteres en japonés, 7 en los demás). Cada cambio se guarda y se aplica al Core al momento.
/// </summary>
public sealed partial class FilaPkhexPerfilesConsolaVirtual : FilaPkhex
{
    /// <summary>Las siete versiones de la Consola Virtual de Gen. 1 y 2 que admite el Core (contiguas: <c>GameVersion.RD</c> a <c>GameVersion.C</c>).</summary>
    public static readonly GameVersion[] Versiones = [GameVersion.RD, GameVersion.GN, GameVersion.BU, GameVersion.YW, GameVersion.GD, GameVersion.SI, GameVersion.C];

    /// <summary>Idiomas de un perfil: 0 («cualquiera»: el Core lo deduce del Pokémon) y los de los juegos de Gen. 1 y 2.</summary>
    public static readonly int[] Idiomas = [0, (int)LanguageID.Japanese, (int)LanguageID.English, (int)LanguageID.French, (int)LanguageID.Italian, (int)LanguageID.German, (int)LanguageID.Spanish, (int)LanguageID.Korean];

    public const int TidMaximo = ushort.MaxValue;

    private readonly Action<HojaViewModel> _abrirHoja;
    private int _indiceEditado = -1;
    private GameVersion _version = GameVersion.RD;
    private int _idioma;
    private string? _avisoClave;
    private object[] _avisoArgs = [];

    public FilaPkhexPerfilesConsolaVirtual(NodoAjustePkhex nodo, IAjustesPkhex almacen, Action<HojaViewModel> abrirHoja) : base(nodo, almacen)
    {
        _abrirHoja = abrirHoja;
        Releer();
    }

    [ObservableProperty] private IReadOnlyList<ElementoPerfilVc> _perfiles = [];
    [ObservableProperty] private bool _editando;
    [ObservableProperty] private string _nombreEntrenador = string.Empty;
    [ObservableProperty] private string _tid = "0";

    public bool HayPerfiles => Perfiles.Count > 0;
    public bool NoEditando => !Editando;
    public override string ValorTexto => HayPerfiles ? string.Join(" · ", Lista().Select(Resumir)) : IdiomaInterfaz.T("Ajustes.Perfiles.Ninguno");
    public string TituloEditor => IdiomaInterfaz.T(_indiceEditado < 0 ? "Ajustes.Perfiles.Nuevo" : "Ajustes.Perfiles.Editar");
    public string VersionTexto => NombreVersion(_version);
    public string IdiomaTexto => NombreIdioma(_idioma);
    /// <summary>Largo máximo del nombre: el de la cadena del entrenador de Gen. 1 y 2 (<c>PK2.MaxStringLengthTrainer</c>: 5 en japonés, 7 en los demás).</summary>
    public int LargoMaximo => LargoMaximoDe(_idioma);
    public string AyudaNombre => IdiomaInterfaz.F("Ajustes.Perfiles.NombreAyuda", LargoMaximo);
    public string? Aviso => _avisoClave is null ? null : IdiomaInterfaz.F(_avisoClave, _avisoArgs);
    public bool HayAviso => _avisoClave is not null;

    partial void OnEditandoChanged(bool value) => OnPropertyChanged(nameof(NoEditando));

    public static int LargoMaximoDe(int idioma) => new PK2(jp: idioma == (int)LanguageID.Japanese).MaxStringLengthTrainer;

    public static string NombreVersion(GameVersion v) => ProgramaPkhex.Textos.gamelist[(int)v];

    public static string NombreIdioma(int idioma) => idioma switch
    {
        (int)LanguageID.Japanese => IdiomaInterfaz.T("ModeloForzarCarga.Japones"),
        (int)LanguageID.English => IdiomaInterfaz.T("ModeloForzarCarga.Ingles"),
        (int)LanguageID.French => IdiomaInterfaz.T("ModeloForzarCarga.Frances"),
        (int)LanguageID.Italian => IdiomaInterfaz.T("ModeloForzarCarga.Italiano"),
        (int)LanguageID.German => IdiomaInterfaz.T("ModeloForzarCarga.Aleman"),
        (int)LanguageID.Spanish => IdiomaInterfaz.T("ModeloForzarCarga.Espanol"),
        (int)LanguageID.Korean => IdiomaInterfaz.T("ModeloForzarCarga.Coreano"),
        _ => IdiomaInterfaz.T("Ajustes.Perfiles.IdiomaCualquiera"),
    };

    /// <summary>«Nombre · Versión · Idioma · TID 12345»; sin nombre, «(cualquier nombre)».</summary>
    public static string Resumir(VirtualTrainer12 p)
        => IdiomaInterfaz.F("Ajustes.Perfiles.Resumen", p.OriginalTrainerName.Length == 0 ? IdiomaInterfaz.T("Ajustes.Perfiles.CualquierNombre") : p.OriginalTrainerName, NombreVersion(p.Version), NombreIdioma(p.Language), p.TID16);

    private List<VirtualTrainer12> Lista() => [.. ((List<VirtualTrainer12>?)Leer() ?? []).Select(p => p with { })];

    private void Aplicar(List<VirtualTrainer12> lista)
    {
        Escribir(lista);
        Releer();
    }

    public override void Releer()
    {
        var l = Lista();
        Perfiles = [.. l.Select((p, i) => new ElementoPerfilVc(p, i, Editar, Quitar))];
        OnPropertyChanged(nameof(HayPerfiles)); OnPropertyChanged(nameof(ValorTexto));
    }

    public override void ActualizarIdioma()
    {
        base.ActualizarIdioma();
        foreach (var p in Perfiles) p.ActualizarIdioma();
        NotificarEditor();
    }

    private void NotificarEditor()
    {
        OnPropertyChanged(nameof(TituloEditor)); OnPropertyChanged(nameof(VersionTexto)); OnPropertyChanged(nameof(IdiomaTexto));
        OnPropertyChanged(nameof(LargoMaximo)); OnPropertyChanged(nameof(AyudaNombre)); OnPropertyChanged(nameof(Aviso)); OnPropertyChanged(nameof(HayAviso));
    }

    private void Avisar(string? clave, params object[] args) { _avisoClave = clave; _avisoArgs = args; OnPropertyChanged(nameof(Aviso)); OnPropertyChanged(nameof(HayAviso)); }

    // ---- Editor del perfil (en la propia fila) ----
    /// <summary>Abre el editor con un perfil nuevo (Rojo, cualquier idioma, TID 0).</summary>
    [RelayCommand]
    public void Anadir() => Abrir(-1, new VirtualTrainer12 { OriginalTrainerName = string.Empty, Version = GameVersion.RD, Language = 0, TID16 = 0 });

    public void Editar(int i)
    {
        var l = Lista();
        if ((uint)i < (uint)l.Count) Abrir(i, l[i]);
    }

    private void Abrir(int indice, VirtualTrainer12 p)
    {
        _indiceEditado = indice; _version = p.Version; _idioma = p.Language;
        NombreEntrenador = p.OriginalTrainerName; Tid = p.TID16.ToString(CultureInfo.InvariantCulture);
        Avisar(null);
        Editando = true;
        NotificarEditor();
    }

    public void Quitar(int i)
    {
        var l = Lista();
        if ((uint)i >= (uint)l.Count) return;
        l.RemoveAt(i);
        Aplicar(l);
        if (Editando) Cancelar();
    }

    [RelayCommand]
    public void Cancelar() { Editando = false; _indiceEditado = -1; Avisar(null); NotificarEditor(); }

    [RelayCommand]
    private void ElegirVersion()
    {
        IReadOnlyList<OpcionSelector> Opciones() => [.. Versiones.Select((v, i) => new OpcionSelector(i, NombreVersion(v)))];
        _abrirHoja(new SelectorHojaViewModel(IdiomaInterfaz.T("Ajustes.Perfiles.Version"), Opciones(), Array.IndexOf(Versiones, _version), o => { _version = Versiones[o.Id]; NotificarEditor(); },
            actualizarOpciones: Opciones, tituloActual: () => IdiomaInterfaz.T("Ajustes.Perfiles.Version")));
    }

    [RelayCommand]
    private void ElegirIdioma()
    {
        IReadOnlyList<OpcionSelector> Opciones() => [.. Idiomas.Select((v, i) => new OpcionSelector(i, NombreIdioma(v)))];
        _abrirHoja(new SelectorHojaViewModel(IdiomaInterfaz.T("Ajustes.Perfiles.Idioma"), Opciones(), Array.IndexOf(Idiomas, _idioma), o => { _idioma = Idiomas[o.Id]; NotificarEditor(); },
            actualizarOpciones: Opciones, tituloActual: () => IdiomaInterfaz.T("Ajustes.Perfiles.Idioma")));
    }

    /// <summary>Lo que impide guardar el perfil que se está editando (clave del texto y sus datos), o null si vale. Son las condiciones con las que el Core lo tomaría en cuenta (<c>BankStorageFacade.EvaluateTrainer1/2</c>).</summary>
    public (string Clave, object[] Args)? Validar(string nombre, string tid, GameVersion version, int idioma, out ushort valorTid)
    {
        valorTid = 0;
        if (!int.TryParse(tid.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var t) || t is < 0 or > TidMaximo) return ("Ajustes.Perfiles.TidInvalido", []);
        valorTid = (ushort)t;
        if (nombre.Length > LargoMaximoDe(idioma)) return ("Ajustes.Perfiles.NombreLargo", [LargoMaximoDe(idioma)]);
        if (version == GameVersion.BU && idioma is not (0 or (int)LanguageID.Japanese)) return ("Ajustes.Perfiles.AzulJapones", []);       // BankStorageFacade.IsVersionCompatible1
        if (version == GameVersion.C && idioma == (int)LanguageID.Korean) return ("Ajustes.Perfiles.CristalCoreano", []);                      // BankStorageFacade.IsVersionCompatible2
        return null;
    }

    [RelayCommand]
    public void Guardar()
    {
        var nombre = (NombreEntrenador ?? string.Empty).Trim();
        if (Validar(nombre, Tid ?? string.Empty, _version, _idioma, out var tid) is { } error) { Avisar(error.Clave, error.Args); return; }
        var perfil = new VirtualTrainer12 { OriginalTrainerName = nombre, Version = _version, Language = _idioma, TID16 = tid };
        var l = Lista();
        if (_indiceEditado >= 0 && _indiceEditado < l.Count) l[_indiceEditado] = perfil; else l.Add(perfil);
        Aplicar(l);
        Cancelar();
    }
}
