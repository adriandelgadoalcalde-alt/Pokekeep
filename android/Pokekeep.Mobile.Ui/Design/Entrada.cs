// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Rendering.Composition;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>Qué entrada hace un elemento al aparecer.</summary>
public enum TipoEntrada
{
    Ninguna, Pagina, Hoja, Velo, Aviso, Plegable,
    /// <summary>El panel de la hoja inferior: lo que cambia de visible es él, pero lo que entra son su velo (<see cref="Velo"/>) y su panel (<see cref="Hoja"/>).</summary>
    ContenedorHoja,
}

/// <summary>
/// Animaciones de entrada en el hilo de composición (1.3.3). Hasta la 1.3.2 las páginas, la hoja inferior, los avisos y los plegables entraban animando <c>Margin</c>
/// desde un estilo: cada fotograma cambiaba el margen, eso invalidaba la medida y Avalonia recolocaba la página entera (cajas con sus 30 sprites, el editor con sus
/// pestañas) en el hilo de la interfaz, 24 veces por animación a 120 Hz, justo cuando ese hilo estaba ocupado montando lo que acababa de aparecer. Ahora la entrada
/// mueve la <c>Translation</c> y la <c>Opacity</c> del visual de composición: no toca la maqueta (cero pasadas de medida) y la anima el hilo de render al ritmo del
/// panel, aunque el de la interfaz esté ocupado.
/// <para>Se activa poniendo <see cref="TipoProperty"/> (desde los estilos de <c>Tema.axaml</c>, bajo <c>.composicion</c>). Con «reducir movimiento» no hay ninguna.</para>
/// </summary>
public sealed class Entrada : AvaloniaObject
{
    private Entrada() { }

    public static readonly AttachedProperty<TipoEntrada> TipoProperty = AvaloniaProperty.RegisterAttached<Entrada, Visual, TipoEntrada>("Tipo");

    public static TipoEntrada GetTipo(Visual v) => v.GetValue(TipoProperty);
    public static void SetTipo(Visual v, TipoEntrada valor) => v.SetValue(TipoProperty, valor);

    /// <summary>Curva de las entradas: deceleración marcada (la «emphasized decelerate» de Material 3), rápida al principio y suave al llegar.</summary>
    public static readonly Easing Curva = new SplineEasing(0.05, 0.7, 0.1, 1.0);

    /// <summary>Solo pruebas: avisa de cada entrada que arranca (elemento, tipo, desplazamiento inicial en dp y duración).</summary>
    public static event Action<Visual, TipoEntrada, Vector, TimeSpan>? Iniciada;

    static Entrada()
    {
        TipoProperty.Changed.AddClassHandler<Visual>((v, e) =>
        {
            v.PropertyChanged -= AlCambiar;
            if (e.NewValue is TipoEntrada t && t != TipoEntrada.Ninguna) v.PropertyChanged += AlCambiar;
        });
    }

    private static void AlCambiar(object? emisor, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != Visual.IsVisibleProperty || e.NewValue is not true || emisor is not Visual v) return;
        Animar(v, GetTipo(v));
    }

    /// <summary>Desplazamiento inicial (dp) y duración de cada tipo. La hoja sube desde su altura (al menos 320 dp): sale de debajo del borde, como una hoja de verdad.</summary>
    public static (Vector Desde, float OpacidadDesde, TimeSpan Duracion) Parametros(TipoEntrada tipo, double alto) => tipo switch
    {
        TipoEntrada.Pagina => (new Vector(0, 12), 0f, TimeSpan.FromMilliseconds(220)),
        TipoEntrada.Hoja => (new Vector(0, Math.Max(alto, 320)), 1f, TimeSpan.FromMilliseconds(320)),
        TipoEntrada.Velo => (default, 0f, TimeSpan.FromMilliseconds(200)),
        TipoEntrada.Aviso => (new Vector(0, -16), 0f, TimeSpan.FromMilliseconds(240)),
        TipoEntrada.Plegable => (new Vector(0, -8), 0f, TimeSpan.FromMilliseconds(200)),
        _ => (default, 1f, TimeSpan.Zero),
    };

    public static void Animar(Visual v, TipoEntrada tipo)
    {
        if (tipo == TipoEntrada.Ninguna || Movimiento.Reducido) return;
        if (tipo == TipoEntrada.ContenedorHoja)
        {
            foreach (var hijo in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(v).ToList())
                if (GetTipo(hijo) is TipoEntrada.Velo or TipoEntrada.Hoja) Animar(hijo, GetTipo(hijo));
            return;
        }
        var (desde, opacidad, duracion) = Parametros(tipo, v.Bounds.Height);
        Iniciada?.Invoke(v, tipo, desde, duracion);
        if (ElementComposition.GetElementVisual(v) is not { } visual) return;
        var c = visual.Compositor;
        if (opacidad < 1f)
        {
            var o = c.CreateScalarKeyFrameAnimation();
            o.InsertKeyFrame(0f, opacidad);
            o.InsertKeyFrame(1f, 1f, Curva);
            o.Duration = duracion;
            visual.StartAnimation("Opacity", o);
        }
        if (desde != default)
        {
            var t = c.CreateVector3DKeyFrameAnimation();
            t.InsertKeyFrame(0f, new Vector3D(desde.X, desde.Y, 0));
            t.InsertKeyFrame(1f, default, Curva);
            t.Duration = duracion;
            visual.StartAnimation("Translation", t);
        }
    }
}
