// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using PKHeX.Core;
using PKHeX.Core.Searching;

namespace AutoLegalidad.Compartido;

/// <summary>Un Pokémon de un lugar: especie y forma, cómo se consigue (el tipo ya en el idioma de quien llama), el rango de niveles de todas sus apariciones allí y el juego de la tabla.</summary>
public sealed record DatosPokemonLugar(ushort Especie, byte Forma, EntityContext Contexto, string Nombre, string Tipo, int NivelMin, int NivelMax, GameVersion Version);

/// <summary>Un lugar del juego con los Pokémon que se encuentran en él.</summary>
public sealed record DatosLugar(string Nombre, IReadOnlyList<DatosPokemonLugar> Pokemon)
{
    public int Especies => Pokemon.Select(p => p.Especie).Distinct().Count();
}

/// <summary>
/// I-04 (auditoría de diciembre, decisión de Adrian del 7-dic): «Pokémon por lugar», la parte que Android y el escritorio comparten. Lo que busca el generador de encuentros (las tablas del Core) para
/// TODAS las especies, solo del juego de la partida abierta y solo de lo que tiene un lugar (salvajes, fijos y regalos, intercambios), agrupado por el nombre del lugar que da el Core (la lógica de
/// <c>GetEncounterLocation</c> con los textos de quien llama). No inventa nada: si el Core no sabe el lugar de un encuentro, va a «sin lugar conocido». Los textos y las pantallas son de cada lado.
/// </summary>
public static class PorLugarModelo
{
    /// <summary>Los tipos de encuentro que tienen lugar: salvajes, fijos y regalos, intercambios.</summary>
    public static IReadOnlyList<EncounterTypeGroup> Tipos { get; } = [EncounterTypeGroup.Slot, EncounterTypeGroup.Static, EncounterTypeGroup.Trade];

    /// <summary>
    /// El tipo de un encuentro por su clase del Core (el <c>LongName</c> del Core está en inglés). Las clases siguen un patrón fijo (<c>EncounterSlot*</c>, <c>EncounterStatic*</c>, <c>EncounterTrade*</c>,
    /// <c>EncounterEgg*</c>; las tarjetas son <c>MysteryGift</c>). <see langword="null"/> si no encaja con ninguno.
    /// </summary>
    public static EncounterTypeGroup? Clase(IEncounterInfo e)
    {
        if (e is MysteryGift) return EncounterTypeGroup.Mystery;
        var n = e.GetType().Name;
        if (n.StartsWith("EncounterSlot", StringComparison.Ordinal)) return EncounterTypeGroup.Slot;
        if (n.StartsWith("EncounterTrade", StringComparison.Ordinal)) return EncounterTypeGroup.Trade;
        if (n.StartsWith("EncounterEgg", StringComparison.Ordinal) || e.IsEgg) return EncounterTypeGroup.Egg;
        if (n.StartsWith("EncounterStatic", StringComparison.Ordinal) || n.StartsWith("EncounterGift", StringComparison.Ordinal)) return EncounterTypeGroup.Static;
        return null;
    }

    /// <summary>
    /// La búsqueda: <c>SearchDatabase</c> del generador de encuentros de PKHeX con los tipos de <see cref="Tipos"/>, cualquier especie, la versión de la partida y el filtro de especies que la partida no admite.
    /// Hace lo mismo que <c>ModeloEncuentros.Buscar</c> de Android para este caso. La lista de tipos del Core es global: se hace bajo <paramref name="cerrojo"/> (el de legalidad de quien llama) para no
    /// pisar a otro análisis. Cancelable entre especies; <paramref name="avance"/> recibe (especie actual, total) cada 16 especies.
    /// </summary>
    public static List<IEncounterInfo> Buscar(SaveFile sav, object cerrojo, CancellationToken cancelar = default, Action<int, int>? avance = null)
    {
        lock (cerrojo)
        {
            EncounterMovesetGenerator.PriorityList = [.. Tipos];
            try { return BuscarSinCerrojo(sav, cancelar, avance); }
            finally { EncounterMovesetGenerator.ResetFilters(); }
        }
    }

    private static List<IEncounterInfo> BuscarSinCerrojo(SaveFile sav, CancellationToken cancelar, Action<int, int>? avance)
    {
        var settings = new SearchSettings { Context = sav.Context, Generation = sav.Generation, Species = 0, Version = sav.Version };
        var pk = sav.BlankPKM;
        var versions = (ReadOnlyMemory<GameVersion>)settings.GetVersions(sav).ToArray().Where(static v => v.Context.IsValid).ToArray();   // sin Winds y Waves, que el Core no sabe generar
        var pt = sav.Personal;
        var encuentros = new List<IEncounterInfo>();
        for (var s = 1; s <= sav.MaxSpeciesID; s++)
        {
            cancelar.ThrowIfCancellationRequested();
            if (s % 16 == 1) avance?.Invoke(s - 1, sav.MaxSpeciesID);
            var pi = pt.GetFormEntry((ushort)s, 0);
            for (byte form = 0; form < pi.FormCount; form++)
            {
                if (FormInfo.IsBattleOnlyForm((ushort)s, form, pk.Format)) continue;
                pk.Species = (ushort)s;
                pk.Form = form;
                pk.SetGender(pk.GetSaneGender());
                EncounterMovesetGenerator.OptimizeCriteria(pk, sav);
                encuentros.AddRange(EncounterMovesetGenerator.GenerateEncounters(pk, ReadOnlyMemory<ushort>.Empty, versions));
            }
        }
        IEnumerable<IEncounterInfo> resultado = encuentros.Distinct((IEqualityComparer<IEncounterInfo>)(object)ReferenceEqualityComparer.Instance);   // los repetidos, por referencia
        if (EntityPresenceFilters.GetFilterGeneric<IEncounterInfo>(sav.Context) is { } filtro) resultado = resultado.Where(filtro);
        var lista = resultado.ToList();
        cancelar.ThrowIfCancellationRequested();
        return lista;
    }

    /// <summary>Agrupa por el nombre del lugar y, dentro de cada uno, por especie, forma, tipo y juego, con el rango de niveles. Los lugares van por orden alfabético sin tildes y «sin lugar» al final.</summary>
    /// <param name="sinLugar">El nombre del grupo de lo que el Core no sabe situar.</param>
    /// <param name="tipo">El nombre en el idioma de quien llama de cada encuentro (por ejemplo «Salvaje»).</param>
    public static IReadOnlyList<DatosLugar> Agrupar(IEnumerable<IEncounterInfo> encuentros, GameStrings textos, string sinLugar, Func<IEncounterInfo, string> tipo)
    {
        var cultura = CultureInfo.CurrentCulture.CompareInfo;
        return [.. encuentros
            .GroupBy(e => Lugar(e, textos) ?? sinLugar)
            .Select(g => new DatosLugar(g.Key, [.. g
                .GroupBy(e => (e.Species, e.Form, Tipo: tipo(e), e.Version))
                .Select(p => new DatosPokemonLugar(p.Key.Species, p.Key.Form, p.First().Context, Nombre(p.Key.Species, p.Key.Form, p.First().Context, textos), p.Key.Tipo,
                    p.Min(e => (int)e.LevelMin), p.Max(e => (int)e.LevelMax), p.Key.Version))
                .OrderBy(p => p.Especie).ThenBy(p => p.Forma).ThenBy(p => p.Tipo, StringComparer.CurrentCulture)]))
            .OrderBy(l => l.Nombre == sinLugar ? 1 : 0)
            .ThenBy(l => l.Nombre, Comparer<string>.Create((a, b) => cultura.Compare(a, b, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace)))];
    }

    /// <summary>
    /// El lugar del encuentro, o null si no tiene (o el Core no lo nombra). Es <c>ILocation.GetEncounterLocation</c> pero con <paramref name="textos"/>: aquel usa <c>GameInfo.Strings</c>, global y en inglés
    /// salvo que alguien cambie <c>GameInfo.CurrentLanguage</c>.
    /// </summary>
    public static string? Lugar(IEncounterInfo e, GameStrings textos)
    {
        try
        {
            if (e is not ILocation l) return null;
            var lugar = l.GetLocation();
            if (lugar == 0) return null;
            var nombre = textos.GetLocationName(lugar != l.Location, lugar, e.Generation, e.Generation, e.Version);
            return string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim();
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or IndexOutOfRangeException) { return null; }
    }

    /// <summary>El nombre de la especie con su forma entre paréntesis si la tiene.</summary>
    public static string Nombre(ushort especie, byte forma, EntityContext contexto, GameStrings t)
    {
        var nombre = especie < t.Species.Count ? t.Species[especie] : "#" + especie;
        if (forma == 0) return nombre;
        try
        {
            var formas = FormConverter.GetFormList(especie, t.Types, t.forms, GameInfo.GenderSymbolUnicode, contexto);
            return forma < formas.Length && !string.IsNullOrWhiteSpace(formas[forma]) ? $"{nombre} ({formas[forma]})" : nombre;
        }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException) { return nombre; }
    }

    /// <summary>Filtro del buscador: por nombre de lugar o de Pokémon, sin tildes ni mayúsculas.</summary>
    public static bool Coincide(string nombreLugar, IEnumerable<string> nombresPokemon, string filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro)) return true;
        var c = CultureInfo.CurrentCulture.CompareInfo;
        const CompareOptions o = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        var f = filtro.Trim();
        return c.IndexOf(nombreLugar, f, o) >= 0 || nombresPokemon.Any(n => c.IndexOf(n, f, o) >= 0);
    }

    public static bool Coincide(DatosLugar l, string filtro) => Coincide(l.Nombre, l.Pokemon.Select(p => p.Nombre), filtro);
}
