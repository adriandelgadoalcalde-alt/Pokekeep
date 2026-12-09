// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls.Primitives;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Views;

/// <summary>El cuerpo de un campo que es el visor de una zona del Safari (<see cref="Design.VisorZona"/>): el control, «Ampliar» y la línea con la casilla que se acaba de pulsar.</summary>
public partial class CampoVisorView : CampoBaseView
{
    public CampoVisorView()
    {
        InitializeComponent();
        Zona.CasillaDicha += texto => Estado.Text = texto;
        AutomationProperties.SetLiveSetting(Estado, AutomationLiveSetting.Polite);
        AmpliarVisor.PropertyChanged += (_, e) => { if (e.Property == ToggleButton.IsCheckedProperty) Ampliar(); };
        Zona.DataContextChanged += (_, _) => Zona.Vm = (Zona.DataContext as CampoPVm)?.Visor;
    }

    protected override void Preparar(CampoPVm campo) => Zona.Vm = campo.Visor;

    private void Ampliar()
    {
        var ampliar = AmpliarVisor.IsChecked == true;
        Zona.MaxCasilla = ampliar ? 28 : 20;
        Zona.Width = ampliar ? 32 * 28 : double.NaN;
        Desplazar.MaxHeight = ampliar ? 360 : double.PositiveInfinity;
        Desplazar.HorizontalScrollBarVisibility = ampliar ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
        Desplazar.VerticalScrollBarVisibility = ampliar ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
    }
}
