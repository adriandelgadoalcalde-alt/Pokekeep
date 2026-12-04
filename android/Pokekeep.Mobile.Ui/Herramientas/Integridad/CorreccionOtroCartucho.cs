// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;

/// <summary>Un Pokémon de la partida con el ID de la partida aunque nació en otra edición: su casilla, cómo está y, si basta con cambiar el ID, cómo queda (null: hace falta el motor).</summary>
public sealed record CasoOtroCartucho(ISlotInfo Casilla, PKM Original, PKM? Reasignado)
{
    public string Nombre => SpeciesName.GetSpeciesNameGeneration(Original.Species, (int)LanguageID.Spanish, Original.Format);
}

/// <summary>
/// 1.3.1, «Corregir el ID de otra edición» (lo pidió Adrian el 4-dic-2026 tras ver 504 avisos en su SoulSilver): lo generado antes de la 1.3.1 que nació en otra edición lleva el ID de la partida y el
/// análisis conjunto del Core lo marca («uso compartido del ID de Entrenador en varias versiones», <c>BulkSharingTrainerVersion</c>). Se le pone el ID fijo de «tu otro cartucho»
/// (<see cref="OtherCartridge"/>, la misma regla que usa ya el motor al generar): mismo nombre, sexo e idioma.
/// <para>
/// Cambiar el ID cambia la cuenta del variocolor y, en algunos orígenes, la relación entre el PID y el ID (Gen 5, semillas de Espada y Escudo): por eso cada cambio se valida con el análisis oficial y solo se acepta
/// si el Pokémon no queda peor que estaba y conserva su variocolor. Si no, se devuelve sin <see cref="CasoOtroCartucho.Reasignado"/> y la pantalla lo pasa por el motor de Pokekeep. Los clones no se tocan.
/// </para>
/// </summary>
public static class CorreccionOtroCartucho
{
    /// <summary>Cuántos Pokémon de la partida llevan su ID aunque nacieron en otra edición (rápido: sin análisis de legalidad).</summary>
    public static int Contar(SaveFile sav) => Casillas(sav).Count(c => OtherCartridge.HasPlayersIdFromOtherEdition(sav, c.Entity));

    /// <summary>Los casos a corregir, con el cambio de ID ya validado cuando basta con él. Caro (dos análisis por Pokémon): en un hilo aparte.</summary>
    public static IReadOnlyList<CasoOtroCartucho> Buscar(SaveFile sav, CancellationToken cancelar = default)
    {
        var casos = new List<CasoOtroCartucho>();
        foreach (var c in Casillas(sav))
        {
            cancelar.ThrowIfCancellationRequested();
            if (!OtherCartridge.HasPlayersIdFromOtherEdition(sav, c.Entity) || !c.Source.CanWriteTo(sav)) continue;
            casos.Add(new CasoOtroCartucho(c.Source, c.Entity, Reasignar(sav, c.Entity, c.Source.Type)));
        }
        return casos;
    }

    /// <summary>El Pokémon con el ID de su otro cartucho si sigue igual de legal y conserva el variocolor; null si no.</summary>
    public static PKM? Reasignar(SaveFile sav, PKM pk, StorageSlotType tipo)
    {
        var nuevo = ConIdDeSuCartucho(sav, pk);
        if (nuevo.IsShiny != pk.IsShiny) return null;
        int antes, despues;
        lock (Pokekeep.Sprites.LegalityGate.Cerrojo)
        {
            antes = Fallos(new LegalityAnalysis(pk, sav.Personal, tipo));
            despues = Fallos(new LegalityAnalysis(nuevo, sav.Personal, tipo));
        }
        return despues <= antes ? nuevo : null;
    }

    /// <summary>Copia de <paramref name="pk"/> con el ID fijo de la edición en la que nació (sin validar).</summary>
    public static PKM ConIdDeSuCartucho(SaveFile sav, PKM pk)
    {
        var nuevo = pk.Clone();
        nuevo.ID32 = OtherCartridge.Id32(sav.ID32, pk.Version);
        nuevo.RefreshChecksum();
        return nuevo;
    }

    private static int Fallos(LegalityAnalysis la) => la.Results.Count(r => r.Judgement == Severity.Invalid);

    private static List<SlotCache> Casillas(SaveFile sav)
    {
        var lista = new List<SlotCache>();
        SlotInfoLoader.AddFromSaveFile(sav, lista);
        lista.RemoveAll(c => c.Entity.Species == 0 || c.Entity.Species > c.Entity.MaxSpeciesID || !c.Entity.ChecksumValid || c.Source is not (SlotInfoBox or SlotInfoParty));
        return lista;
    }
}
