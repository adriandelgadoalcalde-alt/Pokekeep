// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Reglas;
using PKHeX.Core;

namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;

/// <summary>Un Pokémon que «Corregir todo» va a tocar: su casilla, cómo está, si basta con cambiar el ID (null: hace falta el motor) y lo que se manda al motor.</summary>
public sealed record CasoCorreccion(ISlotInfo Casilla, PKM Original, PKM? Directo, PKM Borrador, bool PorId)
{
    public string Nombre => SpeciesName.GetSpeciesNameGeneration(Original.Species, (int)LanguageID.Spanish, Original.Format);
}

/// <summary>
/// «Corregir todo» de Partida › Integridad (1.3.2; en la 1.3.1 era «Corregir el ID de otra edición» y dejaba los variocolor). Adrian (5-dic-2026): «si algo está mal que no sea un clon simplemente lo
/// corrija absolutamente todo de forma automática para todas las generaciones ya sean variocolor o no». La regla vive en <c>IntegrityRepair</c> y <c>OtherCartridge</c> de AutoLegalidad.Reglas
/// (Q-02), que comparte con el escritorio; esta clase solo la adapta a la pantalla.
/// </summary>
public static class CorreccionOtroCartucho
{
    private static object Cerrojo => Pokekeep.Sprites.LegalityGate.Cerrojo;

    /// <summary>Los Pokémon que hay que corregir (todo lo marcado salvo los clones). Caro (un análisis conjunto): en un hilo aparte.</summary>
    public static IReadOnlyList<CasoCorreccion> Buscar(SaveFile sav, CancellationToken cancelar = default) =>
        [.. IntegrityRepair.Find(sav, Cerrojo, cancelar).Select(c => new CasoCorreccion(c.Slot.Source, c.Original, c.Direct, c.Draft, c.Kind == RepairKind.OtherEditionId))];

    /// <summary>Cuántos hay que corregir (el mismo análisis que <see cref="Buscar"/>).</summary>
    public static int Contar(SaveFile sav, CancellationToken cancelar = default) => IntegrityRepair.Find(sav, Cerrojo, cancelar).Count;

    /// <summary>Lo que se escribe de lo que devolvió el motor, o null (<see cref="IntegrityRepair.Finalize"/>: legal y sin volver a provocar el aviso de ID compartido entre versiones).</summary>
    public static PKM? Aceptar(SaveFile sav, CasoCorreccion caso, PKM resultado) =>
        IntegrityRepair.Finalize(sav, caso.Original, resultado, caso.Casilla.Type, Cerrojo);

    /// <summary>Copia de <paramref name="pk"/> con el ID fijo de la edición en la que nació (sin validar).</summary>
    public static PKM ConIdDeSuCartucho(SaveFile sav, PKM pk) => OtherCartridge.WithOwnCartridgeId(sav, pk);
}
