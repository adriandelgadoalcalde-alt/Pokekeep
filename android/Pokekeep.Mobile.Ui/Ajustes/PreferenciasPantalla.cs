// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.Json;
using Pokekeep.Mobile.Ui.Design;

namespace Pokekeep.Mobile.Ui.Ajustes;

/// <summary>Preferencias de la pantalla (1.3.3), en <c>pantalla.json</c> de la carpeta privada: la frecuencia de refresco. Un archivo ilegible o un valor desconocido valen como «Automática».</summary>
public sealed class PreferenciasPantalla(string carpeta)
{
    private string Ruta => Path.Combine(carpeta, "pantalla.json");

    public ModoRefresco LeerRefresco()
    {
        try
        {
            if (!File.Exists(Ruta)) return ModoRefresco.Automatico;
            var texto = JsonSerializer.Deserialize<string>(File.ReadAllText(Ruta));
            return Enum.TryParse<ModoRefresco>(texto, out var modo) && Enum.IsDefined(modo) ? modo : ModoRefresco.Automatico;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return ModoRefresco.Automatico; }
    }

    public void GuardarRefresco(ModoRefresco modo)
    {
        Directory.CreateDirectory(carpeta);
        File.WriteAllText(Ruta + ".tmp", JsonSerializer.Serialize(modo.ToString()));
        File.Move(Ruta + ".tmp", Ruta, true);
    }
}
