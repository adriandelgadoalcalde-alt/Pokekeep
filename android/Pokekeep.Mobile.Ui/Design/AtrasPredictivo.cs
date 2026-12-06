// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Rendering.Composition;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>Lo que se previsualiza al hacer el gesto de atrás: la página o la hoja que se va a cerrar, y si hay algo a lo que volver.</summary>
public interface IObjetivoAtras
{
    /// <summary>El elemento que se encoge con el gesto (la página visible o el panel de la hoja); null si atrás no haría nada dentro de la app (saldría de ella).</summary>
    Visual? ElementoAtras();
    /// <summary>True si lo que se cierra es una hoja inferior: baja en lugar de encogerse.</summary>
    bool EsHoja { get; }
}

/// <summary>
/// Atrás predictivo (1.3.3, propuesta de la noche de fluidez): con la navegación por gestos de Android 14+ (la del S24), mientras el dedo arrastra desde el borde la pantalla actual
/// se encoge y se desplaza hacia ese lado, como en las apps del sistema; al soltar se vuelve atrás y, si el gesto se cancela, vuelve a su sitio. Antes, atrás solo ocurría
/// al soltar, sin anticipo. Todo va en el visual de composición (escala y traslación), sin tocar la maqueta.
/// <para>La plataforma llama a <see cref="Empezar"/>, <see cref="Progreso"/>, <see cref="Cancelar"/> y <see cref="Terminar"/>; la Shell se registra en <see cref="Objetivo"/>.</para>
/// </summary>
public static class AtrasPredictivo
{
    /// <summary>Escala mínima al final del gesto y desplazamiento máximo hacia el borde (dp), los de Material 3 para el atrás predictivo dentro de una app.</summary>
    public const double EscalaMinima = 0.9, DesplazamientoMaximo = 24;

    public static IObjetivoAtras? Objetivo { get; set; }

    private static Visual? _elemento;
    private static bool _hoja, _desdeIzquierda;

    /// <summary>Elemento en vista previa ahora mismo (pruebas).</summary>
    public static Visual? EnCurso => _elemento;

    public static void Empezar(bool desdeIzquierda)
    {
        Restablecer(animado: false);
        if (Movimiento.Reducido || Objetivo?.ElementoAtras() is not { } e) return;
        _elemento = e; _hoja = Objetivo.EsHoja; _desdeIzquierda = desdeIzquierda;
    }

    /// <summary>Escala y desplazamiento para un progreso del gesto entre 0 y 1 (la hoja baja hasta un tercio de su altura).</summary>
    public static (double Escala, Vector Desplazamiento) Pose(double progreso, bool hoja, bool desdeIzquierda, double alto)
    {
        var p = Math.Clamp(progreso, 0, 1);
        if (hoja) return (1, new Vector(0, alto / 3 * p));
        var x = DesplazamientoMaximo * p * (desdeIzquierda ? 1 : -1);
        return (1 - (1 - EscalaMinima) * p, new Vector(x, 0));
    }

    public static void Progreso(double progreso)
    {
        if (_elemento is not { } e || ElementComposition.GetElementVisual(e) is not { } v) return;
        var (escala, d) = Pose(progreso, _hoja, _desdeIzquierda, e.Bounds.Height);
        v.CenterPoint = new Vector3D(e.Bounds.Width / 2, e.Bounds.Height / 2, 0);
        v.Scale = new Vector3D(escala, escala, 1);
        v.Translation = new Vector3D(d.X, d.Y, 0);
    }

    /// <summary>El gesto se cancela: la pantalla vuelve a su sitio.</summary>
    public static void Cancelar() => Restablecer(animado: true);

    /// <summary>El gesto se completa: la plataforma ya ha pedido atrás a la app; lo que se cerró deja su pose (lo nuevo entra con su propia animación).</summary>
    public static void Terminar() => Restablecer(animado: false);

    private static void Restablecer(bool animado)
    {
        if (_elemento is { } e && ElementComposition.GetElementVisual(e) is { } v)
        {
            if (animado && !Movimiento.Reducido)
            {
                var c = v.Compositor;
                var escala = c.CreateVector3DKeyFrameAnimation();
                escala.InsertKeyFrame(1f, new Vector3D(1, 1, 1), new CubicEaseOut());
                escala.Duration = TimeSpan.FromMilliseconds(180);
                var tras = c.CreateVector3DKeyFrameAnimation();
                tras.InsertKeyFrame(1f, default, new CubicEaseOut());
                tras.Duration = TimeSpan.FromMilliseconds(180);
                v.StartAnimation("Scale", escala);
                v.StartAnimation("Translation", tras);
            }
            else { v.Scale = new Vector3D(1, 1, 1); v.Translation = default; }
        }
        _elemento = null;
    }
}
