// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Pokekeep.Mobile.Ui.Design;

namespace Pokekeep.Mobile;

/// <summary>
/// Pide a Android la frecuencia de refresco del ajuste «Frecuencia de refresco» (1.3.3). Avalonia pinta en un SurfaceView y no vota ninguna frecuencia; sin voto, en móviles
/// con pantalla de 120 Hz (Samsung en modo «Adaptable») el sistema puede dejar la app a 60 Hz. Se pide de dos formas, como recomienda Android:
/// <list type="bullet">
/// <item><c>Surface.setFrameRate</c> (API 30+) sobre la superficie donde pinta Avalonia: la frecuencia más alta del panel mientras se dibuja; en reposo la superficie
/// no manda fotogramas y el sistema puede bajar (LTPO).</item>
/// <item><c>WindowManager.LayoutParams.preferredDisplayModeId</c>: con «Máxima», el modo de más hercios siempre; con «Ahorro», el de 60; con «Automática», ninguno.
/// Antes de Android 11 es la única forma, así que allí «Automática» también fija el de más hercios.</item>
/// </list>
/// Avalonia ya sigue al Choreographer (su temporizador late con el vsync del panel): con el panel a 120 Hz las animaciones van a 120 sin tocar nada más.
/// </summary>
internal sealed class RefrescoAndroid : Java.Lang.Object, ISurfaceHolderCallback
{
    private const string Etiqueta = "POKEKEEP-REFRESCO";
    private readonly Activity _actividad;
    private SurfaceView? _superficie;

    private readonly Action _alCambiar;

    public RefrescoAndroid(Activity actividad)
    {
        _actividad = actividad;
        _alCambiar = () => _actividad.RunOnUiThread(Aplicar);
        Refresco.Cambiado += _alCambiar;
    }

    /// <summary>Al destruir la actividad: deja de escuchar el ajuste (el evento es estático y retendría la actividad vieja).</summary>
    public void Soltar()
    {
        Refresco.Cambiado -= _alCambiar;
        _superficie?.Holder?.RemoveCallback(this);
        _superficie = null;
    }

    /// <summary>Lee los modos del panel, busca la superficie de Avalonia y pide la frecuencia del modo elegido. Se llama al crear la ventana, al volver a primer plano y al cambiar el ajuste.</summary>
    public void Aplicar()
    {
        try
        {
            var ventana = _actividad.Window;
            var pantalla = Build.VERSION.SdkInt >= BuildVersionCodes.R ? _actividad.Display : ventana?.WindowManager?.DefaultDisplay;
            if (ventana is null || pantalla is null) return;
            var actual = pantalla.GetMode();
            var modos = (pantalla.GetSupportedModes() ?? []).Select(m => (m.ModeId, m.PhysicalWidth, m.PhysicalHeight, m.RefreshRate)).ToList();
            if (actual is null || modos.Count == 0) return;
            var maxima = Refresco.Maxima(modos, actual.PhysicalWidth, actual.PhysicalHeight);
            Refresco.FrecuenciaMaxima = maxima;
            Refresco.FrecuenciaActual = pantalla.RefreshRate;
            var modo = Refresco.Modo;
            var sinSetFrameRate = Build.VERSION.SdkInt < BuildVersionCodes.R;
            var preferido = Refresco.ModoPreferido(sinSetFrameRate && modo == ModoRefresco.Automatico ? ModoRefresco.Maxima : modo, modos, actual.PhysicalWidth, actual.PhysicalHeight);
            var atributos = ventana.Attributes;
            if (atributos is not null && atributos.PreferredDisplayModeId != preferido)
            {
                atributos.PreferredDisplayModeId = preferido;
                ventana.Attributes = atributos;
            }
            PedirALaSuperficie(Refresco.FrecuenciaPedida(modo, maxima));
            Log.Info(Etiqueta, $"modo {modo}: panel hasta {maxima:0.#} Hz, ahora {pantalla.RefreshRate:0.#} Hz, modo preferido {preferido}, superficie {(_superficie is null ? "no encontrada" : "encontrada")}");
        }
        catch (Exception ex) when (ex is Java.Lang.Exception or InvalidOperationException or ObjectDisposedException)
        {
            Log.Warn(Etiqueta, "no se pudo pedir la frecuencia: " + ex.GetType().Name);   // la frecuencia nunca debe romper la app
        }
    }

    private void PedirALaSuperficie(float hz)
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.R) return;
        var vista = BuscarSuperficie(_actividad.Window?.DecorView);
        if (vista is null) return;
        if (!ReferenceEquals(vista, _superficie))
        {
            _superficie?.Holder?.RemoveCallback(this);
            _superficie = vista;
            vista.Holder?.AddCallback(this);   // al recrearse la superficie (volver de segundo plano) se pide otra vez
        }
        var superficie = vista.Holder?.Surface;
        if (superficie is null || !superficie.IsValid) return;
        if (hz <= 0)
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.UpsideDownCake) superficie.ClearFrameRate();
            return;
        }
        // FRAME_RATE_COMPATIBILITY_DEFAULT (0): contenido de interfaz; CHANGE_FRAME_RATE_ONLY_IF_SEAMLESS (0): nunca un cambio de modo con parpadeo.
        if (Build.VERSION.SdkInt >= BuildVersionCodes.S) superficie.SetFrameRate(hz, 0, 0);
        else superficie.SetFrameRate(hz, 0);
    }

    private static SurfaceView? BuscarSuperficie(View? vista)
    {
        if (vista is SurfaceView s) return s;
        if (vista is ViewGroup grupo)
            for (var i = 0; i < grupo.ChildCount; i++)
                if (BuscarSuperficie(grupo.GetChildAt(i)) is { } hallada) return hallada;
        return null;
    }

    public void SurfaceCreated(ISurfaceHolder holder) => _actividad.RunOnUiThread(Aplicar);
    public void SurfaceChanged(ISurfaceHolder holder, [GeneratedEnum] Android.Graphics.Format format, int width, int height) { }
    public void SurfaceDestroyed(ISurfaceHolder holder) { }
}
