// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Auditoría A-04 (TalkBack en el emulador, 7-dic-2026): lo que el lector de pantalla dice de cada botón.
/// <para>1) Avalonia 12.1.3 en Android (<c>AvaloniaAccessHelper.OnPopulateNodeForVirtualView</c>) pone el nombre en <c>Text</c> y la
/// <c>AutomationProperties.HelpText</c> en <c>ContentDescription</c>, y TalkBack lee <c>ContentDescription</c> EN LUGAR de <c>Text</c>: «Abrir desde un
/// emulador» decía solo «Qué archivo buscar en Eden…». <see cref="Repartir"/> pone el nombre en la descripción y pasa la ayuda a la pista (<c>HintText</c>), que
/// TalkBack lee después del nombre; lo aplica Pokekeep.Mobile/AccesibilidadAndroid.cs.</para>
/// <para>2) Cada texto de dentro de un botón era una parada propia del lector (dos pasos por botón). <see cref="BotonProperty"/> (puesto por estilo en
/// Tema.axaml a todo texto dentro de un botón) lo quita del árbol de accesibilidad SOLO si el nombre o la ayuda del botón ya lo dicen, palabra por palabra
/// (<see cref="Cubre"/>, el criterio WCAG 2.5.3); si no, el texto conserva su parada y no se pierde nada.</para>
/// </summary>
public static class LecturaAccesible
{
    public readonly record struct Reparto(string? Texto, string? Descripcion, string? Pista, bool Cambiado);

    /// <summary>La descripción pasa a ser el propio nombre: TalkBack lee la descripción y, si no la hay, el texto MÁS el de los hijos sin parada propia
    /// (medido: «Pokémon, Pokémon» en las pestañas). La ayuda va a la pista, que TalkBack dice después.</summary>
    public static Reparto Repartir(string? texto, string? descripcion, string? pista, bool editable = false, string? nombreCampo = null)
    {
        // Campo editable: Avalonia pone el VALOR en el texto, la ayuda en la descripción y el nombre se pierde; TalkBack decía la ayuda en lugar
        // del valor (medido: la cantidad 505 se oía «Máx. 999») y un buscador vacío solo «Contenido desplazable». La descripción se vacía y el
        // nombre (que el llamador saca del peer) y la ayuda van a la pista: TalkBack dice el valor y después la pista, o solo la pista si está vacío.
        if (editable)
        {
            var partes = new List<string>();
            if (!string.IsNullOrWhiteSpace(nombreCampo) && (string.IsNullOrWhiteSpace(descripcion) || !descripcion.Contains(nombreCampo.Trim(), StringComparison.OrdinalIgnoreCase))) partes.Add(nombreCampo.Trim());
            if (!string.IsNullOrWhiteSpace(descripcion)) partes.Add(descripcion.Trim());
            if (!string.IsNullOrWhiteSpace(pista) && !partes.Any(p => p.Contains(pista.Trim(), StringComparison.Ordinal))) partes.Add(pista.Trim());
            if (partes.Count == 0) return new(texto, descripcion, pista, false);
            var pistaCampo = string.Join(". ", partes);
            return new(texto, null, pistaCampo, descripcion is not null || pistaCampo != pista);
        }
        if (string.IsNullOrWhiteSpace(texto)) return new(texto, descripcion, pista, false);
        var ayuda = string.IsNullOrWhiteSpace(descripcion) || string.Equals(descripcion.Trim(), texto.Trim(), StringComparison.Ordinal) ? null : descripcion;
        var nuevaPista = string.IsNullOrWhiteSpace(pista) ? ayuda : string.IsNullOrWhiteSpace(ayuda) || pista.Contains(ayuda, StringComparison.Ordinal) ? pista : ayuda + ". " + pista;
        return new(texto, texto, nuevaPista, descripcion != texto || nuevaPista != pista);
    }

    /// <summary>Clase de Android que TalkBack reconoce para el tipo de control de Avalonia (que manda «TextBox», «Button»…, que TalkBack no
    /// conoce): con ella dice el papel («botón», «cuadro de edición») y, en un campo, el valor o la pista sin añadir el texto de los hijos
    /// (medido: el buscador vacío decía «Contenido desplazable»). Null si no hay equivalente claro.</summary>
    public static string? ClaseAndroid(string? claseAvalonia, bool editable) => editable ? "android.widget.EditText" : claseAvalonia switch
    {
        "Button" or "RepeatButton" or "SplitButton" or "DropDownButton" => "android.widget.Button",   // el tipo del peer, o la clase si no hay peer
        _ => null,
    };

    /// <summary>Palabras con contenido, en minúsculas y sin tildes: las de 3 letras o más y los números.</summary>
    public static HashSet<string> Palabras(string? s)
    {
        var sinTildes = new string((s ?? "").Normalize(NormalizationForm.FormD).Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant();
        return Regex.Matches(sinTildes, @"\p{L}+|\d+").Select(m => m.Value).Where(p => char.IsDigit(p[0]) || p.Length >= 3).ToHashSet();
    }

    private static HashSet<string> Tokens(string? s) =>
        Regex.Matches(new string((s ?? "").Normalize(NormalizationForm.FormD).Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant(), @"\p{L}+|\d+").Select(m => m.Value).ToHashSet();

    private static readonly HashSet<string> EstadosInterruptor = new(StringComparer.OrdinalIgnoreCase) { "Sí", "No", "Yes", "On", "Off", "Sí / No", "Yes / No" };

    /// <summary>Palabras del texto visible que el lector NO diría con ese nombre y esa ayuda. Una abreviatura vale si empieza una palabra oída («Máx.»
    /// por «máximo»); los números, enteros. El «Sí»/«No» de un interruptor es su estado, que el lector ya anuncia.</summary>
    public static IReadOnlyList<string> Faltan(string? visible, string? nombre, string? ayuda, bool interruptor)
    {
        if (interruptor && visible is not null && EstadosInterruptor.Contains(visible.Trim())) return [];
        var oido = Tokens(nombre + " " + ayuda);   // lo oído, con todas sus palabras: «MT y MO, bolsillo…» dice «MT» y «MO»
        var vistas = Palabras(visible);
        if (vistas.Count == 0) vistas = Tokens(visible);   // «Sí», «No», «MT y MO»: si solo hay palabras cortas, cuentan
        return vistas.Where(p => !oido.Contains(p) && (char.IsDigit(p[0]) || !oido.Any(o => o.StartsWith(p, StringComparison.Ordinal)))).ToArray();
    }

    public static bool Cubre(string? visible, string? nombre, string? ayuda, bool interruptor) => Faltan(visible, nombre, ayuda, interruptor).Count == 0;

    /// <summary>Puesto por estilo a los textos de dentro de un botón: el texto se oye con el botón (Raw) solo si el nombre del botón ya lo dice.</summary>
    public static readonly AttachedProperty<bool> BotonProperty = AvaloniaProperty.RegisterAttached<TextBlock, bool>("Boton", typeof(LecturaAccesible));
    public static bool GetBoton(TextBlock t) => t.GetValue(BotonProperty);
    public static void SetBoton(TextBlock t, bool v) => t.SetValue(BotonProperty, v);

    static LecturaAccesible()
    {
        BotonProperty.Changed.AddClassHandler<TextBlock>((t, e) =>
        {
            if (e.NewValue is true) { t.AttachedToVisualTree += AlEntrar; t.DetachedFromVisualTree += AlSalir; t.PropertyChanged += AlCambiarTexto; if (t.IsAttachedToVisualTree()) Enganchar(t); }
            else { t.AttachedToVisualTree -= AlEntrar; t.DetachedFromVisualTree -= AlSalir; t.PropertyChanged -= AlCambiarTexto; Soltar(t); t.ClearValue(AutomationProperties.AccessibilityViewProperty); }
        });
    }

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TextBlock, Button> Botones = new();

    private static void AlEntrar(object? s, VisualTreeAttachmentEventArgs e) { if (s is TextBlock t) Enganchar(t); }
    private static void AlSalir(object? s, VisualTreeAttachmentEventArgs e) { if (s is TextBlock t) Soltar(t); }
    private static void AlCambiarTexto(object? s, AvaloniaPropertyChangedEventArgs e) { if (s is TextBlock t && e.Property == TextBlock.TextProperty) Programar(t); }

    private static void Enganchar(TextBlock t)
    {
        Soltar(t);
        if (t.FindAncestorOfType<Button>() is not { } b) return;
        Botones.AddOrUpdate(t, b);
        b.PropertyChanged += AlCambiarBoton;
        Programar(t);
    }

    private static void Soltar(TextBlock t)
    {
        if (Botones.TryGetValue(t, out var b)) { b.PropertyChanged -= AlCambiarBoton; Botones.Remove(t); }
    }

    private static void AlCambiarBoton(object? s, AvaloniaPropertyChangedEventArgs e)
    {
        if (s is not Button b || (e.Property != AutomationProperties.NameProperty && e.Property != AutomationProperties.HelpTextProperty && e.Property != ContentControl.ContentProperty)) return;
        foreach (var t in b.GetVisualDescendants().OfType<TextBlock>()) if (GetBoton(t)) Programar(t);
    }

    // Los enlaces del nombre se resuelven después de entrar en el árbol: se decide en la siguiente vuelta del bucle de la interfaz, y también ya,
    // para que la primera lectura no espere.
    private static void Programar(TextBlock t)
    {
        Evaluar(t);
        Dispatcher.UIThread.Post(() => Evaluar(t), DispatcherPriority.Background);
    }

    public static void Evaluar(TextBlock t)
    {
        if (!GetBoton(t) || !Botones.TryGetValue(t, out var b)) return;
        var peer = ControlAutomationPeer.CreatePeerForElement(b);
        var cubre = string.IsNullOrWhiteSpace(t.Text) || !t.Text.Any(char.IsLetterOrDigit) || Cubre(t.Text, peer?.GetName(), peer?.GetHelpText(), b is ToggleButton);
        AutomationProperties.SetAccessibilityView(t, cubre ? AccessibilityView.Raw : AccessibilityView.Content);
    }
}
