// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Compartido;

/// <summary>Un punto del mapa: columna, fila y si va marcado.</summary>
public readonly record struct PuntoMapa(int X, int Y, bool Marcado);

/// <summary>
/// La geometría del mapa de casillas del localizador de Feebas (I-21): la que dibuja Skia/Avalonia en Android y GDI+ en el escritorio. Las dos pantallas llaman a esta clase para saber cuántas columnas y filas
/// tiene el mapa, qué lado tiene cada casilla para un ancho dado y dónde cae cada una, así que cada casilla marcada sale en el mismo sitio relativo en las dos: lo único que cambia es quién pinta.
/// Un cuadrado por casilla de agua en su columna y fila; las marcadas, más grandes y con borde. El lado se ajusta al ancho disponible (entre 4 y 14 px), norte arriba.
/// </summary>
public static class MapaFeebas
{
    public const double LadoMinimo = 4, LadoMaximo = 14;

    /// <summary>Lo que una casilla marcada se agranda por cada lado, en fracción del lado; el mapa deja ese margen alrededor para que una marca del borde no se salga del control.</summary>
    public const double FraccionMarca = 0.35;

    /// <summary>Todas las casillas de agua de la zona, con las de <paramref name="resultado"/> marcadas.</summary>
    public static IReadOnlyList<PuntoMapa> Puntos(ResultadoFeebas resultado)
    {
        var marcadas = resultado.Casillas.Select(c => c.Numero).ToHashSet();
        return [.. resultado.Todas.Select(c => new PuntoMapa(c.X, c.Y, marcadas.Contains(c.Numero)))];
    }

    /// <summary>Columnas, filas y esquina del mapa (las coordenadas mínimas), o null si no hay puntos.</summary>
    public static (int MinX, int MinY, int Columnas, int Filas)? Limites(IReadOnlyList<PuntoMapa>? puntos)
    {
        if (puntos is null || puntos.Count == 0) return null;
        int minX = puntos.Min(q => q.X), maxX = puntos.Max(q => q.X), minY = puntos.Min(q => q.Y), maxY = puntos.Max(q => q.Y);
        return (minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    /// <summary>El lado de una casilla para un ancho dado (descontado el margen de las marcas a cada lado). Con ancho infinito, el máximo.</summary>
    public static double Lado(IReadOnlyList<PuntoMapa>? puntos, double ancho)
    {
        if (Limites(puntos) is not { } l) return 0;
        var lado = double.IsInfinity(ancho) ? LadoMaximo : Math.Floor(ancho / (l.Columnas + 2 * FraccionMarca + 0.2));
        return Math.Clamp(lado, LadoMinimo, LadoMaximo);
    }

    /// <summary>El margen que el mapa deja alrededor para las marcas del borde.</summary>
    public static double Margen(double lado) => Math.Ceiling(lado * FraccionMarca) + 1;

    /// <summary>El tamaño del mapa para ese lado: casillas más el margen de cada lado.</summary>
    public static (double Ancho, double Alto) Tamano(IReadOnlyList<PuntoMapa>? puntos, double lado)
    {
        if (Limites(puntos) is not { } l) return (0, 0);
        var m = Margen(lado);
        return (lado * l.Columnas + 2 * m, lado * l.Filas + 2 * m);
    }

    /// <summary>El rectángulo (x, y, ancho, alto) de una casilla ya colocada: las sin marcar, un píxel más pequeñas y desplazadas medio píxel; las marcadas, agrandadas por <see cref="FraccionMarca"/>.</summary>
    public static (double X, double Y, double Ancho, double Alto) Rectangulo(PuntoMapa p, (int MinX, int MinY, int Columnas, int Filas) limites, double lado)
    {
        var m = Margen(lado);
        var x = m + (p.X - limites.MinX) * lado;
        var y = m + (p.Y - limites.MinY) * lado;
        if (!p.Marcado) return (x + 0.5, y + 0.5, lado - 1, lado - 1);
        var d = lado * FraccionMarca;
        return (x - d, y - d, lado + 2 * d, lado + 2 * d);
    }
}
