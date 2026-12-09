// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>En qué forma sale la partida al exportarla (I-19, auditoría de dic-2026).</summary>
public enum FormatoExportacion
{
    /// <summary>Como «Exportar copia»: el contenedor del archivo abierto, con las banderas de <c>GetSuggestedFlags</c> según la extensión que elija el usuario.</summary>
    Original,
    /// <summary>Los datos del juego tal cual, sin la cabecera ni el pie de ningún emulador, con extensión <c>.sav</c>.</summary>
    SavLimpio,
    /// <summary>Lo mismo que <see cref="SavLimpio"/> con la extensión <c>.srm</c> que espera RetroArch.</summary>
    RetroArch,
}

/// <summary>
/// I-19: «Exportar para otro emulador». PKHeX.Core ya separa al abrir lo que cada emulador añade alrededor de los datos del juego (el pie de DeSmuME en
/// <c>.dsv</c>, el pie del reloj que ponen algunos emuladores de Game Boy y GBA, la cabecera <c>.gci</c>); aquí solo se elige quitarlo al exportar
/// (<see cref="BinaryExportSetting.ExcludeFooter"/> y <see cref="BinaryExportSetting.ExcludeHeader"/>) y con qué extensión. Solo para las portátiles de
/// Game Boy a DS (generaciones 1 a 5), donde un <c>.sav</c> sin nada alrededor es lo que leen melonDS, DraStic, NooDS, mGBA, My Boy!, Pizza Boy, Lemuroid,
/// los núcleos de RetroArch y la Consola Virtual de 3DS. Las de GameCube, Wii, 3DS o Switch tienen un único formato de emulador y no lo ofrecen.
/// </summary>
public static class FormatosExportacion
{
    public static bool Aplica(SaveFile sav) => sav is SAV1 or SAV2 or SAV3 or SAV4 or SAV5;

    /// <summary>El nombre que se propone en el selector: el del archivo abierto con la extensión del formato (si venía en un .zip, el de dentro no se conoce y se usa el del .zip).</summary>
    public static string Nombre(string nombreOriginal, FormatoExportacion formato)
    {
        var baseNombre = Path.GetFileNameWithoutExtension(nombreOriginal);
        if (string.IsNullOrEmpty(baseNombre)) baseNombre = nombreOriginal;
        return formato switch
        {
            FormatoExportacion.SavLimpio => baseNombre + ".sav",
            FormatoExportacion.RetroArch => baseNombre + ".srm",
            _ => nombreOriginal,
        };
    }

    /// <summary>Los bytes que se escriben con un formato «limpio»: los datos del juego sin cabecera ni pie (el .zip de origen, si lo había, tampoco se conserva).</summary>
    public static byte[] Limpio(SaveFile sav) => sav.Write(BinaryExportSetting.ExcludeFooter | BinaryExportSetting.ExcludeHeader).ToArray();
}
