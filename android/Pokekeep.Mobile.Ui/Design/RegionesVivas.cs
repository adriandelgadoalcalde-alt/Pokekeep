// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Auditoría A-04 (TalkBack en el emulador, 7-dic-2026): Avalonia 12.1.3 en Android no traslada <c>AutomationProperties.LiveSetting</c> al lector (no hay
/// ni una referencia en Avalonia.Android), así que ninguna de las ~100 regiones vivas de la app se anunciaba: «Guardado y comprobado…» se pintaba y
/// TalkBack no decía nada. Aquí, cuando cambia un texto dentro de una región viva (o la región aparece), se junta su texto visible y se entrega a
/// <see cref="Anunciar"/>, que la cabecera de Android conecta a <c>View.AnnounceForAccessibility</c>. Una vez por región y vuelta del bucle; nada en
/// el primer momento tras entrar la región en pantalla (abrir una página no debe leer sus resúmenes) ni dos veces seguidas el mismo texto.
/// </summary>
public static class RegionesVivas
{
    /// <summary>La pone la plataforma. Null (escritorio de pruebas, sin lector): no se hace nada.</summary>
    public static Action<string>? Anunciar { get; set; }

    /// <summary>Tiempo tras entrar en pantalla durante el que los cambios de una región no se anuncian (es su carga, no una novedad).</summary>
    public static TimeSpan Gracia { get; set; } = TimeSpan.FromMilliseconds(700);

    internal static Func<DateTime> Reloj { get; set; } = () => DateTime.UtcNow;

    private static bool _registrado;
    private static readonly HashSet<Control> Pendientes = [];
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, Estado> Estados = new();

    private sealed class Estado { public DateTime Entrada; public string? Ultimo; public DateTime CuandoUltimo; }

    public static void Registrar()
    {
        if (_registrado) return;
        _registrado = true;
        AutomationProperties.LiveSettingProperty.Changed.AddClassHandler<Control>((c, e) =>
        {
            c.AttachedToVisualTree -= AlEntrar;
            if (e.NewValue is AutomationLiveSetting v && v != AutomationLiveSetting.Off)
            {
                c.AttachedToVisualTree += AlEntrar;
                if (c.IsAttachedToVisualTree()) Estados.AddOrUpdate(c, new Estado { Entrada = Reloj() });
            }
        });
        TextBlock.TextProperty.Changed.AddClassHandler<TextBlock>((t, _) => Cambio(t));
        Visual.IsVisibleProperty.Changed.AddClassHandler<Control>((c, e) => { if (e.NewValue is true) Cambio(c); });
    }

    private static void AlEntrar(object? s, VisualTreeAttachmentEventArgs e)
    {
        if (s is Control c) Estados.AddOrUpdate(c, new Estado { Entrada = Reloj() });
    }

    private static void Cambio(Control c)
    {
        if (Anunciar is null || !c.IsAttachedToVisualTree()) return;
        if (Region(c) is not { } region) return;
        if (!Estados.TryGetValue(region, out var estado) || Reloj() - estado.Entrada < Gracia) return;
        // Sin bandera de «ya programado»: si un trabajo se perdiera (cambio de dispatcher), la bandera se quedaría puesta y no se anunciaría nada más.
        // Varias emisiones seguidas no repiten: la primera vacía Pendientes.
        if (Pendientes.Add(region)) Dispatcher.UIThread.Post(Emitir, DispatcherPriority.Background);
    }

    /// <summary>La región viva que contiene al control (él mismo o el antecesor más cercano con LiveSetting distinto de Off).</summary>
    internal static Control? Region(Control c)
    {
        for (Visual? v = c; v is not null; v = v.GetVisualParent())
            if (v is Control k && AutomationProperties.GetLiveSetting(k) != AutomationLiveSetting.Off) return k;
        return null;
    }

    /// <summary>Lo que se dice de una región: sus textos visibles, en orden, sin los de dentro de botones (son acciones, no el mensaje).</summary>
    public static string Texto(Control region)
    {
        IEnumerable<TextBlock> candidatos = region is TextBlock propio ? [propio] : region.GetVisualDescendants().OfType<TextBlock>();
        var textos = candidatos
            .Where(t => t.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(t.Text) && !t.GetVisualAncestors().TakeWhile(a => a != region).Any(a => a is Button))
            .Select(t => t.Text!.Trim());
        return string.Join(". ", textos.Distinct());
    }

    private static void Emitir()
    {
        var regiones = Pendientes.ToArray();
        Pendientes.Clear();
        foreach (var region in regiones)
        {
            if (!region.IsEffectivelyVisible || !Estados.TryGetValue(region, out var estado)) continue;
            var texto = Texto(region);
            if (texto.Length == 0) continue;
            var ahora = Reloj();
            if (texto == estado.Ultimo && ahora - estado.CuandoUltimo < TimeSpan.FromSeconds(2)) continue;
            estado.Ultimo = texto; estado.CuandoUltimo = ahora;
            Anunciar?.Invoke(texto);
        }
    }
}
