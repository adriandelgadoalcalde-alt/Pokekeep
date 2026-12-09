// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Compartido;

/// <summary>
/// Los colores de los 18 tipos de las etiquetas de tipo (el de la tarjeta del equipo y el de la cobertura), los mismos de Android (<c>PaletaTipos</c>): medidos en capturas reales de Pokémon Escarlata en el emulador Eden
/// (21-oct-2026, <c>docs/android/tipos-colores-escarlata.json</c>). El índice es el de la lista de tipos del Core (<c>GameStrings.Types</c>): 0 Normal, 1 Lucha, 2 Volador, 3 Veneno, 4 Tierra, 5 Roca, 6 Bicho, 7 Fantasma,
/// 8 Acero, 9 Fuego, 10 Agua, 11 Planta, 12 Eléctrico, 13 Psíquico, 14 Hielo, 15 Dragón, 16 Siniestro, 17 Hada. Estilo: fondo oscuro mezclado con el 28 % del color del tipo y borde del color puro.
/// </summary>
public static class ColoresTipos
{
    public const int Cantidad = 18;

    /// <summary>Color puro de cada tipo (0xRRGGBB), por índice del Core.</summary>
    private static readonly int[] Puros =
    [
        0x9FA09F, 0xFF8000, 0x81B8EF, 0x9141CC, 0x915121, 0xB1A981,
        0x91A018, 0x704170, 0x60A0B8, 0xE72829, 0x2980EF, 0x3FA029,
        0xFBC000, 0xEF4179, 0x3FD8FF, 0x4F61E0, 0x524142, 0xF16DF1,
    ];

    /// <summary>Gris neutro para un tipo desconocido (nunca se inventa el color de uno que no existe).</summary>
    public const int Neutro = 0x6B6F66;

    /// <summary>Fondo común de la etiqueta (el de las tarjetas oscuras de la app).</summary>
    public const int Base = 0x1E201C;

    /// <summary>Peso del color del tipo en el fondo de la etiqueta.</summary>
    public const double PesoColor = 0.28;

    public static bool Conocido(int indice) => indice >= 0 && indice < Puros.Length;

    /// <summary>El color puro del tipo (borde de la etiqueta), como 0xRRGGBB.</summary>
    public static int Borde(int indice) => Conocido(indice) ? Puros[indice] : Neutro;

    /// <summary>El fondo de la etiqueta: la base con el 28 % del color del tipo, como 0xRRGGBB.</summary>
    public static int Fondo(int indice)
    {
        var c = Borde(indice);
        static int M(int b, int t) => (int)Math.Round(b + (t - b) * PesoColor);
        return (M(Base >> 16 & 0xFF, c >> 16 & 0xFF) << 16) | (M(Base >> 8 & 0xFF, c >> 8 & 0xFF) << 8) | M(Base & 0xFF, c & 0xFF);
    }
}
