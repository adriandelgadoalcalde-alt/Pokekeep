// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia.Controls;

namespace Pokekeep.Mobile.Ui.Views;

public partial class BancoView : UserControl
{
    public BancoView()
    {
        InitializeComponent();
        // «Más acciones» crece dentro de la barra fija de abajo. Con un tope fijo de 320 dp, en apaisado (360 dp de pantalla) la barra era más alta que la vista y se montaba sobre la navegación
        // (x38-banco-caja-acciones): el tope es ahora el 40 % del alto de la vista, entre 96 y 320 dp, y lo que no cabe se desplaza dentro del panel.
        SizeChanged += (_, e) => MasAccionesBanco.MaxHeight = Math.Clamp(e.NewSize.Height * 0.4, 96, 320);
    }
}
