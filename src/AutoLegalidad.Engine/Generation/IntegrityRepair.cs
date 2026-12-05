// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using PKHeX.Core.Bulk;

// Como OtherCartridge.Correction.cs: solo depende de PKHeX.Core y se compila también dentro de Pokekeep.Mobile.Ui (enlazado, POKEKEEP_UI). Android (Partida › Integridad) y el escritorio
// (Herramientas) deciden con la MISMA regla qué se corrige y cómo.
#if POKEKEEP_UI
namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;
#else
namespace AutoLegalidad.Engine.Generation;
#endif

/// <summary>Por qué se corrige un Pokémon.</summary>
#if POKEKEEP_UI
internal
#else
public
#endif
enum RepairKind
{
    /// <summary>Nació en otra edición y lleva el ID de la partida (<c>BulkSharingTrainerVersion</c>): pasa al ID de «tu otro cartucho».</summary>
    OtherEditionId,
    /// <summary>El análisis oficial lo da por ilegal: el motor de Pokekeep lo legaliza.</summary>
    Invalid,
}

/// <summary>Un Pokémon que «Corregir todo» va a tocar.</summary>
/// <param name="Direct">El arreglo sin motor (solo el ID) si deja el Pokémon legal y con el mismo variocolor; null si hace falta el motor.</param>
/// <param name="Draft">Lo que se manda al motor: con el ID de su cartucho si es <see cref="RepairKind.OtherEditionId"/> y, si era variocolor, con un PID variocolor para ese ID
/// (el motor busca el variocolor legal a partir de lo que recibe).</param>
#if POKEKEEP_UI
internal
#else
public
#endif
sealed record RepairCase(SlotCache Slot, RepairKind Kind, PKM Original, PKM? Direct, PKM Draft);

/// <summary>
/// «Corregir todo» (1.3.2). Adrian (5-dic-2026): «si algo está mal que no sea un clon simplemente lo corrija absolutamente todo de forma automática para todas las generaciones ya sean variocolor o no;
/// al final tratamos de acercarnos lo máximo posible a la legalidad». Sustituye la regla de la 1.3.1 de dejar los variocolor sin tocar.
/// <para>
/// Un solo análisis conjunto del Core (<see cref="BulkAnalysis"/>) da los Pokémon, su análisis y los clones. Se corrigen los de cajas y equipo que se pueden escribir y no son clones (ninguno de
/// los dos de cada pareja <c>BulkCloneDetected*</c>): los que llevan el ID de la partida habiendo nacido en otra edición y los que el análisis da por ilegales. Quien llama aplica
/// <see cref="RepairCase.Direct"/> cuando lo hay y manda <see cref="RepairCase.Draft"/> al motor en el resto, y acepta del motor solo lo que <see cref="Finalize"/> admite.
/// </para>
/// </summary>
#if POKEKEEP_UI
internal
#else
public
#endif
static class IntegrityRepair
{
    private static readonly object SinCerrojo = new();

    /// <summary>Los Pokémon que hay que corregir. <paramref name="cerrojo"/>: el del análisis de legalidad de quien llama (en Android, el de los sprites).</summary>
    public static List<RepairCase> Find(SaveFile sav, object? cerrojo = null, CancellationToken cancel = default)
    {
        BulkAnalysis bulk;
        lock (cerrojo ?? SinCerrojo) bulk = new BulkAnalysis(sav, new BulkAnalysisSettings());
        var clones = new HashSet<int>();
        foreach (var r in bulk.Parse)
            if (r.Result.Result is LegalityCheckResultCode.BulkCloneDetectedDetails or LegalityCheckResultCode.BulkCloneDetectedTracker)
            {
                if (r.Index1 >= 0) clones.Add(r.Index1);
                if (r.Index2 >= 0) clones.Add(r.Index2);
            }
        for (var i = 0; i < bulk.AllData.Count; i++) if (bulk.GetIsClone(i)) clones.Add(i);

        var lista = new List<RepairCase>();
        for (var i = 0; i < bulk.AllData.Count; i++)
        {
            cancel.ThrowIfCancellationRequested();
            var slot = bulk.AllData[i];
            var pk = slot.Entity;
            if (clones.Contains(i) || pk.Species == 0 || pk.Species > pk.MaxSpeciesID || !pk.ChecksumValid || slot.Source is not (SlotInfoBox or SlotInfoParty) || !slot.Source.CanWriteTo(sav)) continue;
            if (OtherCartridge.HasPlayersIdFromOtherEdition(sav, pk))
            {
                var nuevo = OtherCartridge.WithOwnCartridgeId(sav, pk);
                var borrador = ShinyDraft(nuevo, pk.IsShiny);
                PKM? directo = null;
                // Primero solo el ID; si cambia el variocolor, el borrador con el PID variocolor para el ID nuevo: desde la Gen 6 el PID no depende del encuentro y suele quedar legal tal
                // cual (el motor contestaría «ya es legal» y no cambiaría nada).
                foreach (var candidato in nuevo.IsShiny == pk.IsShiny ? new[] { nuevo, borrador } : [borrador])
                {
                    if (candidato.IsShiny != pk.IsShiny) continue;
                    lock (cerrojo ?? SinCerrojo) if (new LegalityAnalysis(candidato, sav.Personal, slot.Source.Type).Valid) { directo = candidato; break; }
                }
                lista.Add(new RepairCase(slot, RepairKind.OtherEditionId, pk.Clone(), directo, borrador));
            }
            else if (!bulk.AllAnalysis[i].Valid)
                lista.Add(new RepairCase(slot, RepairKind.Invalid, pk.Clone(), null, pk.Clone()));
        }
        return lista;
    }

    /// <summary>
    /// Lo que se acepta del motor, o null: de la misma especie, legal y sin volver a provocar el aviso de PKHeX de ID compartido entre versiones (con el nombre del jugador, una edición
    /// que no es la de la partida solo puede llevar el ID fijo de su propio cartucho). Si el motor cambió de edición y dejó el ID de otra, se le pone el de la suya y se acepta si así es legal.
    /// El variocolor se conserva siempre que el motor encuentre un origen legal que lo permita; si no lo hay, gana la legalidad (lo pidió Adrian) y quien llama lo dice con <see cref="LostShiny"/>.
    /// </summary>
    public static PKM? Finalize(SaveFile sav, PKM original, PKM resultado, StorageSlotType tipo, object? cerrojo = null)
    {
        if (resultado.Species != original.Species) return null;
        var candidato = resultado;
        if (CrossVersionClash(sav, candidato))
        {
            candidato = OtherCartridge.WithOwnCartridgeId(sav, resultado);
            if (CrossVersionClash(sav, candidato)) return null;
        }
        lock (cerrojo ?? SinCerrojo) return new LegalityAnalysis(candidato, sav.Personal, tipo).Valid ? candidato : null;
    }

    /// <summary>¿Lleva el nombre del jugador en una edición distinta de la partida sin el ID fijo de esa edición (el aviso de PKHeX de ID compartido entre versiones)?</summary>
    public static bool CrossVersionClash(SaveFile sav, PKM pk)
        => pk.Format > 2 && !pk.VC && string.Equals(pk.OriginalTrainerName, sav.OT, StringComparison.Ordinal)
           && OtherCartridge.Applies(pk.Version, pk.Version.Generation, sav.Version, sav.Generation) && !OtherCartridge.IsPlayersOtherCartridge(sav, pk);

    /// <summary>¿Era variocolor y ya no lo es?</summary>
    public static bool LostShiny(PKM original, PKM resultado) => original.IsShiny && !resultado.IsShiny;

    private static PKM ShinyDraft(PKM conIdNuevo, bool variocolor)
    {
        var borrador = conIdNuevo.Clone();
        if (variocolor && !borrador.IsShiny)
        {
            borrador.SetShiny();
            borrador.RefreshChecksum();
        }
        return borrador;
    }
}
