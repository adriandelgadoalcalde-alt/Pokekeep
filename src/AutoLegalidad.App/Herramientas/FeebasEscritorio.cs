// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos del «Localizador de Feebas» (I-21) en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class FeebasTextos
{
    public static string Menu => AppIdioma.T("Localizador de Feebas…", "Feebas locator…");
    public static string MenuAyuda => AppIdioma.T("En qué casillas de la Ruta 119 (Rubí, Zafiro, Esmeralda) o del Monte Corona (Diamante, Perla, Platino) se pesca Feebas con tu partida", "Which tiles of Route 119 (Ruby, Sapphire, Emerald) or Mt. Coronet (Diamond, Pearl, Platinum) have Feebas in your save");
    public static string Titulo => AppIdioma.T("Localizador de Feebas", "Feebas locator");
    public static string SoloJuegos => AppIdioma.T("Solo para partidas de Rubí, Zafiro, Esmeralda, Diamante, Perla y Platino", "Only for Ruby, Sapphire, Emerald, Diamond, Pearl and Platinum saves");
    public static string SinPartida => AppIdioma.T("Abre primero una partida.", "Open a save first.");
    public static string Lugar(ZonaFeebas z) => z == ZonaFeebas.MonteCoronaB1F ? AppIdioma.T("Monte Corona, sótano 1", "Mt. Coronet, B1F") : AppIdioma.T("Ruta 119", "Route 119");
    public static string Subtitulo(string lugar, string semilla) => AppIdioma.F("{0} · semilla {1}. Calculado con el mismo generador que usa el juego.", "{0} · seed {1}. Worked out with the same generator the game uses.", lugar, semilla);
    public static string Casillas(int n) => n == 1 ? AppIdioma.F("{0} casilla", "{0} tile", n) : AppIdioma.F("{0} casillas", "{0} tiles", n);
    public static string Resumen(int n) => AppIdioma.F("Feebas aparece en {0}", "Feebas is on {0}", Casillas(n));
    public static string Casilla(int n) => AppIdioma.F("Casilla {0}", "Tile {0}", n);
    public static string Posicion(int x, int y, string tramo) => AppIdioma.F("Columna {0}, fila {1} · {2}", "Column {0}, row {1} · {2}", x, y, tramo);
    public static string Tramo(CasillaPesca c, ZonaFeebas z) => z == ZonaFeebas.Ruta119
        ? c.Tramo switch { 0 => AppIdioma.T("tramo norte", "north stretch"), 1 => AppIdioma.T("tramo central", "middle stretch"), _ => AppIdioma.T("tramo sur", "south stretch") }
        : AppIdioma.F("franja {0} de 4, de norte a sur", "band {0} of 4, north to south", c.Tramo + 1);
    public static string Dudosa => AppIdioma.T("Puede que no se alcance a pescar desde ninguna orilla ni con Surf (está sin comprobar en el juego).", "You may not be able to fish it from any bank or while surfing (not checked in game).");
    public static string Norte => AppIdioma.T("Norte arriba. Las casillas de Feebas son las más grandes y con borde.", "North is up. Feebas tiles are the larger ones with a border.");
    public static string Mitad => AppIdioma.T("En una casilla buena, Feebas sale la mitad de las veces que pescas; cualquier caña vale.", "On a good tile, Feebas bites half the time; any rod works.");
    public static string Validez(ZonaFeebas z) => z == ZonaFeebas.MonteCoronaB1F
        ? AppIdioma.T("La semilla cambia cada día del reloj del juego. Usa los botones para ver los días siguientes.", "The seed changes every in-game day. Use the buttons to see the next days.")
        : AppIdioma.T("La semilla es la de la frase de moda que va primera en Pueblo Azuliza: cambia si entra una frase nueva, al mezclar registros o si al pasar los días otra frase se pone primera.",
            "The seed belongs to the top trendy phrase in Dewford Town: it changes when a new phrase takes over, when you mix records, or when another phrase rises to the top as days pass.");
    public static string DiaGuardado => AppIdioma.T("Hoy (la semilla guardada)", "Today (the saved seed)");
    public static string DiasDespues(int n) => n == 1 ? AppIdioma.F("Dentro de {0} día", "In {0} day", n) : AppIdioma.F("Dentro de {0} días", "In {0} days", n);
    public static string DiaAnterior => AppIdioma.T("Día anterior", "Previous day");
    public static string DiaSiguiente => AppIdioma.T("Día siguiente", "Next day");
    public static string ColumnaCasilla => AppIdioma.T("Casilla", "Tile");
    public static string ColumnaPosicion => AppIdioma.T("Dónde está", "Where it is");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
}

/// <summary>Una casilla de Feebas en la lista: su número, dónde está y si la comunidad la da por imposible de pescar.</summary>
public sealed record FilaFeebas(CasillaPesca Datos, string Titulo, string Detalle, bool Dudosa)
{
    public string Accesible => Dudosa ? $"{Titulo}. {Detalle}. {FeebasTextos.Dudosa}" : $"{Titulo}. {Detalle}.";
}

/// <summary>
/// I-21 en el escritorio (1.4.0): «Localizador de Feebas». Las casillas son las de Android (<see cref="LocalizadorFeebas"/>, compartido) y el mapa colocado, el mismo (<see cref="MapaFeebas"/>): aquí solo
/// se ponen los textos de cada fila y se guarda en qué día del juego se mira. Solo lee la partida.
/// </summary>
public sealed class FeebasEscritorio
{
    private readonly uint _semillaGuardada;

    public FeebasEscritorio(SaveFile sav)
    {
        if (!LocalizadorFeebas.Aplica(sav)) throw new InvalidOperationException(FeebasTextos.SoloJuegos);
        Zona = LocalizadorFeebas.Zona(sav);
        _semillaGuardada = LocalizadorFeebas.Semilla(sav);
        Recalcular();
    }

    public static bool Aplica(SaveFile? sav) => LocalizadorFeebas.Aplica(sav);

    public ZonaFeebas Zona { get; }
    public bool EsCorona => Zona == ZonaFeebas.MonteCoronaB1F;
    public int Dias { get; private set; }
    public ResultadoFeebas Resultado { get; private set; } = null!;
    public IReadOnlyList<FilaFeebas> Filas { get; private set; } = [];
    public IReadOnlyList<PuntoMapa> Puntos { get; private set; } = [];

    public string Subtitulo => FeebasTextos.Subtitulo(FeebasTextos.Lugar(Zona), Resultado.Semilla.ToString(EsCorona ? "X8" : "X4", CultureInfo.InvariantCulture));
    public string Resumen => FeebasTextos.Resumen(Filas.Count);
    public string TextoDia => Dias == 0 ? FeebasTextos.DiaGuardado : FeebasTextos.DiasDespues(Dias);

    /// <summary>Mira el día <paramref name="dias"/> (0 es el de la partida). Solo cuenta en Sinnoh: la semilla de Hoenn no avanza con los días.</summary>
    public void IrAlDia(int dias)
    {
        Dias = EsCorona ? Math.Max(0, dias) : 0;
        Recalcular();
    }

    private void Recalcular()
    {
        Resultado = LocalizadorFeebas.Calcular(Zona, _semillaGuardada, Dias);
        Filas = [.. Resultado.Casillas.Select(c => new FilaFeebas(c, FeebasTextos.Casilla(c.Numero), FeebasTextos.Posicion(c.X, c.Y, FeebasTextos.Tramo(c, Zona)), Zona == ZonaFeebas.Ruta119 && LocalizadorFeebas.DudosasRuta119.Contains(c.Numero)))];
        Puntos = MapaFeebas.Puntos(Resultado);
    }
}
