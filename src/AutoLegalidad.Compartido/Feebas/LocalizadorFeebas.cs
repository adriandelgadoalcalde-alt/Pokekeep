// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using static System.Buffers.Binary.BinaryPrimitives;
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Dónde vive Feebas en cada juego: la Ruta 119 de Hoenn o el sótano 1 del Monte Corona de Sinnoh.</summary>
public enum ZonaFeebas { Ruta119, MonteCoronaB1F }

/// <summary>
/// Una casilla de pesca. <see cref="Numero"/> es el del juego (Hoenn: 1 a 447; Sinnoh: 0 a 527); <see cref="X"/> e <see cref="Y"/> son la columna y la fila del mapa; <see cref="Tramo"/> es la franja del mapa en la
/// que cae (Hoenn: 0 norte, 1 centro, 2 sur, los tres tramos en que el propio juego cuenta las casillas; Sinnoh: el grupo 0 a 3, de norte a sur).
/// </summary>
public sealed record CasillaPesca(int Numero, int X, int Y, int Tramo);

/// <summary>Las casillas de Feebas de una semilla: sin repetir y en orden, y cuántas veces salió cada una (en Hoenn una casilla puede salir dos veces).</summary>
public sealed record ResultadoFeebas(ZonaFeebas Zona, uint Semilla, IReadOnlyList<CasillaPesca> Casillas, IReadOnlyList<CasillaPesca> Todas);

/// <summary>
/// I-21 (auditoría de diciembre): las casillas de la Ruta 119 (Rubí, Zafiro y Esmeralda) o del Monte Corona B1F (Diamante, Perla y Platino) en las que se pesca Feebas, a partir de la semilla que guarda la partida.
/// Algoritmos de los proyectos de descompilación de pret (Hoenn: <c>CheckFeebas</c> de <c>wild_encounter.c</c>; Sinnoh: <c>PlayerAvatar_IsFacingFeebasTile</c> de <c>feebas_fishing.c</c>); detalle y fuentes en
/// <c>docs/feebas.md</c>. Solo lee la partida. En la casilla buena, Feebas sale la mitad de las veces que se pesca.
/// </summary>
public static class LocalizadorFeebas
{
    public const int CasillasRuta119 = 447;
    public const int CasillasCorona = 528;
    public const int PorGrupoCorona = CasillasCorona / 4;
    public const int FeebasRuta119 = 6;

    /// <summary>
    /// Casillas de la Ruta 119 que la comunidad da por imposibles de pescar sin atravesar paredes (bajo la cascada del puente largo y otras): pueden ser de Feebas pero no sirven. Sin comprobar en el juego
    /// (dato de BlackShark en Project Pokémon y de su complemento para PKHeX); la interfaz lo dice como posibilidad, no como hecho.
    /// </summary>
    public static readonly IReadOnlySet<int> DudosasRuta119 = new HashSet<int> { 105, 119, 132, 144, 296, 297, 298 };

    /// <summary>Desplazamiento de la semilla (<c>dewfordTrends[0].rand</c>, la tendencia de Azuliza que va primera) dentro de <see cref="SAV3.Large"/>.</summary>
    private const int SemillaRS = 0x2DD6, SemillaE = 0x2E6A;

    public static bool Aplica(SaveFile? s) => s is SAV3RS or SAV3E or SAV4DP or SAV4Pt;

    public static ZonaFeebas Zona(SaveFile s) => s is SAV3 ? ZonaFeebas.Ruta119 : ZonaFeebas.MonteCoronaB1F;

    /// <summary>La semilla guardada: en Hoenn, 16 bits de la tendencia de Azuliza; en Sinnoh, la del grupo activo (<see cref="SAV4.GroupActive"/>).</summary>
    public static uint Semilla(SaveFile s) => s switch
    {
        SAV3RS rs => ReadUInt16LittleEndian(rs.Large[SemillaRS..]),
        SAV3E e => ReadUInt16LittleEndian(e.Large[SemillaE..]),
        SAV4DP or SAV4Pt => ((SAV4)s).GroupActive.Seed,
        _ => throw new ArgumentException("Feebas solo se busca en Rubí, Zafiro, Esmeralda, Diamante, Perla y Platino.", nameof(s)),
    };

    /// <summary>
    /// Hoenn: seis números de casilla (1 a 447, pueden repetirse). Generador lineal de pret (<c>rng = 0x41C64E6D · rng + 0x3039</c>) desde la semilla; cada valor es <c>(rng &gt;&gt; 16) % 447</c>, el 0 pasa a 447 y las
    /// casillas 1 a 3, inaccesibles en lo alto del mapa, se descartan.
    /// </summary>
    public static IReadOnlyList<int> NumerosRuta119(ushort semilla)
    {
        var r = new List<int>(FeebasRuta119);
        var rng = (uint)semilla;
        while (r.Count < FeebasRuta119)
        {
            rng = unchecked(0x41C64E6D * rng + 0x3039);
            var v = (int)((rng >> 16) % CasillasRuta119);
            if (v == 0) v = CasillasRuta119;
            if (v >= 4) r.Add(v);
        }
        return r;
    }

    /// <summary>Sinnoh: una casilla por grupo de 132, con los cuatro bytes de la semilla del más alto al más bajo: <c>132 · i + byte_i % 132</c>.</summary>
    public static IReadOnlyList<int> NumerosCorona(uint semilla)
    {
        var r = new int[4];
        for (var i = 0; i < 4; i++)
        {
            var b = (int)((semilla >> (24 - 8 * i)) & 0xFF);
            r[i] = PorGrupoCorona * i + b % PorGrupoCorona;
        }
        return r;
    }

    /// <summary>Sinnoh: la semilla del día siguiente. Cada día que pasa en el reloj del juego avanza un paso (<c>rand · 1812433253 + 1</c>).</summary>
    public static uint DiaSiguiente(uint semilla) => unchecked(semilla * 1812433253u + 1);

    public static CasillaPesca CasillaRuta119(int numero)
    {
        if (numero is < 1 or > CasillasRuta119) throw new ArgumentOutOfRangeException(nameof(numero));
        var i = (numero - 1) * 2;
        var tramo = numero <= 131 ? 0 : numero <= 298 ? 1 : 2;   // los tres tramos de filas en que el propio juego cuenta las casillas (131, 167 y 149)
        return new CasillaPesca(numero, DatosFeebas.Ruta119[i], DatosFeebas.Ruta119[i + 1], tramo);
    }

    public static CasillaPesca CasillaCorona(int numero)
    {
        if (numero is < 0 or >= CasillasCorona) throw new ArgumentOutOfRangeException(nameof(numero));
        var i = numero * 2;
        return new CasillaPesca(numero, DatosFeebas.CoronaB1F[i], DatosFeebas.CoronaB1F[i + 1], numero / PorGrupoCorona);
    }

    public static IReadOnlyList<CasillaPesca> TodasRuta119 { get; } = [.. Enumerable.Range(1, CasillasRuta119).Select(CasillaRuta119)];
    public static IReadOnlyList<CasillaPesca> TodasCorona { get; } = [.. Enumerable.Range(0, CasillasCorona).Select(CasillaCorona)];

    /// <summary>Las casillas de Feebas de una semilla (Sinnoh: <paramref name="dias"/> días después de la guardada).</summary>
    public static ResultadoFeebas Calcular(ZonaFeebas zona, uint semilla, int dias = 0)
    {
        if (zona == ZonaFeebas.Ruta119)
        {
            var numeros = NumerosRuta119((ushort)semilla);
            return new ResultadoFeebas(zona, semilla, [.. numeros.Distinct().Order().Select(CasillaRuta119)], TodasRuta119);
        }
        for (var d = 0; d < dias; d++) semilla = DiaSiguiente(semilla);
        return new ResultadoFeebas(zona, semilla, [.. NumerosCorona(semilla).Select(CasillaCorona)], TodasCorona);
    }

    public static ResultadoFeebas Calcular(SaveFile s, int dias = 0) => Calcular(Zona(s), Semilla(s), dias);
}
