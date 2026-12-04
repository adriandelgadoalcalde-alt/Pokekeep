// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.Json;

namespace Pokekeep.Mobile.Ui.Ajustes;

/// <summary>Preferencias de los gestos (1.3.0), en <c>gestos.json</c> de la carpeta privada: por ahora la respuesta háptica, encendida por defecto. Un archivo ilegible vale como «sin preferencia».</summary>
public sealed class PreferenciasGestos(string carpeta)
{
    private string Ruta => Path.Combine(carpeta, "gestos.json");

    public bool LeerHaptica()
    {
        try { return !File.Exists(Ruta) || JsonSerializer.Deserialize<bool>(File.ReadAllText(Ruta)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return true; }
    }

    public void GuardarHaptica(bool activa)
    {
        Directory.CreateDirectory(carpeta);
        File.WriteAllText(Ruta + ".tmp", JsonSerializer.Serialize(activa));
        File.Move(Ruta + ".tmp", Ruta, true);
    }
}
