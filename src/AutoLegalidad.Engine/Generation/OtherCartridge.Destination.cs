// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Engine.Context;
using PKHeX.Core;

namespace AutoLegalidad.Engine.Generation;

/// <summary>Atajos de <see cref="OtherCartridge"/> con el destino del motor (la regla pura, en OtherCartridge.cs, también la usa la app de Android).</summary>
public static partial class OtherCartridge
{
    /// <summary>¿Debe llevar el ID de otro cartucho un Pokémon que nace en <paramref name="version"/> (generación <paramref name="generation"/>) y va a una partida de <paramref name="dest"/>?</summary>
    public static bool Applies(GameVersion version, byte generation, Destination dest) => Applies(version, generation, dest.Version, dest.Generation);

    public static ITrainerInfo For(IEncounterConvertible conv, Destination dest) => conv is IVersion v ? For(v, dest) : dest.Trainer;

    public static ITrainerInfo For(IVersion template, Destination dest) => For(template, dest.Trainer, dest.Version, dest.Generation, (template as IGeneration)?.Generation ?? 0);
}
