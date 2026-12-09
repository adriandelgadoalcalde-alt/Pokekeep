// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.Modelo;
using Pokekeep.Mobile.Ui.ViewModels;
using Pokekeep.Sprites;

namespace Pokekeep.Mobile.Ui.Herramientas.Encuentros;

/// <summary>Una fila de la lista de lugares.</summary>
public sealed partial class LugarVm(LugarEncuentros lugar, Action<LugarVm> abrir) : ObservableObject
{
    public LugarEncuentros Lugar { get; } = lugar;
    public string Nombre => Lugar.Nombre;
    public string Resumen => IdiomaInterfaz.P("PorLugar.Especies", Lugar.Especies);
    public string Accesible => $"{Nombre}, {Resumen}";
    [RelayCommand] private void Abrir() => abrir(this);
}

/// <summary>Un Pokémon del lugar abierto, listo para pintar con su sprite.</summary>
public sealed class PokemonEnLugarVm(PokemonEnLugar p, ModoSprites modo)
{
    public PokemonEnLugar Datos { get; } = p;
    public int Especie => p.Especie;
    public int Forma => p.Forma;
    public int Contexto => (int)p.Contexto;
    public ModoSprites Modo { get; } = modo;
    public string Nombre => p.Nombre;
    public string Detalle => $"{p.Tipo} · {p.Niveles}";
    public string Accesible => $"{Nombre}, {Detalle}";
}

/// <summary>
/// I-04: «Más &gt; Herramientas &gt; Pokémon por lugar». Al abrir carga en segundo plano (con avance y «Cancelar») todos los encuentros con lugar del juego de la partida (<see cref="PorLugar"/>); se buscan lugares por
/// su nombre o por el de un Pokémon, y al tocar uno se ven sus Pokémon con cómo se consiguen y a qué nivel. Solo lee: no toca la partida.
/// </summary>
public sealed partial class PorLugarViewModel : HerramientaViewModel, IConAtrasPropio
{
    public const int LugaresPorPagina = 60;
    private IReadOnlyList<LugarEncuentros> _todos = [];
    private IReadOnlyList<LugarEncuentros> _filtrados = [];
    private int _paginas = 1;
    private readonly ModoSprites _modo;

    public PorLugarViewModel(ContextoHerramienta contexto, Action volver) : base(contexto, volver)
    {
        var sesion = Sesion ?? throw new InvalidOperationException(DefHerramienta.SinPartida);
        _modo = sesion.ModoSprites;
        Juego = NombresJuego.Oficial(sesion.Guardado.Version);
        Carga = CargarAsync();
    }

    public override string Titulo => IdiomaInterfaz.T("PorLugar.Titulo");
    public string Subtitulo => IdiomaInterfaz.F("PorLugar.Subtitulo", Juego);
    public string Juego { get; }

    /// <summary>La carga inicial (las pruebas la esperan).</summary>
    public Task Carga { get; private set; }

    public ObservableCollection<LugarVm> Lugares { get; } = [];
    public ObservableCollection<PokemonEnLugarVm> PokemonDelLugar { get; } = [];

    [ObservableProperty] private string _filtro = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(VeLista), nameof(VeDetalle), nameof(TituloDetalle), nameof(ResumenDetalle))] private LugarVm? _elegido;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(VeLista), nameof(SinResultados))] private bool _cargado;
    [ObservableProperty] private bool _hayMas;
    [ObservableProperty] private string _textoMas = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(SinResultados))] private string _resumen = string.Empty;

    public bool VeLista => Cargado && Elegido is null;
    public bool VeDetalle => Elegido is not null;
    public bool SinResultados => Cargado && _filtrados.Count == 0;
    public string TituloDetalle => Elegido?.Nombre ?? string.Empty;
    public string ResumenDetalle => Elegido?.Resumen ?? string.Empty;
    public bool PuedeReintentar => !Cargado && !Ocupado;

    partial void OnFiltroChanged(string value) { _paginas = 1; Filtrar(); }

    private async Task CargarAsync()
    {
        var sesion = Sesion!;
        var r = await EjecutarAsync(IdiomaInterfaz.T("PorLugar.Cargando"), (ct, avance) => PorLugar.Cargar(sesion.Guardado, sesion.Textos, ct, avance)).ConfigureAwait(true);
        if (r is null) { OnPropertyChanged(nameof(PuedeReintentar)); return; }
        Poner(r);
    }

    /// <summary>Para el gate visual y las pruebas: carga en el hilo que llama.</summary>
    public void CargarSincrono()
    {
        var sesion = Sesion!;
        Poner(PorLugar.Cargar(sesion.Guardado, sesion.Textos));
    }

    private void Poner(IReadOnlyList<LugarEncuentros> lugares)
    {
        _todos = lugares;
        Estado = string.Empty;
        Cargado = true;
        OnPropertyChanged(nameof(PuedeReintentar));
        Filtrar();
    }

    [RelayCommand]
    private void Reintentar() { if (!Ocupado && !Cargado) Carga = CargarAsync(); }

    private void Filtrar()
    {
        _filtrados = [.. _todos.Where(l => PorLugar.Coincide(l, Filtro))];
        var n = Math.Min(_filtrados.Count, _paginas * LugaresPorPagina);
        Lugares.Clear();
        foreach (var l in _filtrados.Take(n)) Lugares.Add(new LugarVm(l, AbrirLugar));
        HayMas = _filtrados.Count > n;
        TextoMas = HayMas ? IdiomaInterfaz.F("CompletarJuego.MostrarRestantes", _filtrados.Count - n) : string.Empty;
        Resumen = Cargado ? IdiomaInterfaz.P("PorLugar.Lugares", _filtrados.Count) : string.Empty;
    }

    [RelayCommand] private void MostrarMas() { _paginas++; Filtrar(); }

    private void AbrirLugar(LugarVm l)
    {
        PokemonDelLugar.Clear();
        foreach (var p in l.Lugar.Pokemon) PokemonDelLugar.Add(new PokemonEnLugarVm(p, _modo));
        Elegido = l;
    }

    [RelayCommand] private void VolverALugares() { Elegido = null; PokemonDelLugar.Clear(); }

    /// <summary>Atrás del sistema: desde un lugar, a la lista; desde la lista, se cierra la pantalla.</summary>
    public bool Atras()
    {
        if (Elegido is null) return false;
        VolverALugares();
        return true;
    }
}
