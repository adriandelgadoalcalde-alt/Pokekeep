// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

// Este archivo se compila también dentro de Pokekeep.Mobile.Ui (enlazado, POKEKEEP_UI) para «Corregir el ID de otra edición» de la herramienta de integridad: solo depende de PKHeX.Core.
// Lo que usa el destino del motor está en OtherCartridge.Destination.cs.
#if POKEKEEP_UI
namespace Pokekeep.Mobile.Ui.Herramientas.Integridad;
#else
namespace AutoLegalidad.Engine.Generation;
#endif

/// <summary>
/// 1.3.1 (ADR 0052, adenda «el otro cartucho»): entrenador con el que se crea un Pokémon que nace en OTRA edición distinta de la de la partida.
/// <para>
/// Lo vio Adrian en su S24 (4-dic-2026): al verificar su SoulSilver, todo lo generado que venía de HeartGold salía con «Se detectó el uso compartido del ID de Entrenador en varias versiones».
/// El análisis conjunto del Core (<c>DuplicateTrainerChecker.IsSharedVersion</c> → <c>BulkSharingTrainerVersion</c>, Invalid) compara los Pokémon por parejas: el mismo ID32 (TID y SID) con
/// distinta versión de origen dentro de la misma generación es imposible, porque cada cartucho tiene su propio ID. El motor ponía el ID de la partida a todo lo que no fija otro entrenador,
/// también a lo que solo puede venir de la otra edición (Growlithe de HeartGold, Platino en un Diamante, Escudo en una Espada, GO en cualquier juego de la era HOME…).
/// </para>
/// <para>
/// Ahora lo que nace en otra edición lleva el entrenador de «tu otro cartucho»: el mismo nombre, sexo e idioma que la partida y un ID fijo y distinto para cada edición (derivado del ID de la
/// partida y de la edición: todo lo de HeartGold comparte el mismo ID entre sí, como en dos cartuchos reales del mismo jugador). Lo que nace en la propia edición sigue con el ID de la partida.
/// No se aplica en Gen 1-2 (el Core no compara versiones allí, y la Consola Virtual solo guarda el TID).
/// </para>
/// </summary>
#if POKEKEEP_UI
internal static partial class OtherCartridge
#else
public static partial class OtherCartridge
#endif
{
    public static bool Applies(GameVersion version, byte generation, GameVersion destVersion, byte destGeneration)
    {
        if (destGeneration <= 2 || generation is > 0 and <= 2) return false;
        if (version == destVersion || version == 0 || version == GameVersion.Any) return false;
        if (!version.IsValidSavedVersion()) return false;
        if (version == GameVersion.CXD && destVersion is GameVersion.COLO or GameVersion.XD) return false;  // la partida de Colosseum o XD guarda CXD en sus propios Pokémon
        return version.Generation is 0 or > 2;
    }

    /// <summary>ID32 fijo del cartucho <paramref name="version"/> del jugador de ID <paramref name="playerId32"/>: distinto del suyo y estable entre ejecuciones y versiones de Pokekeep.</summary>
    public static uint Id32(uint playerId32, GameVersion version)
    {
        // SplitMix64 sobre (ID de la partida, edición): reparto uniforme y determinista; nunca devuelve el ID de la partida.
        var z = ((ulong)playerId32 << 16) ^ (ulong)(ushort)version ^ 0x4B45_4550_0000_0000UL; // «KEEP»
        z += 0x9E37_79B9_7F4A_7C15UL;
        z = (z ^ (z >> 30)) * 0xBF58_476D_1CE4_E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D0_49BB_1331_11EBUL;
        z ^= z >> 31;
        var id = (uint)z;
        return id == playerId32 ? id ^ 0x0001_0001u : id;
    }

    /// <summary>El entrenador del otro cartucho: el de la partida con la edición <paramref name="version"/> y su ID fijo (misma generación y contexto de destino, mismo nombre, sexo, idioma y región).</summary>
    public static ITrainerInfo Trainer(ITrainerInfo player, GameVersion version)
        => new SimpleTrainerInfo(player, version) { ID32 = Id32(player.ID32, version) };

    /// <summary>
    /// Entrenador con el que convertir <paramref name="template"/> para <paramref name="dest"/>: el de la partida si el encuentro puede nacer en su edición; si no, el del otro cartucho con una
    /// edición CONCRETA del encuentro (la primera guardable por número, nunca al azar: el Core elige al azar dentro de un grupo como «DP» y dos Pokémon del mismo cartucho tendrían IDs distintos).
    /// </summary>
    public static ITrainerInfo For(IVersion template, ITrainerInfo player, GameVersion destVersion, byte destGeneration, byte generation)
    {
        var lump = template.Version;
        if (lump == 0 || lump == GameVersion.Any || lump == destVersion || lump.Contains(destVersion)) return player;
        var concrete = Concrete(lump);
        return concrete != 0 && Applies(concrete, generation, destVersion, destGeneration) ? Trainer(player, concrete) : player;
    }

    /// <summary>Primera edición guardable que contiene el grupo (sin Azul japonés, que solo admite japonés): la misma que elegiría el Core, pero sin azar.</summary>
    public static GameVersion Concrete(GameVersion lump)
    {
        if (lump.IsValidSavedVersion()) return lump;
        foreach (var v in GameUtil.GameVersions.Where(static v => v.IsValidSavedVersion()).OrderBy(static v => (int)v))
            if (v != GameVersion.BU && lump.Contains(v)) return v;
        return 0;
    }

    /// <summary>¿Lleva <paramref name="pk"/> el entrenador del otro cartucho del jugador (mismo nombre y el ID fijo de su edición de origen)?</summary>
    public static bool IsPlayersOtherCartridge(ITrainerInfo player, PKM pk)
    {
        if (pk.Format <= 2 || pk.VC || !Applies(pk.Version, pk.Version.Generation, player.Version, player.Generation)) return false;
        if (pk.ID32 != Id32(player.ID32, pk.Version)) return false;
        if (!string.Equals(pk.OriginalTrainerName, player.OT, StringComparison.Ordinal)) return false;
        return pk.Format == 3 || pk.OriginalTrainerGender == player.Gender;
    }

    /// <summary>
    /// ¿Lleva <paramref name="pk"/> el ID de la partida aunque nació en otra edición (lo que el análisis conjunto marca)? Es lo que corrige la acción «Corregir el ID de otra edición» con los
    /// Pokémon ya generados antes de la 1.3.1.
    /// </summary>
    public static bool HasPlayersIdFromOtherEdition(ITrainerInfo player, PKM pk)
        => pk.Format > 2 && !pk.VC && pk.ID32 == player.ID32 && Applies(pk.Version, pk.Version.Generation, player.Version, player.Generation)
           && string.Equals(pk.OriginalTrainerName, player.OT, StringComparison.Ordinal);
}
