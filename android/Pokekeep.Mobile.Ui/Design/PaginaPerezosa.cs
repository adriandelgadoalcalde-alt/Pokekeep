// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Una página de la Shell que se crea la primera vez que se enseña (auditoría O-04, dic-2026). Montar la Shell costaba unos 870 ms en el PC sin pantalla porque se creaban
/// todas las páginas (Mochila, Partida, Librería, Registros…) aunque solo se viera una; cada una ya pagaba su primera visita aparte. Con esto la Shell monta solo la página
/// visible, y las demás nacen al visitarlas y se quedan montadas (volver a ellas cuesta lo mismo que antes).
/// <para>Uso: <c>&lt;d:PaginaPerezosa Activa="{Binding MostrarMochila}"&gt;&lt;d:PaginaPerezosa.Plantilla&gt;&lt;Template&gt;&lt;v:MochilaView … /&gt;&lt;/Template&gt;&lt;/d:PaginaPerezosa.Plantilla&gt;&lt;/d:PaginaPerezosa&gt;</c>.</para>
/// </summary>
public sealed class PaginaPerezosa : Decorator
{
    public static readonly StyledProperty<bool> ActivaProperty = AvaloniaProperty.Register<PaginaPerezosa, bool>(nameof(Activa));
    public static readonly StyledProperty<ITemplate<Control?>?> PlantillaProperty = AvaloniaProperty.Register<PaginaPerezosa, ITemplate<Control?>?>(nameof(Plantilla));

    /// <summary>Si la página está a la vista. La primera vez que pasa a cierto se crea su contenido.</summary>
    public bool Activa { get => GetValue(ActivaProperty); set => SetValue(ActivaProperty, value); }

    public ITemplate<Control?>? Plantilla { get => GetValue(PlantillaProperty); set => SetValue(PlantillaProperty, value); }

    /// <summary>Si el contenido ya se creó (diagnóstico y pruebas).</summary>
    public bool Montada => Child is not null;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ActivaProperty || change.Property == PlantillaProperty) Montar();
    }

    /// <summary>Crea el contenido si toca (también se puede pedir antes de tiempo, p. ej. para precalentar).</summary>
    public void Montar(bool aunqueNoEsteActiva = false)
    {
        if (Child is not null || Plantilla is null || !(Activa || aunqueNoEsteActiva)) return;
        Child = Plantilla.Build();
    }
}
