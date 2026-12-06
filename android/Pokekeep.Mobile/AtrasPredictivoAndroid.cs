// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AndroidX.Activity;
using Pokekeep.Mobile.Ui.Design;

namespace Pokekeep.Mobile;

/// <summary>
/// Puente del atrás predictivo de Android 14+ (1.3.3): recibe el gesto mientras el dedo arrastra (inicio, progreso, cancelación) y se lo pasa a <see cref="AtrasPredictivo"/>, que mueve
/// la pantalla. Se registra después del de Avalonia, así que lo recibe primero; al completarse el gesto se aparta y reenvía la pulsación al de Avalonia, que hace el atrás de siempre
/// (cerrar la hoja, volver a las cajas o salir de la app). Necesita <c>android:enableOnBackInvokedCallback="true"</c> en el manifiesto: sin él, Android no manda el progreso.
/// </summary>
internal sealed class AtrasPredictivoAndroid(ComponentActivity actividad) : OnBackPressedCallback(true)
{
    public override void HandleOnBackStarted(BackEventCompat e) => AtrasPredictivo.Empezar(desdeIzquierda: e.SwipeEdge == 0);   // 0 = BackEventCompat.EDGE_LEFT

    public override void HandleOnBackProgressed(BackEventCompat e) => AtrasPredictivo.Progreso(e.Progress);

    public override void HandleOnBackCancelled() => AtrasPredictivo.Cancelar();

    public override void HandleOnBackPressed()
    {
        AtrasPredictivo.Terminar();
        Enabled = false;
        try { actividad.OnBackPressedDispatcher.OnBackPressed(); }
        finally { Enabled = true; }
    }
}
