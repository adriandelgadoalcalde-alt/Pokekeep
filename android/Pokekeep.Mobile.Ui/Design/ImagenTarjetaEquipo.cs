// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.Modelo;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Dibuja la <see cref="TarjetaEquipo"/> como PNG (1.3.3). La tarjeta tiene su propia paleta, la del icono de Pokekeep (fondo oscuro y dorado), igual en tema claro u oscuro: es una imagen
/// que va a otra app y se tiene que ver igual allí. Los controles se construyen en código, sin recursos del tema (fuera de la ventana no se resuelven), y se dibujan con
/// <see cref="RenderTargetBitmap"/> a <see cref="Escala"/> píxeles por dp: 1080 px de ancho, el de una foto de móvil.
/// </summary>
public static class ImagenTarjetaEquipo
{
    public const double Ancho = 360, Escala = 3;

    private static readonly IBrush Fondo = new SolidColorBrush(Color.Parse("#1F1D18"));
    private static readonly IBrush Ficha = new SolidColorBrush(Color.Parse("#2A2721"));
    private static readonly IBrush BordeFicha = new SolidColorBrush(Color.Parse("#3D372C"));
    private static readonly IBrush Dorado = new SolidColorBrush(Color.Parse("#E5C991"));
    private static readonly IBrush Texto = new SolidColorBrush(Color.Parse("#F3EBD8"));
    private static readonly IBrush TextoSec = new SolidColorBrush(Color.Parse("#B9AE97"));
    private static readonly IBrush Pie = new SolidColorBrush(Color.Parse("#8C8270"));

    private static FontFamily Fuente => Application.Current?.TryGetResource("FuenteRoboto", null, out var f) == true && f is FontFamily ff ? ff : FontFamily.Default;

    /// <summary>El control de la tarjeta, ya medido y colocado (las pruebas miran su geometría; <see cref="Png"/> lo dibuja).</summary>
    public static Control Construir(TarjetaEquipo t, int modoSprites = 0)
    {
        var fuente = Fuente;
        TextBlock T(string texto, double tam, IBrush color, FontWeight peso = FontWeight.Normal) => new()
        {
            Text = texto, FontSize = tam, Foreground = color, FontWeight = peso, FontFamily = fuente, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap,
        };

        var cabecera = new StackPanel { Spacing = 2, Margin = new Thickness(0, 0, 0, 14) };
        cabecera.Children.Add(T(t.Titulo, 20, Dorado, FontWeight.Bold));
        cabecera.Children.Add(T(t.Juego, 13, TextoSec));

        var rejilla = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), ColumnSpacing = 10, RowSpacing = 10 };
        for (var i = 0; i < (t.Pokemon.Count + 1) / 2; i++) rejilla.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (var i = 0; i < t.Pokemon.Count; i++)
        {
            var p = t.Pokemon[i];
            var sprite = new SpritePokemon
            {
                Width = 56, Height = 56, UnSoloPokemon = true, Grande = true, Contexto = p.Contexto, Especie = p.Especie, Forma = p.Forma, ArgumentoForma = p.ArgumentoForma,
                Genero = p.Genero, Brillante = p.Brillante, Huevo = p.Huevo, VersionJuego = t.Version, Modo = (Pokekeep.Sprites.ModoSprites)modoSprites, Foreground = TextoSec,
                VerticalAlignment = VerticalAlignment.Center,
            };
            var datos = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
            datos.Children.Add(Dos(T(p.Nombre, 14, Texto, FontWeight.Bold)));
            var nivel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            if (!p.Huevo) nivel.Children.Add(T(IdiomaInterfaz.F("Tarjeta.Nivel", p.Nivel), 12, TextoSec));
            if (p.Brillante) nivel.Children.Add(T("★", 12, Dorado, FontWeight.Bold));
            datos.Children.Add(nivel);
            if (!p.Huevo)
            {
                var tipos = new WrapPanel { ItemSpacing = 4, LineSpacing = 4 };   // dos tipos largos («Volador», «Psychic») pasan a la línea de abajo
                tipos.Children.Add(Chip(p.Tipo1, p.TextoTipo1, fuente));
                if (p.TextoTipo2 is { Length: > 0 } t2) tipos.Children.Add(Chip(p.Tipo2, t2, fuente));
                datos.Children.Add(tipos);
            }
            if (p.Objeto is { } obj) datos.Children.Add(Dos(T(obj, 11, TextoSec)));
            var fila = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), ColumnSpacing = 8 };
            fila.Children.Add(sprite);
            Grid.SetColumn(datos, 1); fila.Children.Add(datos);
            var ficha = new Border { Tag = "ficha", Background = Ficha, BorderBrush = BordeFicha, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(8, 10), Child = fila, MinHeight = 96 };
            Grid.SetRow(ficha, i / 2); Grid.SetColumn(ficha, i % 2);
            rejilla.Children.Add(ficha);
        }

        var pie = T(IdiomaInterfaz.T("Tarjeta.Pie"), 11, Pie);
        pie.Margin = new Thickness(0, 14, 0, 0);
        pie.HorizontalAlignment = HorizontalAlignment.Right;

        var cuerpo = new StackPanel();
        cuerpo.Children.Add(cabecera); cuerpo.Children.Add(rejilla); cuerpo.Children.Add(pie);
        var raiz = new Border { Background = Fondo, Padding = new Thickness(18, 20), Width = Ancho, Child = cuerpo };
        RenderOptions.SetBitmapInterpolationMode(raiz, BitmapInterpolationMode.None);   // sprites de píxeles nítidos al ampliar
        raiz.Measure(new Size(Ancho, double.PositiveInfinity));
        raiz.Arrange(new Rect(raiz.DesiredSize));
        return raiz;
    }

    /// <summary>Nombres y objetos largos («Semilla Milagro», «Pañuelo de Seda», un mote de 12 letras): hasta dos líneas antes de recortar.</summary>
    private static TextBlock Dos(TextBlock t) { t.TextWrapping = TextWrapping.Wrap; t.MaxLines = 2; return t; }

    private static Border Chip(int tipo, string texto, FontFamily fuente) => new()
    {
        Background = new SolidColorBrush(PaletaTipos.Fondo(tipo)), BorderBrush = new SolidColorBrush(PaletaTipos.Borde(tipo)), BorderThickness = new Thickness(1.5),
        CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 1),
        Child = new TextBlock { Text = texto, FontSize = 10, Foreground = Brushes.White, FontWeight = FontWeight.Medium, FontFamily = fuente },
    };

    /// <summary>La tarjeta en PNG.</summary>
    public static byte[] Png(TarjetaEquipo t, int modoSprites = 0)
    {
        var c = Construir(t, modoSprites);
        var tam = new PixelSize((int)Math.Ceiling(c.Bounds.Width * Escala), (int)Math.Ceiling(c.Bounds.Height * Escala));
        using var rtb = new RenderTargetBitmap(tam, new Vector(96 * Escala, 96 * Escala));
        rtb.Render(c);
        using var ms = new MemoryStream();
        rtb.Save(ms);
        return ms.ToArray();
    }
}
