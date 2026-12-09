// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace Pokekeep.Mobile.Ui.Cajas;

/// <summary>
/// Con qué ajustes escribe la app un Pokémon en una casilla; es la misma política que <c>AutoLegalidad.Ui.SlotWrites.SinImportar</c> del escritorio (este proyecto no depende de aquel; una prueba comprueba que
/// coinciden). Desde PKHeX 26.12.02 <c>EntityImportSettings.None</c> es <see cref="EntityImportSettings.Verbatim"/> (sin suma de control ni reglas de la casilla). Al escribir un Pokémon se pide lo que hacía
/// <c>None</c> antes: sin adaptarlo a la partida, sin Pokédex y sin récords, pero con suma de control y con las reglas de la casilla. Restaurar en «Deshacer» y vaciar usan <see cref="EntityImportSettings.Verbatim"/>.
/// </summary>
public static class EscrituraCasillas
{
    public static EntityImportSettings SinImportar { get; } = EntityImportSettings.FromFlags(EntityImportFlags.Condition | EntityImportFlags.Checksum);
}
