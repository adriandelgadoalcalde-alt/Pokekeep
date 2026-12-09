// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Un Pokémon que puede salir en una incursión: sus estrellas (dependen del avance en la historia) y si saldría variocolor.</summary>
public sealed record CandidatoIncursion(ushort Especie, byte Forma, byte Estrellas, string Nombre, bool Variocolor);

/// <summary>
/// Una incursión activa de la partida. <see cref="Calculable"/> es false en las de evento (distribución y 7 estrellas): sus Pokémon vienen de los datos del evento, que la partida no guarda en
/// las tablas del Core, así que no se dicen. Su variocolor sí sale de la semilla, salvo que el evento lo fije.
/// </summary>
public sealed record IncursionVista(TeraRaidOrigin Origen, int Numero, uint Zona, uint Semilla, TeraRaidContentType Contenido, bool SemillaVariocolor, bool Calculable, IReadOnlyList<CandidatoIncursion> Candidatos)
{
    /// <summary>Variocolor seguro: la semilla lo da y, si se sabe qué sale, al menos uno de los posibles no lo impide.</summary>
    public bool Variocolor => Calculable ? Candidatos.Any(c => c.Variocolor) : SemillaVariocolor && Contenido != TeraRaidContentType.Might7;
}

/// <summary>
/// I-08 (auditoría de diciembre, decisión de Adrian del 7-dic): buscador de incursiones teracristal variocolor sobre la partida abierta de Escarlata o Púrpura. Lo que hace TeraFinder, con la lógica
/// del propio Core:
/// <list type="bullet">
/// <item>Variocolor: las tres primeras tiradas de <c>Encounter9RNG.GenerateData</c> con la semilla de la incursión (constante de cifrado, ID del entrenador falso y PID, una sola tirada de
/// variocolor en las incursiones); lo es si el PID sale variocolor para esa ID falsa.</item>
/// <item>Qué sale: los encuentros Tera del Core (<see cref="EncounterPossible9"/> con todas las especies) del mapa de esa lista cuyas estrellas y peso casan con la semilla en el juego de la partida
/// (<see cref="Tera9RNG.IsMatchStarChoice"/> solo con el peso de Escarlata o de Púrpura). Las estrellas dependen del avance en la historia, que la partida no dice: salen todas las que la semilla permite.</item>
/// </list>
/// Solo lee: no toca la partida.
/// </summary>
public static class BuscadorIncursiones
{
    public static bool Aplica(SaveFile sav) => sav is SAV9SV;

    public static IEnumerable<(TeraRaidOrigin Origen, RaidSpawnList9 Lista)> Listas(SAV9SV sav)
    {
        yield return (TeraRaidOrigin.Paldea, sav.RaidPaldea);
        if (sav.SaveRevision >= 1) yield return (TeraRaidOrigin.Kitakami, sav.RaidKitakami);
        if (sav.SaveRevision >= 2) yield return (TeraRaidOrigin.BlueberryAcademy, sav.RaidBlueberry);
    }

    public static TeraRaidMapParent Mapa(TeraRaidOrigin origen) => origen switch
    {
        TeraRaidOrigin.Kitakami => TeraRaidMapParent.Kitakami,
        TeraRaidOrigin.BlueberryAcademy => TeraRaidMapParent.Blueberry,
        _ => TeraRaidMapParent.Paldea,
    };

    /// <summary>Si la semilla de una incursión da un Pokémon variocolor (cuando el encuentro no lo fija).</summary>
    public static bool EsVariocolor(uint semilla)
    {
        var rand = new Xoroshiro128Plus(semilla);
        _ = rand.NextInt(uint.MaxValue);              // constante de cifrado
        var idFalsa = (uint)rand.NextInt();
        var pid = (uint)rand.NextInt();
        return ShinyUtil.GetShinyXor(pid, idFalsa) < 16;
    }

    /// <summary>Todos los encuentros Tera del Core, por mapa (la misma lista para cualquier partida).</summary>
    private static readonly Lazy<ILookup<TeraRaidMapParent, EncounterTera9>> Tera = new(() =>
    {
        EvoCriteria[] todas = [.. Enumerable.Range(1, PersonalTable.SV.MaxSpeciesID).Select(e => new EvoCriteria { Species = (ushort)e, LevelMax = 100 })];
        var lista = new List<EncounterTera9>();
        // El enumerador solo recorre lo estático con SL o VL (con SV no devuelve nada). Las tablas Tera son las mismas para los dos juegos: cada encuentro lleva su peso en Escarlata y en Púrpura.
        foreach (var e in new EncounterPossible9(todas, EncounterTypeGroup.Static, GameVersion.SL))
            if (e is EncounterTera9 t) lista.Add(t);
        return lista.ToLookup(t => t.Map);
    });

    /// <summary>Lo que puede salir con esa semilla en ese mapa, en el juego <paramref name="version"/> (Escarlata o Púrpura).</summary>
    public static IReadOnlyList<CandidatoIncursion> Candidatos(uint semilla, TeraRaidMapParent mapa, TeraRaidContentType contenido, GameVersion version, GameStrings textos)
    {
        var escarlata = version != GameVersion.VL;
        var variocolor = EsVariocolor(semilla);
        return [.. Tera.Value[mapa]
            .Where(t => contenido == TeraRaidContentType.Black6 ? t.Stars == 6 : t.Stars < 6)
            .Where(t => escarlata ? t.IsAvailableHostScarlet : t.IsAvailableHostViolet)
            .Where(t => Tera9RNG.IsMatchStarChoice(semilla, t.Stars, t.RandRate, escarlata ? t.RandRateMinScarlet : (short)-1, escarlata ? (short)-1 : t.RandRateMinViolet, t.Map))
            .Select(t => new CandidatoIncursion(t.Species, t.Form, t.Stars, Nombre(t.Species, t.Form, textos), t.Shiny switch { Shiny.Always => true, Shiny.Never => false, _ => variocolor }))
            .DistinctBy(c => (c.Especie, c.Forma, c.Estrellas))
            .OrderBy(c => c.Estrellas).ThenBy(c => c.Especie)];
    }

    /// <summary>Las incursiones activas de todas las listas de la partida (en el hilo que llama).</summary>
    public static IReadOnlyList<IncursionVista> Buscar(SAV9SV sav, GameStrings textos, CancellationToken cancelar = default)
    {
        var r = new List<IncursionVista>();
        foreach (var (origen, lista) in Listas(sav))
        {
            for (var i = 0; i < lista.CountUsed; i++)
            {
                cancelar.ThrowIfCancellationRequested();
                var d = lista.GetRaid(i);
                if (!d.IsEnabled) continue;
                var calculable = d.Content is TeraRaidContentType.Base05 or TeraRaidContentType.Black6;
                var candidatos = calculable ? Candidatos(d.Seed, Mapa(origen), d.Content, sav.Version, textos) : [];
                r.Add(new IncursionVista(origen, i + 1, d.AreaID, d.Seed, d.Content, EsVariocolor(d.Seed), calculable, candidatos));
            }
        }
        return r;
    }

    private static string Nombre(ushort especie, byte forma, GameStrings t)
    {
        var nombre = especie < t.Species.Count ? t.Species[especie] : "#" + especie;
        if (forma == 0 || forma >= EncounterUtil.FormDynamic) return nombre;
        try
        {
            var formas = FormConverter.GetFormList(especie, t.Types, t.forms, GameInfo.GenderSymbolUnicode, EntityContext.Gen9);
            return forma < formas.Length && !string.IsNullOrWhiteSpace(formas[forma]) ? $"{nombre} ({formas[forma]})" : nombre;
        }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException) { return nombre; }
    }
}
