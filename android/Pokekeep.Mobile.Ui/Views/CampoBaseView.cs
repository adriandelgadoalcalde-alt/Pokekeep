// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Views;

/// <summary>
/// Base de las piezas de un campo de editor de partida (una por tipo: número, texto, lista, interruptor, acción, archivo, solo lectura). <see cref="CampoPView"/> construye solo la que el campo
/// usa; antes cada campo construía las siete y escondía seis con «IsVisible», y en un formulario de cien campos eso era la mayor parte de lo que tardaba en abrir (1.3.0).
/// La pieza no se pone en el árbol: se le saca su control raíz (<see cref="Extraer"/>) y ese va directo al campo, sin una capa de más, para que el diseño (y el redondeo de cada
/// posición) sea exactamente el del bloque que antes estaba dentro de <see cref="CampoPView"/>.
/// </summary>
public abstract class CampoBaseView : UserControl
{
    /// <summary>Lo que cada pieza ajusta según el campo que va a mostrar (por ejemplo, quitar la caja de texto que no usa).</summary>
    protected virtual void Preparar(CampoPVm campo) { }

    /// <summary>Devuelve el control raíz de la pieza, ya ajustado al campo; la pieza queda vacía.</summary>
    public Control Extraer(CampoPVm campo)
    {
        Preparar(campo);
        var raiz = (Control)Content!;
        Content = null;
        return raiz;
    }

    // El evento llega con el cuadro de texto como emisor: como la pieza ya no está en el árbol, el campo se toma del propio cuadro.
    protected void AlPerderFoco(object? sender, RoutedEventArgs e)
    {
        if ((sender as StyledElement)?.DataContext is CampoPVm campo) campo.PerderFoco();
    }

    /// <summary>Quita de su panel una caja que este campo nunca va a enseñar.</summary>
    protected static void Podar(Control? sobra)
    {
        if (sobra?.Parent is Panel p) p.Children.Remove(sobra);
    }
}
