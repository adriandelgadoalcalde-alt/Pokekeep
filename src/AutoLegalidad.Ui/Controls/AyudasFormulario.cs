// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Ui.Controls;

/// <summary>Pequeñas ayudas de diseño que repiten los formularios propios de Pokekeep.</summary>
public static class AyudasFormulario
{
    /// <summary>
    /// Que las etiquetas de texto largo (con <see cref="Label.AutoSize"/>) ocupen como mucho el ancho de <paramref name="contenedor"/> y pasen a la línea de abajo en vez de salirse (E-01: crecen con las líneas
    /// que pida su texto, también en inglés y a 125 y 150 %). Se reajustan cada vez que cambia el ancho del contenedor.
    /// </summary>
    public static void AjustarAncho(Control contenedor, params Label[] etiquetas)
    {
        void Poner()
        {
            var ancho = Math.Max(contenedor.ClientSize.Width - contenedor.Padding.Horizontal - 8, 1);
            foreach (var l in etiquetas) l.MaximumSize = new Size(ancho, 0);
        }
        contenedor.SizeChanged += (_, _) => Poner();
        Poner();
    }

    /// <summary>Reparte el ancho de una lista entre sus columnas según porcentajes (la última se queda con lo que sobra), cada vez que cambia su tamaño.</summary>
    public static void RepartirColumnas(ListView lista, params int[] porcentajes)
    {
        void Poner()
        {
            var ancho = lista.ClientSize.Width;
            if (ancho < 100 || lista.Columns.Count != porcentajes.Length) return;
            var usado = 0;
            for (var i = 0; i < porcentajes.Length - 1; i++)
            {
                lista.Columns[i].Width = ancho * porcentajes[i] / 100;
                usado += lista.Columns[i].Width;
            }
            lista.Columns[^1].Width = Math.Max(ancho - usado - 2, 20);
        }
        lista.Resize += (_, _) => Poner();
        lista.HandleCreated += (_, _) => Poner();
    }
}
