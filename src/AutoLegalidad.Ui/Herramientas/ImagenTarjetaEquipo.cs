// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using AutoLegalidad.Compartido;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>Un texto de la tarjeta con la caja (en unidades de diseño) en la que se dibuja: lo que mide <see cref="ImagenTarjetaEquipo.Disenar"/> y lo que pinta <see cref="ImagenTarjetaEquipo.Dibujar"/>.</summary>
public sealed record TextoTarjeta(string Texto, RectangleF Caja, float Tamano, bool Negrita, Color Color, bool VariasLineas);

/// <summary>Una etiqueta de tipo de la ficha: su caja, su texto y los colores del tipo.</summary>
public sealed record EtiquetaTarjeta(int Tipo, string Texto, RectangleF Caja, RectangleF CajaTexto);

/// <summary>Una ficha de un Pokémon: su rectángulo, el del sprite y lo que lleva dentro.</summary>
public sealed record FichaTarjeta(PokemonTarjeta Pokemon, RectangleF Ficha, RectangleF Sprite, IReadOnlyList<TextoTarjeta> Textos, IReadOnlyList<EtiquetaTarjeta> Etiquetas);

/// <summary>El diseño medido de la tarjeta, en unidades de diseño (360 de ancho): cada caja de texto y cada ficha, antes de dibujar nada.</summary>
public sealed record DisenoTarjeta(SizeF Tamano, IReadOnlyList<TextoTarjeta> Cabecera, IReadOnlyList<FichaTarjeta> Fichas, TextoTarjeta Pie);

/// <summary>
/// Dibuja la <see cref="TarjetaEquipo"/> como PNG con GDI+ (en Android lo hace Skia, <c>ImagenTarjetaEquipo</c>). Mismo diseño: paleta del icono de Pokekeep (fondo oscuro y dorado, igual en cualquier tema, porque
/// es una imagen que va a otra app), 360 unidades de ancho, dos columnas de fichas con el sprite, el nombre, el nivel, los tipos y el objeto, y se saca a <see cref="Escala"/> píxeles por unidad (1080 píxeles de ancho,
/// el de una foto de móvil). El diseño se mide antes de dibujar (<see cref="Disenar"/>) para que la prueba pueda comprobar que ningún texto se sale de su caja.
/// </summary>
public static class ImagenTarjetaEquipo
{
    public const float Ancho = 360, Escala = 3;
    private const float MargenX = 18, MargenY = 20, Hueco = 10, LadoSprite = 56, AltoMinimoFicha = 96, RadioFicha = 14;

    private static readonly Color Fondo = Color.FromArgb(0x1F, 0x1D, 0x18);
    private static readonly Color Ficha = Color.FromArgb(0x2A, 0x27, 0x21);
    private static readonly Color BordeFicha = Color.FromArgb(0x3D, 0x37, 0x2C);
    private static readonly Color Dorado = Color.FromArgb(0xE5, 0xC9, 0x91);
    private static readonly Color Texto = Color.FromArgb(0xF3, 0xEB, 0xD8);
    private static readonly Color TextoSec = Color.FromArgb(0xB9, 0xAE, 0x97);
    private static readonly Color PieColor = Color.FromArgb(0x8C, 0x82, 0x70);
    private const string Familia = "Segoe UI";

    private static StringFormat Formato(bool variasLineas) => new(StringFormat.GenericTypographic)
    {
        Trimming = variasLineas ? StringTrimming.EllipsisWord : StringTrimming.EllipsisCharacter,
        FormatFlags = (StringFormat.GenericTypographic.FormatFlags | StringFormatFlags.LineLimit) & ~StringFormatFlags.NoWrap | (variasLineas ? 0 : StringFormatFlags.NoWrap),
    };

    private static Font Fuente(float tam, bool negrita) => new(Familia, tam, negrita ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);

    private static Color Rgb(int c) => Color.FromArgb(c >> 16 & 0xFF, c >> 8 & 0xFF, c & 0xFF);

    /// <summary>El tamaño de un texto en una línea (ancho medido, alto de línea), o en varias hasta <paramref name="maxLineas"/> con el ancho dado.</summary>
    private static SizeF Medir(Graphics g, string texto, float tam, bool negrita, float anchoMax, int maxLineas)
    {
        using var f = Fuente(tam, negrita);
        using var fmt = Formato(maxLineas > 1);
        var linea = f.GetHeight(g);
        var s = g.MeasureString(texto, f, new SizeF(anchoMax, linea * maxLineas + 1), fmt);
        return new SizeF(Math.Min(s.Width, anchoMax), Math.Min(s.Height, linea * maxLineas));
    }

    /// <summary>Mide la tarjeta: dónde va cada texto y cada ficha, sin dibujar.</summary>
    public static DisenoTarjeta Disenar(TarjetaEquipo t)
    {
        using var lienzo = new Bitmap(1, 1);
        using var g = Graphics.FromImage(lienzo);
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        g.PageUnit = GraphicsUnit.Pixel;
        var ancho = Ancho - 2 * MargenX;
        var y = MargenY;

        var cabecera = new List<TextoTarjeta>();
        var tit = Medir(g, t.Titulo, 20, true, ancho, 1);
        cabecera.Add(new TextoTarjeta(t.Titulo, new RectangleF(MargenX, y, ancho, tit.Height), 20, true, Dorado, false));
        y += tit.Height + 2;
        var juego = Medir(g, t.Juego, 13, false, ancho, 1);
        cabecera.Add(new TextoTarjeta(t.Juego, new RectangleF(MargenX, y, ancho, juego.Height), 13, false, TextoSec, false));
        y += juego.Height + 14;

        var colAncho = (ancho - Hueco) / 2;
        var fichas = new List<FichaTarjeta>();
        for (var fila = 0; fila * 2 < t.Pokemon.Count; fila++)
        {
            var delFila = new List<(int Col, float Alto, Func<float, float, float, FichaTarjeta> Montar)>();
            for (var col = 0; col < 2 && fila * 2 + col < t.Pokemon.Count; col++)
            {
                var (alto, montar) = DisenarFicha(g, t.Pokemon[fila * 2 + col], colAncho);
                delFila.Add((col, alto, montar));
            }
            var altoFila = delFila.Max(d => d.Alto);
            foreach (var d in delFila) fichas.Add(d.Montar(MargenX + d.Col * (colAncho + Hueco), y, altoFila));
            y += altoFila + Hueco;
        }
        y -= fichas.Count > 0 ? Hueco : 0;

        y += 14;
        var pieTam = Medir(g, TarjetaTextos.Pie, 11, false, ancho, 1);
        var pie = new TextoTarjeta(TarjetaTextos.Pie, new RectangleF(MargenX + ancho - pieTam.Width - 1, y, pieTam.Width + 1, pieTam.Height), 11, false, PieColor, false);
        y += pieTam.Height + MargenY;
        return new DisenoTarjeta(new SizeF(Ancho, y), cabecera, fichas, pie);
    }

    /// <summary>Mide una ficha: devuelve su alto propio y una función que la coloca en (x, y) con el alto final de su fila, centrando sprite y datos en él.</summary>
    private static (float Alto, Func<float, float, float, FichaTarjeta> Montar) DisenarFicha(Graphics g, PokemonTarjeta p, float anchoFicha)
    {
        const float relleno = 8, rellenoV = 10, huecoColumnas = 8;
        var xDatos = relleno + LadoSprite + huecoColumnas;
        var anchoDatos = anchoFicha - xDatos - relleno;   // la columna de datos llega hasta el relleno derecho
        var textos = new List<TextoTarjeta>();
        var etiquetas = new List<EtiquetaTarjeta>();
        var y = 0f;

        var nombre = Medir(g, p.Nombre, 14, true, anchoDatos, 2);
        textos.Add(new TextoTarjeta(p.Nombre, new RectangleF(xDatos, y, anchoDatos, nombre.Height), 14, true, Texto, true));
        y += nombre.Height + 3;
        if (!p.Huevo || p.Brillante)
        {
            var x = xDatos;
            var altoNivel = 0f;
            if (!p.Huevo)
            {
                var nivelTexto = TarjetaTextos.Nivel(p.Nivel);
                var nivel = Medir(g, nivelTexto, 12, false, anchoDatos, 1);
                textos.Add(new TextoTarjeta(nivelTexto, new RectangleF(x, y, nivel.Width + 1, nivel.Height), 12, false, TextoSec, false));
                x += nivel.Width + 6;
                altoNivel = nivel.Height;
            }
            if (p.Brillante)
            {
                var estrella = Medir(g, "★", 12, true, anchoDatos, 1);
                textos.Add(new TextoTarjeta("★", new RectangleF(x, y, estrella.Width + 1, estrella.Height), 12, true, Dorado, false));
                altoNivel = Math.Max(altoNivel, estrella.Height);
            }
            y += altoNivel + 3;
        }
        if (!p.Huevo)
        {
            // Etiquetas de tipo: una al lado de la otra, o la segunda en la línea de abajo si no caben (4 de hueco).
            var x = xDatos; var altoLinea = 0f;
            var tipos = new List<(int Tipo, string Texto)> { (p.Tipo1, p.TextoTipo1) };
            if (p.TextoTipo2 is { Length: > 0 } t2) tipos.Add((p.Tipo2, t2));
            foreach (var (tipo, texto) in tipos)
            {
                var ts = Medir(g, texto, 10, false, anchoDatos, 1);
                var w = ts.Width + 12 + 3 + 1; var h = ts.Height + 2 + 3;
                if (x > xDatos && x + w > xDatos + anchoDatos) { x = xDatos; y += altoLinea + 4; altoLinea = 0; }
                var caja = new RectangleF(x, y, Math.Min(w, anchoDatos), h);
                etiquetas.Add(new EtiquetaTarjeta(tipo, texto, caja, new RectangleF(caja.X + 7.5f, caja.Y + 2.5f, Math.Max(caja.Width - 15, 1), ts.Height)));
                x += w + 4; altoLinea = Math.Max(altoLinea, h);
            }
            y += altoLinea + 3;
        }
        if (p.Objeto is { } objeto)
        {
            var o = Medir(g, objeto, 11, false, anchoDatos, 2);
            textos.Add(new TextoTarjeta(objeto, new RectangleF(xDatos, y, anchoDatos, o.Height), 11, false, TextoSec, true));
            y += o.Height + 3;
        }
        var altoDatos = y - 3;
        var alto = Math.Max(AltoMinimoFicha, Math.Max(LadoSprite, altoDatos) + 2 * rellenoV);
        return (alto, (x, yy, altoFila) =>
        {
            var dy = yy + (altoFila - altoDatos) / 2;   // los datos, centrados en la ficha (como el VerticalAlignment.Center de Android)
            RectangleF Mover(RectangleF r) => new(x + r.X, dy + r.Y, r.Width, r.Height);
            return new FichaTarjeta(p, new RectangleF(x, yy, anchoFicha, altoFila), new RectangleF(x + relleno, yy + (altoFila - LadoSprite) / 2, LadoSprite, LadoSprite),
                [.. textos.Select(tx => tx with { Caja = Mover(tx.Caja) })], [.. etiquetas.Select(e => e with { Caja = Mover(e.Caja), CajaTexto = Mover(e.CajaTexto) })]);
        });
    }

    private static GraphicsPath Redondeado(RectangleF r, float radio)
    {
        var d = radio * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void Escribir(Graphics g, TextoTarjeta t)
    {
        using var f = Fuente(t.Tamano, t.Negrita);
        using var b = new SolidBrush(t.Color);
        using var fmt = Formato(t.VariasLineas);
        g.DrawString(t.Texto, f, b, t.Caja, fmt);
    }

    /// <summary>Dibuja el diseño en <paramref name="g"/> (ya con la escala puesta). Sin sprites, para poder probar el texto.</summary>
    private static void Dibujar(Graphics g, TarjetaEquipo t, DisenoTarjeta d, Func<PokemonTarjeta, Bitmap?> sprite)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        using (var fondo = new SolidBrush(Fondo)) g.FillRectangle(fondo, 0, 0, d.Tamano.Width, d.Tamano.Height);
        foreach (var c in d.Cabecera) Escribir(g, c);
        foreach (var f in d.Fichas)
        {
            using (var ruta = Redondeado(new RectangleF(f.Ficha.X + 0.5f, f.Ficha.Y + 0.5f, f.Ficha.Width - 1, f.Ficha.Height - 1), RadioFicha))
            using (var relleno = new SolidBrush(Ficha))
            using (var borde = new Pen(BordeFicha, 1))
            {
                g.FillPath(relleno, ruta);
                g.DrawPath(borde, ruta);
            }
            if (sprite(f.Pokemon) is { } bmp)
            {
                var previo = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;   // sprites de píxeles nítidos al ampliar
                var visible = Visible(bmp);
                g.DrawImage(bmp, DestinoSprite(visible, f.Sprite), visible, GraphicsUnit.Pixel);
                g.InterpolationMode = previo;
            }
            foreach (var x in f.Textos) Escribir(g, x);
            foreach (var e in f.Etiquetas)
            {
                using var ruta = Redondeado(e.Caja, 6);
                using var relleno = new SolidBrush(Rgb(ColoresTipos.Fondo(e.Tipo)));
                using var borde = new Pen(Rgb(ColoresTipos.Borde(e.Tipo)), 1.5f);
                g.FillPath(relleno, ruta);
                g.DrawPath(borde, ruta);
                Escribir(g, new TextoTarjeta(e.Texto, e.CajaTexto, 10, false, Color.White, false));
            }
        }
        Escribir(g, d.Pie);
    }

    /// <summary>
    /// La parte visible del sprite (píxeles con alfa mayor que 8, el mismo umbral que <c>Sprites.Recuadro</c> de Android). El sprite de caja de PKHeX es un lienzo de
    /// 68 x 56 con mucho margen transparente: dibujado entero en el hueco de 56, el Pokémon salía diminuto. Android dibuja solo el Pokémon (<c>UnSoloPokemon</c>).
    /// </summary>
    public static Rectangle Visible(Bitmap bmp)
    {
        int x0 = bmp.Width, y0 = bmp.Height, x1 = -1, y1 = -1;
        var datos = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var fila = new byte[datos.Stride];
            for (var y = 0; y < bmp.Height; y++)
            {
                System.Runtime.InteropServices.Marshal.Copy(datos.Scan0 + y * datos.Stride, fila, 0, datos.Stride);
                for (var x = 0; x < bmp.Width; x++)
                    if (fila[x * 4 + 3] > 8) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
            }
        }
        finally { bmp.UnlockBits(datos); }
        return x1 >= x0 && y1 >= y0 ? new Rectangle(x0, y0, x1 - x0 + 1, y1 - y0 + 1) : new Rectangle(0, 0, bmp.Width, bmp.Height);
    }

    /// <summary>Encaja <paramref name="origen"/> en <paramref name="hueco"/> sin deformarlo, centrado.</summary>
    public static RectangleF DestinoSprite(Rectangle origen, RectangleF hueco)
    {
        var k = Math.Min(hueco.Width / origen.Width, hueco.Height / origen.Height);
        var w = origen.Width * k; var h = origen.Height * k;
        return new RectangleF(hueco.X + (hueco.Width - w) / 2, hueco.Y + (hueco.Height - h) / 2, w, h);
    }

    /// <summary>El sprite de caja de un Pokémon (el de PKHeX con su modo de sprites), sin objeto.</summary>
    public static Bitmap? SpriteDe(PokemonTarjeta p)
    {
        try
        {
            return SpriteUtil.GetSprite((ushort)p.Especie, (byte)p.Forma, (byte)p.Genero, p.ArgumentoForma, 0, p.Huevo, p.Brillante ? Shiny.Always : Shiny.Never, (EntityContext)p.Contexto);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or IndexOutOfRangeException or System.Resources.MissingManifestResourceException) { return null; }
    }

    /// <summary>La tarjeta como imagen a <paramref name="escala"/> píxeles por unidad de diseño (3 por defecto: 1080 píxeles de ancho).</summary>
    public static Bitmap Imagen(TarjetaEquipo t, float escala = Escala, Func<PokemonTarjeta, Bitmap?>? sprite = null)
    {
        var d = Disenar(t);
        var bmp = new Bitmap((int)Math.Ceiling(d.Tamano.Width * escala), (int)Math.Ceiling(d.Tamano.Height * escala), PixelFormat.Format32bppArgb);
        bmp.SetResolution(96, 96);
        using var g = Graphics.FromImage(bmp);
        g.ScaleTransform(escala, escala);
        Dibujar(g, t, d, sprite ?? SpriteDe);
        return bmp;
    }

    /// <summary>La tarjeta en PNG.</summary>
    public static byte[] Png(TarjetaEquipo t, float escala = Escala, Func<PokemonTarjeta, Bitmap?>? sprite = null)
    {
        using var bmp = Imagen(t, escala, sprite);
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}
