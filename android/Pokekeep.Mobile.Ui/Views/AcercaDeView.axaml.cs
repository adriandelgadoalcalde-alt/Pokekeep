// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Views;

public partial class AcercaDeView : UserControl
{
    public AcercaDeView() => InitializeComponent();

    /// <summary>A-07: «Buscar versiones nuevas» abre la página con el lanzador del sistema (en Android, un ACTION_VIEW al navegador).</summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Enlazar();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Enlazar();
    }

    private void Enlazar()
    {
        if (DataContext is AcercaDeViewModel vm && vm.AbrirEnlace is null && TopLevel.GetTopLevel(this)?.Launcher is { } lanzador)
            vm.AbrirEnlace = uri => lanzador.LaunchUriAsync(uri);
    }
}
