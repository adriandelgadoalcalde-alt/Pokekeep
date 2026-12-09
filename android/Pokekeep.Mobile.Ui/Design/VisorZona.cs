// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// El visor de una zona del Safari de HeartGold/SoulSilver (<c>SafariArea4View</c> de PKHeX 26.12.02): el terreno del mapa (tierra, agua, sin terreno) en una cuadrícula de 32 × 32 casillas con los objetos de la zona encima, coloreados por
/// tipo y sombreados por fila, y rayados los que se solapan con otro o están sobre terreno que no vale. El clic del formulario es aquí un toque: sobre un objeto lo elige y sobre una casilla vacía lo coloca o lo mueve (<see cref="VisorSafariVm.Tocar"/>).
/// Con teclado: flechas para moverse por las casillas y Espacio o Intro para pulsar. La casilla mide lo que quepa a lo ancho (hasta <see cref="MaxCasilla"/>): en un móvil de 360 dp son unos 9 dp por casilla y «Ampliar» la deja en 28 con desplazamiento.
/// </summary>
public sealed class VisorZona : Control
{
    private const int Mundo = SafariZoneMap4.WorldSize;

    public static readonly StyledProperty<VisorSafariVm?> VmProperty = AvaloniaProperty.Register<VisorZona, VisorSafariVm?>(nameof(Vm));
    public static readonly StyledProperty<double> MaxCasillaProperty = AvaloniaProperty.Register<VisorZona, double>(nameof(MaxCasilla), 24);

    static VisorZona()
    {
        AffectsMeasure<VisorZona>(MaxCasillaProperty);
        AffectsRender<VisorZona>(VmProperty, IsEnabledProperty);
        FocusableProperty.OverrideDefaultValue<VisorZona>(true);
        VmProperty.Changed.AddClassHandler<VisorZona>((v, e) =>
        {
            if (e.OldValue is VisorSafariVm viejo) viejo.Cambiado -= v.InvalidateVisual;
            if (e.NewValue is VisorSafariVm nuevo) nuevo.Cambiado += v.InvalidateVisual;
            v.InvalidateVisual();
        });
    }

    public VisorZona() { GotFocus += (_, _) => InvalidateVisual(); LostFocus += (_, _) => InvalidateVisual(); }

    private int _cx, _cz;

    public VisorSafariVm? Vm { get => GetValue(VmProperty); set => SetValue(VmProperty, value); }
    /// <summary>Lado máximo de una casilla (dp).</summary>
    public double MaxCasilla { get => GetValue(MaxCasillaProperty); set => SetValue(MaxCasillaProperty, value); }

    /// <summary>Lo que el visor acaba de pulsar o recorrer: «X: 12  Z: 9  Y: 8  (#3)».</summary>
    public event Action<string>? CasillaDicha;

    private double Casilla(double ancho) => Math.Max(1, Math.Min(MaxCasilla, Math.Floor(ancho / Mundo)));

    protected override Size MeasureOverride(Size disponible)
    {
        var c = Casilla(double.IsInfinity(disponible.Width) ? Mundo * MaxCasilla : disponible.Width);
        return new Size(c * Mundo, c * Mundo);
    }

    private (int X, int Z)? Tile(Point p)
    {
        var c = Casilla(Bounds.Width);
        var x = (int)Math.Floor(p.X / c); var z = (int)Math.Floor(p.Y / c);
        return x >= 0 && z >= 0 && x < Mundo && z < Mundo ? (x, z) : null;
    }

    private void Pulsar(int x, int z)
    {
        if (!IsEnabled || Vm is not { } vm) return;
        _cx = x; _cz = z;
        vm.Tocar(x, z);
        CasillaDicha?.Invoke(vm.Casilla(x, z));
        InvalidateVisual();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || Tile(e.GetPosition(this)) is not { } t) return;
        Focus();
        Pulsar(t.X, t.Z);
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEnabled) return;
        switch (e.Key)
        {
            case Key.Left: _cx = Math.Max(0, _cx - 1); break;
            case Key.Right: _cx = Math.Min(Mundo - 1, _cx + 1); break;
            case Key.Up: _cz = Math.Max(0, _cz - 1); break;
            case Key.Down: _cz = Math.Min(Mundo - 1, _cz + 1); break;
            case Key.Space or Key.Enter: Pulsar(_cx, _cz); e.Handled = true; return;
            default: return;
        }
        if (Vm is { } vm) CasillaDicha?.Invoke(vm.Casilla(_cx, _cz));
        InvalidateVisual();
        e.Handled = true;
    }

    private static readonly Color SinTerreno = Color.FromRgb(60, 60, 60), Tierra = Color.FromRgb(190, 220, 160), Agua = Color.FromRgb(150, 190, 235);

    public override void Render(DrawingContext g)
    {
        if (Vm is not { } vm) return;
        var c = Casilla(Bounds.Width);
        var linea = new Pen(new SolidColorBrush(Color.FromArgb(40, 0, 0, 0)), 1);
        using (g.PushOpacity(IsEnabled ? 1.0 : 0.5))
        {
            for (var z = 0; z < Mundo; z++)
                for (var x = 0; x < Mundo; x++)
                {
                    var color = SafariZoneMap4.IsWater(vm.Mapa, x, z) ? Agua : SafariZoneMap4.IsLand(vm.Mapa, x, z) ? Tierra : SinTerreno;
                    g.DrawRectangle(new SolidColorBrush(color), linea, new Rect(x * c, z * c, c, c));
                }
            for (var k = 0; k < vm.Objetos.Length; k++)
                if (!vm.Objetos[k].IsEmpty) DibujarObjeto(g, vm, k, c);
        }
        var dorado = this.TryFindResource("Dorado", ActualThemeVariant, out var d) && d is IBrush bd ? bd : Brushes.Orange;
        // La fila elegida lleva un marco dorado por fuera; la casilla del teclado, otro más fino.
        if (vm.Elegida >= 0 && vm.Elegida < vm.Objetos.Length && !vm.Objetos[vm.Elegida].IsEmpty)
        {
            var o = vm.Objetos[vm.Elegida];
            var (w, p) = SafariZoneMap4.GetSize(o.Type);
            g.DrawRectangle(null, new Pen(dorado, Math.Max(2, c * 0.2)), new Rect(o.X * c - 1, o.Z * c - 1, (w * c) + 2, (p * c) + 2));
        }
        if (IsFocused) g.DrawRectangle(null, new Pen(Brushes.Black, 2), new Rect(_cx * c, _cz * c, c, c));
    }

    private static Color ColorDe(SafariZoneObjectType4 tipo, int fila) => DeHsl((int)tipo * 47 % 360, 0.7, 0.35 + (0.07 * (fila % 6)));

    private void DibujarObjeto(DrawingContext g, VisorSafariVm vm, int k, double c)
    {
        var o = vm.Objetos[k];
        var (w, d) = SafariZoneMap4.GetSize(o.Type);
        var rect = new Rect(o.X * c, o.Z * c, w * c, d * c);
        var color = ColorDe(o.Type, k);
        g.DrawRectangle(new SolidColorBrush(color), null, rect);
        var marca = vm.Colocacion[k];
        if (marca != SafariZonePlacement4.None)
        {
            // Solapa con otro: rayas en diagonal. Sobre terreno que no vale: cruz. Las dos cosas: las dos.
            var raya = new Pen(Brushes.Black, 1);
            using (g.PushClip(rect))
            {
                var paso = Math.Max(3, c / 2);
                if ((marca & SafariZonePlacement4.Overlap) != 0)
                    for (var s = -rect.Height; s < rect.Width; s += paso) g.DrawLine(raya, new Point(rect.X + s, rect.Bottom), new Point(rect.X + s + rect.Height, rect.Y));
                if ((marca & SafariZonePlacement4.Unplaceable) != 0)
                {
                    g.DrawLine(raya, rect.TopLeft, rect.BottomRight);
                    g.DrawLine(raya, rect.TopRight, rect.BottomLeft);
                }
            }
        }
        g.DrawRectangle(null, new Pen(Brushes.Black, 1), new Rect(rect.X + 0.5, rect.Y + 0.5, Math.Max(1, rect.Width - 1), Math.Max(1, rect.Height - 1)));
        if (c < 8) return;
        var luz = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
        var texto = new FormattedText((k + 1).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, Math.Max(6, c * 0.45), luz > 0.55 ? Brushes.Black : Brushes.White);
        g.DrawText(texto, new Point(rect.X + ((rect.Width - texto.Width) / 2), rect.Y + ((rect.Height - texto.Height) / 2)));
    }

    private static Color DeHsl(double h, double s, double l)
    {
        var c = (1 - Math.Abs((2 * l) - 1)) * s;
        var x = c * (1 - Math.Abs((h / 60 % 2) - 1));
        var m = l - (c / 2);
        var (r, g, b) = (int)(h / 60) switch { 0 => (c, x, 0d), 1 => (x, c, 0d), 2 => (0d, c, x), 3 => (0d, x, c), 4 => (x, 0d, c), _ => (c, 0d, x) };
        return Color.FromRgb((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
    }
}
