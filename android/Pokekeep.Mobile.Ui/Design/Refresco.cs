// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Frecuencia de refresco de la pantalla (1.3.3, Ajustes › Pantalla). Avalonia pinta en un SurfaceView y no pide ninguna frecuencia: en móviles con pantalla de 120 Hz
/// (el S24 de Adrian) el sistema puede dejarla a 60 Hz aunque el panel dé más. La plataforma lee aquí el modo elegido y se lo pide a Android.
/// </summary>
public enum ModoRefresco
{
    /// <summary>La frecuencia más alta del panel mientras algo se mueve; en reposo el sistema puede bajarla (pantallas LTPO) para ahorrar batería.</summary>
    Automatico,
    /// <summary>La frecuencia más alta del panel siempre, también en reposo.</summary>
    Maxima,
    /// <summary>60 Hz: menos consumo.</summary>
    Ahorro,
}

/// <summary>Estado compartido entre el ajuste y la plataforma: el modo elegido y la frecuencia máxima que la plataforma ha encontrado en el panel (0 = desconocida, como en el PC).</summary>
public static class Refresco
{
    public static ModoRefresco Modo { get; private set; } = ModoRefresco.Automatico;

    /// <summary>La frecuencia más alta que admite el panel, en Hz, con la resolución actual. La escribe la plataforma al arrancar.</summary>
    public static float FrecuenciaMaxima { get; set; }

    /// <summary>La frecuencia a la que va el panel ahora mismo, en Hz (0 = desconocida).</summary>
    public static float FrecuenciaActual { get; set; }

    /// <summary>Se dispara al cambiar el modo; la plataforma lo aplica al momento.</summary>
    public static event Action? Cambiado;

    public static void Poner(ModoRefresco modo)
    {
        if (modo == Modo) return;
        Modo = modo;
        Cambiado?.Invoke();
    }

    /// <summary>La frecuencia que se pide para el modo dado, con la máxima del panel. Ahorro pide 60; sin dato del panel, 0 (no pedir nada).</summary>
    public static float FrecuenciaPedida(ModoRefresco modo, float maximaDelPanel) => modo switch
    {
        ModoRefresco.Ahorro => maximaDelPanel > 0 ? MathF.Min(60f, maximaDelPanel) : 60f,
        _ => maximaDelPanel > 0 ? maximaDelPanel : 0f,
    };

    /// <summary>
    /// Elige el modo de pantalla que se fija como preferido en la ventana: con Máxima, el de más Hz; con Ahorro, el más cercano a 60 Hz; con Automático ninguno (0), para que
    /// el sistema pueda bajar en reposo y decida con lo que pide la superficie. Solo cuentan los modos con la misma resolución que el actual: cambiar de resolución
    /// reiniciaría la superficie.
    /// </summary>
    public static int ModoPreferido(ModoRefresco modo, IReadOnlyList<(int Id, int Ancho, int Alto, float Hz)> modos, int anchoActual, int altoActual)
    {
        var mismos = modos.Where(m => m.Ancho == anchoActual && m.Alto == altoActual).ToList();
        if (mismos.Count == 0) return 0;
        return modo switch
        {
            ModoRefresco.Maxima => mismos.MaxBy(m => m.Hz).Id,
            ModoRefresco.Ahorro => mismos.MinBy(m => MathF.Abs(m.Hz - 60f)).Id,
            _ => 0,
        };
    }

    /// <summary>La frecuencia más alta de los modos con la resolución actual (0 si no hay ninguno).</summary>
    public static float Maxima(IReadOnlyList<(int Id, int Ancho, int Alto, float Hz)> modos, int anchoActual, int altoActual)
    {
        var mismos = modos.Where(m => m.Ancho == anchoActual && m.Alto == altoActual).ToList();
        return mismos.Count == 0 ? 0f : mismos.Max(m => m.Hz);
    }
}
