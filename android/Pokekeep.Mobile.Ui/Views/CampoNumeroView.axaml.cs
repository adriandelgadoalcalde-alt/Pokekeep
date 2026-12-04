// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia.Controls;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Views;

public partial class CampoNumeroView : CampoBaseView
{
    public CampoNumeroView() { InitializeComponent(); }

    // Solo se queda la caja que el campo usa (la otra nunca se vería): una caja de texto menos que construir y medir por campo.
    protected override void Preparar(CampoPVm c) => Podar(c.EsEnteroSinSigno ? CajaLibre : CajaEntera);
}
