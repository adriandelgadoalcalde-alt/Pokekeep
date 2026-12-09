// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de «Pokémon por lugar» (I-04) en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class PorLugarTextos
{
    public static string Menu => AppIdioma.T("Pokémon por lugar…", "Pokémon by location…");
    public static string MenuAyuda => AppIdioma.T("Qué Pokémon salen en cada ruta, cueva o ciudad del juego de la partida, cómo se consiguen y a qué nivel", "Which Pokémon appear on each route, cave or town of the save's game, how to get them and at what level");
    public static string Titulo => AppIdioma.T("Pokémon por lugar", "Pokémon by location");
    public static string Subtitulo(string juego) => AppIdioma.F("Encuentros salvajes, fijos e intercambios de {0}, según las tablas de PKHeX", "Wild, static and trade encounters in {0}, from PKHeX's tables", juego);
    public static string Cargando => AppIdioma.T("Leyendo los encuentros del juego…", "Reading the game's encounters…");
    public static string CargandoAvance(int n, int total) => AppIdioma.F("Leyendo los encuentros del juego… {0} de {1} especies", "Reading the game's encounters… {0} of {1} species", n, total);
    public static string Buscar => AppIdioma.T("Lugar o Pokémon", "Location or Pokémon");
    public static string BuscarAyuda => AppIdioma.T("Filtra los lugares por su nombre o por el de un Pokémon que sale en ellos", "Filters the locations by their name or by the name of a Pokémon found there");
    public static string Ninguno => AppIdioma.T("Ningún lugar coincide con la búsqueda.", "No location matches the search.");
    public static string SinLugar => AppIdioma.T("Sin lugar conocido", "No known location");
    public static string Lugares(int n) => n == 1 ? AppIdioma.F("{0} lugar", "{0} location", n) : AppIdioma.F("{0} lugares", "{0} locations", n);
    public static string Especies(int n) => n == 1 ? AppIdioma.F("{0} especie", "{0} species", n) : AppIdioma.F("{0} especies", "{0} species", n);
    public static string Nivel(int n) => AppIdioma.F("Nv. {0}", "Lv. {0}", n);
    public static string Niveles(int min, int max) => min == max ? Nivel(min) : AppIdioma.F("Nv. {0}-{1}", "Lv. {0}-{1}", min, max);
    public static string ColumnaPokemon => AppIdioma.T("Pokémon", "Pokémon");
    public static string ColumnaComo => AppIdioma.T("Cómo se consigue", "How to get it");
    public static string ColumnaNivel => AppIdioma.T("Nivel", "Level");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string SinPartida => AppIdioma.T("Abre primero una partida.", "Open a save first.");
    public static string Error(string motivo) => AppIdioma.F("No se pudieron leer los encuentros: {0}", "The encounters could not be read: {0}", motivo);

    /// <summary>Cómo se consigue un encuentro, en el idioma de la interfaz.</summary>
    public static string Tipo(IEncounterInfo e) => PorLugarModelo.Clase(e) switch
    {
        EncounterTypeGroup.Slot => AppIdioma.T("Salvaje", "Wild"),
        EncounterTypeGroup.Static => AppIdioma.T("Encuentro fijo o regalo", "Static encounter or gift"),
        EncounterTypeGroup.Trade => AppIdioma.T("Intercambio", "Trade"),
        EncounterTypeGroup.Egg => AppIdioma.T("Huevo", "Egg"),
        EncounterTypeGroup.Mystery => AppIdioma.T("Regalo misterioso", "Mystery Gift"),
        _ => e is IEncounterable ie ? ie.LongName : e.GetType().Name,
    };
}

/// <summary>I-04 en el escritorio (1.4.0): lee los encuentros del juego de la partida y los agrupa por lugar con la misma lógica que Android (<see cref="PorLugarModelo"/>). Solo lee: no toca la partida.</summary>
public static class PorLugarEscritorio
{
    /// <summary>La lista de tipos de encuentro del Core es global: la búsqueda se hace bajo este cerrojo.</summary>
    public static object Cerrojo { get; } = new();

    public static IReadOnlyList<DatosLugar> Cargar(SaveFile sav, GameStrings textos, CancellationToken cancelar = default, Action<int, int>? avance = null)
        => PorLugarModelo.Agrupar(PorLugarModelo.Buscar(sav, Cerrojo, cancelar, avance), textos, PorLugarTextos.SinLugar, PorLugarTextos.Tipo);
}
