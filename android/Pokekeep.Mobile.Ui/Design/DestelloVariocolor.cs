// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Destello de variocolor (1.3.3, propuesta de la noche de fluidez): cuando una edición hace variocolor al Pokémon, unas estrellas doradas brotan sobre el sprite de la cabecera del editor
/// y se apagan en <see cref="Duracion"/>, como el brillo con el que el juego anuncia un variocolor. Va encima del sprite, sin tocar la maqueta ni recibir toques; con «Reducir movimiento»
/// no se anima. Cada subida de <see cref="Pulso"/> lo lanza de nuevo; el primer valor (al abrir el editor) no.
/// </summary>
public sealed class DestelloVariocolor : Control
{
    public static readonly StyledProperty<int> PulsoProperty = AvaloniaProperty.Register<DestelloVariocolor, int>(nameof(Pulso));
    public static readonly TimeSpan Duracion = TimeSpan.FromMilliseconds(900);

    /// <summary>Posición (fracción del control), retraso (fracción de la duración) y tamaño (dp) de cada estrella: repartidas alrededor del sprite, a destiempo.</summary>
    private static readonly (double X, double Y, double Retraso, double Tam)[] Estrellas =
    [
        (0.18, 0.16, 0.00, 24), (0.84, 0.22, 0.12, 18), (0.55, 0.02, 0.22, 14), (0.10, 0.70, 0.30, 16), (0.88, 0.76, 0.40, 22), (0.50, 0.52, 0.50, 12),
    ];

    private static readonly IBrush Oro = new SolidColorBrush(Color.Parse("#FFF2D27A"));
    /// <summary>Contorno ámbar oscuro: sin él, el oro pálido se perdía sobre el fondo crema del tema claro (comprobado en el emulador).</summary>
    private static readonly IPen Contorno = new Pen(new SolidColorBrush(Color.Parse("#FFA86B12")), 1.5);
    private static readonly IBrush Blanco = new SolidColorBrush(Color.Parse("#FFFFFFFF"));

    private TimeSpan? _inicio;
    private double _progreso = 1;   // 1 = apagado

    static DestelloVariocolor()
    {
        IsHitTestVisibleProperty.OverrideDefaultValue<DestelloVariocolor>(false);
        PulsoProperty.Changed.AddClassHandler<DestelloVariocolor>((d, e) => { if (e.OldValue is int a && e.NewValue is int b && b > a) d.Lanzar(); });
    }

    public int Pulso { get => GetValue(PulsoProperty); set => SetValue(PulsoProperty, value); }

    /// <summary>Hay un destello en curso (pruebas).</summary>
    public bool Animando => _progreso < 1;

    private void Lanzar()
    {
        if (Movimiento.Reducido || TopLevel.GetTopLevel(this) is not { } top) return;
        _inicio = null; _progreso = 0;
        InvalidateVisual();
        top.RequestAnimationFrame(Fotograma);
    }

    private void Fotograma(TimeSpan t)
    {
        _inicio ??= t;
        _progreso = Math.Min(1, (t - _inicio.Value).TotalMilliseconds / Duracion.TotalMilliseconds);
        InvalidateVisual();
        if (_progreso < 1 && TopLevel.GetTopLevel(this) is { } top) top.RequestAnimationFrame(Fotograma);
    }

    /// <summary>Pruebas: congela el destello en un instante para dibujarlo.</summary>
    internal void Congelar(double progreso) { _progreso = progreso; InvalidateVisual(); }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _progreso = 1;
    }

    /// <summary>Escala y opacidad de una estrella en el instante <paramref name="progreso"/>: crece deprisa, aguanta y se apaga (0 antes de su retraso y al final).</summary>
    public static (double Escala, double Opacidad) Estado(double progreso, double retraso)
    {
        var vida = 1 - retraso * 0.6;
        var p = (progreso - retraso * 0.6) / (vida * 0.7);
        if (p <= 0 || p >= 1) return (0, 0);
        var escala = p < 0.35 ? p / 0.35 : 1 - (p - 0.35) / 0.65 * 0.4;
        var opacidad = p < 0.6 ? 1 : 1 - (p - 0.6) / 0.4;
        return (escala, opacidad);
    }

    public override void Render(DrawingContext c)
    {
        if (_progreso >= 1) return;
        var b = Bounds.Size;
        foreach (var (x, y, retraso, tam) in Estrellas)
        {
            var (escala, opacidad) = Estado(_progreso, retraso);
            if (opacidad <= 0) continue;
            using (c.PushOpacity(opacidad))
            {
                var centro = new Point(b.Width * x, b.Height * y);
                c.DrawGeometry(Oro, Contorno, Estrella(centro, tam / 2 * escala, 0.28));
                c.DrawGeometry(Blanco, null, Estrella(centro, tam / 4 * escala, 0.35));
            }
        }
    }

    /// <summary>Estrella de cuatro puntas (el brillo clásico), con la cintura a <paramref name="cintura"/> del radio.</summary>
    private static StreamGeometry Estrella(Point c, double r, double cintura)
    {
        var g = new StreamGeometry();
        using var ctx = g.Open();
        for (var i = 0; i < 8; i++)
        {
            var ang = Math.PI / 4 * i - Math.PI / 2;
            var rr = i % 2 == 0 ? r : r * cintura;
            var p = new Point(c.X + Math.Cos(ang) * rr, c.Y + Math.Sin(ang) * rr);
            if (i == 0) ctx.BeginFigure(p, true); else ctx.LineTo(p);
        }
        ctx.EndFigure(true);
        return g;
    }
}
