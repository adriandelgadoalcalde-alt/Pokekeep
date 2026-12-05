// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

// Como OtherCartridge.cs: solo depende de PKHeX.Core y se compila también dentro de Pokekeep.Mobile.Ui (enlazado, POKEKEEP_UI). Así Android (Integridad) y el escritorio
// (Herramientas > «Corregir el ID de otra edición…», 1.3.2) usan la MISMA regla para decidir qué se corrige y cómo.
#if POKEKEEP_UI
namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;
#else
namespace AutoLegalidad.Engine.Generation;
#endif

/// <summary>
/// «Corregir el ID de otra edición» (1.3.1 en Android, 1.3.2 en el escritorio): lo generado antes de la 1.3.1 que nació en otra edición lleva el ID de la partida y el análisis conjunto del Core
/// lo marca (<c>BulkSharingTrainerVersion</c>). Se le pone el ID fijo de «tu otro cartucho» (<see cref="Id32"/>): mismo nombre, sexo e idioma.
/// <para>
/// Cambiar el ID cambia la cuenta del variocolor y, en algunos orígenes, la relación entre el PID y el ID (Gen 5, semillas de Espada y Escudo): por eso cada cambio se valida con el análisis
/// oficial y solo se acepta si el Pokémon no queda peor que estaba y conserva su variocolor. Si no, <see cref="Reassign"/> devuelve null y quien llama decide (motor de Pokekeep o dejarlo).
/// Solo cajas y equipo; los clones (casillas que no se pueden escribir) no se tocan.
/// </para>
/// </summary>
#if POKEKEEP_UI
internal static partial class OtherCartridge
#else
public static partial class OtherCartridge
#endif
{
    private static readonly object SinCerrojo = new();

    /// <summary>Las casillas de cajas y equipo que llevan el ID de la partida aunque el Pokémon nació en otra edición y se pueden escribir (rápido: sin análisis de legalidad).</summary>
    public static List<SlotCache> WithPlayersIdFromOtherEdition(SaveFile sav)
    {
        var lista = new List<SlotCache>();
        SlotInfoLoader.AddFromSaveFile(sav, lista);
        lista.RemoveAll(c => c.Entity.Species == 0 || c.Entity.Species > c.Entity.MaxSpeciesID || !c.Entity.ChecksumValid || c.Source is not (SlotInfoBox or SlotInfoParty)
            || !HasPlayersIdFromOtherEdition(sav, c.Entity) || !c.Source.CanWriteTo(sav));
        return lista;
    }

    /// <summary>Copia de <paramref name="pk"/> con el ID fijo de la edición en la que nació (sin validar).</summary>
    public static PKM WithOwnCartridgeId(SaveFile sav, PKM pk)
    {
        var nuevo = pk.Clone();
        nuevo.ID32 = Id32(sav.ID32, pk.Version);
        nuevo.RefreshChecksum();
        return nuevo;
    }

    /// <summary>¿Dejaría de ser (o pasaría a ser) variocolor con el ID de su cartucho? Desde la 1.3.2 esos van al motor como variocolor (<see cref="IntegrityRepair"/>).</summary>
    public static bool ShinyWouldChange(SaveFile sav, PKM pk) => WithOwnCartridgeId(sav, pk).IsShiny != pk.IsShiny;

    /// <summary>
    /// El Pokémon con el ID de su otro cartucho si sigue igual de legal y conserva el variocolor; null si no. <paramref name="cerrojo"/>: el cerrojo del análisis de legalidad de quien llama
    /// (en Android, el de los sprites; el escritorio no comparte el análisis con otro hilo).
    /// </summary>
    public static PKM? Reassign(SaveFile sav, PKM pk, StorageSlotType tipo, object? cerrojo = null)
    {
        var nuevo = WithOwnCartridgeId(sav, pk);
        if (nuevo.IsShiny != pk.IsShiny) return null;
        int antes, despues;
        lock (cerrojo ?? SinCerrojo)
        {
            antes = Invalidos(new LegalityAnalysis(pk, sav.Personal, tipo));
            despues = Invalidos(new LegalityAnalysis(nuevo, sav.Personal, tipo));
        }
        return despues <= antes ? nuevo : null;
    }

    private static int Invalidos(LegalityAnalysis la) => la.Results.Count(r => r.Judgement == Severity.Invalid);
}
