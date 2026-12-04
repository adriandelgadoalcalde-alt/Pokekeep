// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia.Controls;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Views;

public partial class CampoTextoView : CampoBaseView
{
    public CampoTextoView() { InitializeComponent(); }

    protected override void Preparar(CampoPVm c) => Podar(c.EsTextoVarias ? CajaLinea : CajaVarias);
}
