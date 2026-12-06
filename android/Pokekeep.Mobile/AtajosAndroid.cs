// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Android.Content;
using Android.Content.PM;
using Android.Graphics.Drawables;
using Pokekeep.Mobile.Ui.Abrir;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile;

/// <summary>
/// Publica los atajos del icono (<see cref="AtajosApp"/>) como atajos dinámicos del lanzador, con los textos del idioma de la interfaz (se vuelven a publicar al cambiarlo). Cada uno abre
/// esta actividad con la acción <see cref="Accion"/> y el id en el extra <see cref="Extra"/>; <c>MainActivity</c> lo deja en el buzón de la Shell.
/// </summary>
internal static class AtajosAndroid
{
    public const string Accion = "com.incredibad.pokekeep.ATAJO", Extra = "atajo";

    public static void Publicar(Activity actividad)
    {
        try
        {
            if (actividad.GetSystemService(Java.Lang.Class.FromType(typeof(ShortcutManager))) is not ShortcutManager gestor) return;
            var atajos = AtajosApp.Lista().Select(a =>
            {
                var intent = new Intent(Accion, null, actividad, actividad.GetType()).PutExtra(Extra, a.Id).AddFlags(ActivityFlags.ClearTop);
                var icono = actividad.Resources!.GetIdentifier(a.Icono, "drawable", actividad.PackageName);
                var b = new ShortcutInfo.Builder(actividad, a.Id).SetShortLabel(a.Corto).SetLongLabel(a.Largo).SetIntent(intent);
                if (icono != 0) b.SetIcon(Icon.CreateWithResource(actividad, icono));
                return b.Build();
            }).ToList();
            gestor.SetDynamicShortcuts(atajos);
            global::Android.Util.Log.Info("POKEKEEP-ATAJOS", $"publicados {atajos.Count} atajos en {IdiomaInterfaz.Actual.Codigo}");
        }
        catch (Exception ex) { global::Android.Util.Log.Warn("POKEKEEP-ATAJOS", "no se pudieron publicar: " + ex.Message); }
    }

    /// <summary>True si el Intent era un atajo (y ya está en el buzón).</summary>
    public static bool Recibir(Intent? intent)
    {
        if (intent?.Action != Accion || intent.GetStringExtra(Extra) is not { Length: > 0 } id) return false;
        EntradasExternas.PedirAtajo(id);
        return true;
    }
}
