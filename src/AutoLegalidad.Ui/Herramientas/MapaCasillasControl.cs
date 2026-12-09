// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.ComponentModel;
using System.Drawing.Drawing2D;
using AutoLegalidad.Compartido;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// Mapa de casillas del «Localizador de Feebas» dibujado con GDI+ (en Android lo dibuja Skia, <c>MapaCasillas</c>): un cuadrado por casilla de agua en su columna y fila, y las marcadas más grandes y con borde.
/// La geometría es la misma de Android (<see cref="MapaFeebas"/>): el lado de cada casilla se ajusta al ancho disponible (entre 4 y 14 píxeles de diseño; con la escala de Windows se multiplican) y el mapa crece hacia abajo.
/// Norte arriba. El control fija su propia altura al ancho que tenga.
/// </summary>
public sealed class MapaCasillasControl : Control
{
    private IReadOnlyList<PuntoMapa> _puntos = [];
    private double _lado;
    private bool _ajustando;

    public MapaCasillasControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Name = "P_PokekeepMapaFeebas";
        BackColor = Color.FromArgb(0x1E, 0x20, 0x1C);
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<PuntoMapa> Puntos
    {
        get => _puntos;
        set { _puntos = value ?? []; Reajustar(); Invalidate(); }
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Agua { get; set; } = Color.SteelBlue;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Marca { get; set; } = Color.Gold;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BordeMarca { get; set; } = Color.Black;

    /// <summary>Píxeles físicos por píxel de diseño (la escala de Windows de este control).</summary>
    private double Escala => Math.Max(DeviceDpi, 96) / 96.0;

    /// <summary>El lado de casilla, en píxeles de diseño, con que se dibuja ahora (0 sin puntos).</summary>
    public double LadoDiseno => _lado;

    /// <summary>
    /// Los rectángulos (en píxeles físicos del control) de cada casilla tal como se dibuja: las sin marcar primero y las marcadas después, encima. Lo usan el dibujo y las pruebas.
    /// </summary>
    public IReadOnlyList<(PuntoMapa Punto, RectangleF Rectangulo)> Rectangulos()
    {
        var r = new List<(PuntoMapa, RectangleF)>();
        if (MapaFeebas.Limites(_puntos) is not { } l || _lado <= 0) return r;
        var s = (float)Escala;
        foreach (var p in _puntos.Where(q => !q.Marcado).Concat(_puntos.Where(q => q.Marcado)))
        {
            var (x, y, w, h) = MapaFeebas.Rectangulo(p, l, _lado);
            r.Add((p, new RectangleF((float)x * s, (float)y * s, (float)w * s, (float)h * s)));
        }
        return r;
    }

    private void Reajustar()
    {
        if (_ajustando) return;
        _ajustando = true;
        try
        {
            _lado = MapaFeebas.Lado(_puntos, ClientSize.Width / Escala);
            if (MapaFeebas.Limites(_puntos) is null) return;
            var (_, alto) = MapaFeebas.Tamano(_puntos, _lado);
            var h = (int)Math.Ceiling(alto * Escala);
            if (Height != h) Height = h;
        }
        finally { _ajustando = false; }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Reajustar();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Reajustar();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.None;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        using var agua = new SolidBrush(Agua);
        using var marca = new SolidBrush(Marca);
        using var borde = new Pen(BordeMarca, (float)(Math.Max(1, _lado / 5) * Escala));
        foreach (var (p, r) in Rectangulos())
        {
            if (!p.Marcado) g.FillRectangle(agua, r);
            else
            {
                g.FillRectangle(marca, r);
                g.DrawRectangle(borde, r.X, r.Y, r.Width, r.Height);
            }
        }
    }
}
