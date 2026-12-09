// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Mapa de casillas dibujado (I-21, localizador de Feebas): un cuadrado por casilla de agua en su columna y fila, y las marcadas más grandes y con borde. El lado de cada casilla se ajusta al ancho
/// disponible (entre 4 y 14 px), así que el mapa entero cabe a lo ancho y crece hacia abajo. Norte arriba.
/// </summary>
public sealed class MapaCasillas : Control
{
    public static readonly StyledProperty<IReadOnlyList<PuntoMapa>?> PuntosProperty = AvaloniaProperty.Register<MapaCasillas, IReadOnlyList<PuntoMapa>?>(nameof(Puntos));
    public static readonly StyledProperty<IBrush?> AguaProperty = AvaloniaProperty.Register<MapaCasillas, IBrush?>(nameof(Agua));
    public static readonly StyledProperty<IBrush?> MarcaProperty = AvaloniaProperty.Register<MapaCasillas, IBrush?>(nameof(Marca));
    public static readonly StyledProperty<IBrush?> BordeMarcaProperty = AvaloniaProperty.Register<MapaCasillas, IBrush?>(nameof(BordeMarca));

    public const double LadoMinimo = MapaFeebas.LadoMinimo, LadoMaximo = MapaFeebas.LadoMaximo;
    private double _lado;

    /// <summary>El lado de casilla con que se midió y se dibuja el mapa (0 antes de medir).</summary>
    public double LadoActual => _lado;

    static MapaCasillas()
    {
        AffectsMeasure<MapaCasillas>(PuntosProperty);
        AffectsRender<MapaCasillas>(PuntosProperty, AguaProperty, MarcaProperty, BordeMarcaProperty);
    }

    public IReadOnlyList<PuntoMapa>? Puntos { get => GetValue(PuntosProperty); set => SetValue(PuntosProperty, value); }
    public IBrush? Agua { get => GetValue(AguaProperty); set => SetValue(AguaProperty, value); }
    public IBrush? Marca { get => GetValue(MarcaProperty); set => SetValue(MarcaProperty, value); }
    public IBrush? BordeMarca { get => GetValue(BordeMarcaProperty); set => SetValue(BordeMarcaProperty, value); }

    /// <summary>Columnas, filas y esquina del mapa (las coordenadas mínimas), o null si no hay puntos.</summary>
    public (int MinX, int MinY, int Columnas, int Filas)? Limites() => MapaFeebas.Limites(Puntos);

    /// <summary>El lado de una casilla para un ancho dado (descontado el margen de las marcas a cada lado).</summary>
    public double Lado(double ancho) => MapaFeebas.Lado(Puntos, ancho);

    /// <summary>Lo que una casilla marcada se agranda por cada lado, en fracción del lado; el mapa deja ese margen alrededor para que una marca del borde no se salga del control.</summary>
    public const double FraccionMarca = MapaFeebas.FraccionMarca;

    private static double Margen(double lado) => MapaFeebas.Margen(lado);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Limites() is not { } l) return default;
        var lado = _lado = Lado(availableSize.Width);
        var m = Margen(lado);
        return new Size(lado * l.Columnas + 2 * m, lado * l.Filas + 2 * m);
    }

    // La geometría de cada casilla es la del escritorio (MapaFeebas): las dos pantallas colocan lo mismo y solo cambia quién pinta.
    private static Rect Rectangulo(PuntoMapa p, (int MinX, int MinY, int Columnas, int Filas) l, double lado) { var r = MapaFeebas.Rectangulo(p, l, lado); return new Rect(r.X, r.Y, r.Ancho, r.Alto); }

    public override void Render(DrawingContext context)
    {
        if (Limites() is not { } l || Puntos is not { } puntos) return;
        // El lado que se midió: recalcularlo con Bounds.Width (el ancho ya ajustado al mapa) daría casillas más pequeñas y dejaría hueco debajo.
        var lado = _lado > 0 ? _lado : Lado(Bounds.Width);
        var agua = Agua ?? Brushes.SteelBlue;
        var marca = Marca ?? Brushes.Gold;
        var borde = new Pen(BordeMarca ?? Brushes.Black, Math.Max(1, lado / 5));
        foreach (var p in puntos.Where(q => !q.Marcado))
            context.FillRectangle(agua, Rectangulo(p, l, lado));
        // Las marcadas, encima y un poco más grandes, para que se vean aunque la casilla sea pequeña.
        foreach (var p in puntos.Where(q => q.Marcado))
        {
            context.DrawRectangle(marca, borde, Rectangulo(p, l, lado));
        }
    }
}
