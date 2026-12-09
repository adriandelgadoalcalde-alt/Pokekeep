// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.RegularExpressions;

namespace AutoLegalidad.Compartido;

/// <summary>Qué es un archivo que PKHeX no reconoce como partida (I-18).</summary>
public enum TipoHallazgoArchivo
{
    /// <summary>Una ROM o una imagen de disco de cualquier consola.</summary>
    Rom,
    /// <summary>Un estado guardado de un emulador (no la partida de dentro del juego).</summary>
    EstadoGuardado,
    /// <summary>Un archivo comprimido (.zip) cuyo contenido no se reconoce.</summary>
    Zip,
    /// <summary>Un archivo algo más grande que un tamaño de partida de portátil: suele llevar un pie que añade el emulador.</summary>
    CasiSobra,
    /// <summary>Un archivo algo más pequeño que un tamaño de partida de portátil: suele estar recortado.</summary>
    CasiFalta,
}

/// <summary>El hallazgo con sus datos; cada lado (Android, escritorio) lo convierte en una frase en su idioma.</summary>
/// <param name="Tipo">Qué es.</param>
/// <param name="Nombre">Nombre del archivo tal como se mostró.</param>
/// <param name="Longitud">Bytes del archivo (solo en <see cref="TipoHallazgoArchivo.CasiSobra"/> y <see cref="TipoHallazgoArchivo.CasiFalta"/>).</param>
/// <param name="Diferencia">Bytes de más (positivo) o de menos (negativo) respecto del tamaño de partida cercano.</param>
/// <param name="TamanoKb">Ese tamaño cercano, en KiB.</param>
public readonly record struct HallazgoArchivo(TipoHallazgoArchivo Tipo, string Nombre, int Longitud = 0, int Diferencia = 0, int TamanoKb = 0);

/// <summary>
/// Por qué «este archivo no abre» (auditoría I-18, dic-2026): el primer tropiezo de quien empieza con un emulador es abrir la ROM o un estado guardado en vez de la partida, o un
/// archivo con un pie que el emulador añade. PKHeX solo dice «formato no soportado»; esto averigua qué es el archivo, sin textos. Solo se usa cuando PKHeX no lo reconoce (o por tamaño ni se lee):
/// nunca cambia lo que se abre. Las frases son de cada lado (<c>DiagnosticoArchivo</c> en Android, <c>DiagnosticoArchivoTextos</c> en el escritorio).
/// </summary>
public static class AnalisisArchivo
{
    private static readonly string[] ExtensionesRom = [".gb", ".gbc", ".gba", ".agb", ".nds", ".dsi", ".srl", ".3ds", ".cci", ".cia", ".cxi", ".3dsx", ".nsp", ".nsz", ".xci", ".xcz", ".iso", ".gcm", ".rvz", ".wbfs", ".ciso", ".gcz", ".wia"];

    // RetroArch (.state, .state1…, .state.auto), mGBA y Snes9x (.ss0-.ss9), Mesen y otros (.st0-.st9), VBA-M (.sgm), melonDS (.ml1-.ml8), DeSmuME (.ds0-.ds9, .dst),
    // Citra y Azahar (.cst), Dolphin (.s01-.s99) y nombres genéricos.
    private static readonly Regex ExtensionEstado = new(@"^\.(state\d*|state\.auto|savestate|ss\d|st\d|sgm|ml\d|ds\d|dst|cst|s\d\d)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly byte[] LogoGba = [0x24, 0xFF, 0xAE, 0x51, 0x69, 0x9A, 0xA2, 0x21];   // logo de Nintendo: en la GBA en 0x04 y en la DS en 0xC0
    private static readonly byte[] LogoGb = [0xCE, 0xED, 0x66, 0x66, 0xCC, 0x0D, 0x00, 0x0B];    // logo de Nintendo de Game Boy, en 0x104

    /// <summary>Tamaños de partida de las consolas portátiles (GB, GBA, DS): un archivo que se queda cerca de uno de ellos suele llevar un pie o estar recortado.</summary>
    private static readonly int[] TamanosPartida = [0x8000, 0x10000, 0x20000, 0x40000, 0x80000, 0x100000];
    private const int MargenCasi = 0x400;

    /// <summary>Solo por el nombre, antes de leer (un archivo de más de 32 MB no se lee: una ROM de DS o de 3DS suele pasar de eso).</summary>
    public static HallazgoArchivo? PorNombre(string nombre)
    {
        var ext = Extension(nombre);
        if (ExtensionesRom.Contains(ext, StringComparer.OrdinalIgnoreCase)) return new(TipoHallazgoArchivo.Rom, nombre);
        if (ExtensionEstado.IsMatch(ext)) return new(TipoHallazgoArchivo.EstadoGuardado, nombre);
        return null;
    }

    /// <summary>Con el contenido de un archivo que PKHeX no reconoce: qué es, o null si no hay nada concreto que decir.</summary>
    public static HallazgoArchivo? Analizar(ReadOnlySpan<byte> datos, string nombre)
    {
        if (PorNombre(nombre) is { } porNombre) return porNombre;
        if (EsRomPorContenido(datos)) return new(TipoHallazgoArchivo.Rom, nombre);
        if (datos is [0x50, 0x4B, 0x03, 0x04, ..]) return new(TipoHallazgoArchivo.Zip, nombre);
        foreach (var t in TamanosPartida)
        {
            var dif = datos.Length - t;
            if (dif == 0 || Math.Abs(dif) > MargenCasi) continue;
            return new(dif > 0 ? TipoHallazgoArchivo.CasiSobra : TipoHallazgoArchivo.CasiFalta, nombre, datos.Length, dif, t / 1024);
        }
        return null;
    }

    private static bool EsRomPorContenido(ReadOnlySpan<byte> d)
    {
        if (d.Length >= 0xC0 && d.Slice(0x04, LogoGba.Length).SequenceEqual(LogoGba) && d[0xB2] == 0x96) return true;   // cabecera de GBA (valor fijo 0x96 en 0xB2)
        if (d.Length >= 0x200 && d.Slice(0xC0, LogoGba.Length).SequenceEqual(LogoGba)) return true;                     // cabecera de DS
        if (d.Length >= 0x150 && d.Slice(0x104, LogoGb.Length).SequenceEqual(LogoGb)) return true;                      // cabecera de Game Boy
        if (d.Length >= 0x104 && d.Slice(0x100, 4).SequenceEqual("NCSD"u8)) return true;                                // tarjeta de 3DS (.3ds/.cci)
        if (d.Length >= 4 && d[..4].SequenceEqual("PFS0"u8)) return true;                                               // paquete de Switch (.nsp)
        if (d.Length >= 0x104 && d.Slice(0x100, 4).SequenceEqual("HEAD"u8)) return true;                                // tarjeta de Switch (.xci)
        if (d.Length >= 0x20 && d[0x1C] == 0xC2 && d[0x1D] == 0x33 && d[0x1E] == 0x9F && d[0x1F] == 0x3D) return true;   // disco de GameCube
        return false;
    }

    private static string Extension(string nombre)
    {
        var n = nombre.Trim();
        if (n.EndsWith(".state.auto", StringComparison.OrdinalIgnoreCase)) return ".state.auto";
        return Path.GetExtension(n);
    }
}
