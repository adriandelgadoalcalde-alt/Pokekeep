// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Herramientas.Encuentros;

/// <summary>Un Pokémon de un lugar: especie y forma, cómo se consigue (salvaje, fijo, intercambio), el rango de niveles de todas sus apariciones allí y el juego de la tabla.</summary>
public sealed record PokemonEnLugar(ushort Especie, byte Forma, EntityContext Contexto, string Nombre, string Tipo, int NivelMin, int NivelMax, GameVersion Version)
{
    public string Niveles => NivelMin == NivelMax ? IdiomaInterfaz.F("PorLugar.Nivel", NivelMin) : IdiomaInterfaz.F("PorLugar.Niveles", NivelMin, NivelMax);
}

/// <summary>Un lugar del juego con los Pokémon que se encuentran en él.</summary>
public sealed record LugarEncuentros(string Nombre, IReadOnlyList<PokemonEnLugar> Pokemon)
{
    public int Especies => Pokemon.Select(p => p.Especie).Distinct().Count();
}

/// <summary>
/// I-04 (auditoría de diciembre, decisión de Adrian del 7-dic): «Pokémon por lugar». Lo mismo que busca el generador de encuentros (<see cref="ModeloEncuentros.Buscar"/>, las tablas del Core) para TODAS las
/// especies, solo del juego de la partida abierta y solo de lo que tiene un lugar (salvajes, fijos y regalos, intercambios), agrupado por el nombre del lugar que da el Core
/// (la lógica de <c>GetEncounterLocation</c>, con los textos de la sesión: el idioma de la interfaz). No inventa nada: si el Core no sabe el lugar de un encuentro, va a «Sin lugar conocido».
/// </summary>
public static class PorLugar
{
    public static IReadOnlyList<EncounterTypeGroup> Tipos { get; } = [EncounterTypeGroup.Slot, EncounterTypeGroup.Static, EncounterTypeGroup.Trade];

    /// <summary>Los filtros de la búsqueda: cualquier especie, la versión de la partida y los tipos con lugar.</summary>
    public static FiltrosEncuentros Filtros(SaveFile sav) => FiltrosEncuentros.Vacios with { Version = sav.Version, Tipos = Tipos };

    /// <summary>Busca y agrupa (en el hilo que llama: la pantalla lo lanza en segundo plano). Cancelable entre especies.</summary>
    public static IReadOnlyList<LugarEncuentros> Cargar(SaveFile sav, GameStrings textos, CancellationToken cancelar = default, IProgress<AvanceTrabajo>? avance = null)
    {
        // Ajustes propios, no los del usuario: sin especie la búsqueda del generador puede devolver nada (ReturnNoneIfEmptySearch), y aquí se quiere todo lo que el juego tiene.
        var ajustes = new EncounterDatabaseSettings { ReturnNoneIfEmptySearch = false, FilterUnavailableSpecies = true };
        return Agrupar(ModeloEncuentros.Buscar(sav, Filtros(sav), ajustes, cancelar, avance), textos);
    }

    public static IReadOnlyList<LugarEncuentros> Agrupar(IEnumerable<IEncounterInfo> encuentros, GameStrings textos)
        => [.. PorLugarModelo.Agrupar(encuentros, textos, IdiomaInterfaz.T("PorLugar.SinLugar"), ModeloEncuentros.Tipo)   // 1.4.0: el agrupado es el mismo del escritorio (AutoLegalidad.Compartido)
            .Select(l => new LugarEncuentros(l.Nombre, [.. l.Pokemon.Select(p => new PokemonEnLugar(p.Especie, p.Forma, p.Contexto, p.Nombre, p.Tipo, p.NivelMin, p.NivelMax, p.Version))]))];

    /// <summary>El lugar del encuentro, o null si no tiene (o el Core no lo nombra), con los textos de la sesión (ver <see cref="PorLugarModelo.Lugar"/>).</summary>
    public static string? Lugar(IEncounterInfo e, GameStrings textos) => PorLugarModelo.Lugar(e, textos);

    /// <summary>Filtro del buscador: por nombre de lugar o de Pokémon, sin tildes ni mayúsculas.</summary>
    public static bool Coincide(LugarEncuentros l, string filtro) => PorLugarModelo.Coincide(l.Nombre, l.Pokemon.Select(p => p.Nombre), filtro);
}
