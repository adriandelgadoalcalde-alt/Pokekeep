// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.Json;

namespace Pokekeep.Mobile.Ui.Ajustes;

/// <summary>
/// I-01: el último emulador desde el que se abrió una partida y, por emulador, la última partida abierta (su URI de documento). El selector se vuelve a abrir
/// ahí: así se «recuerda» también la carpeta de Azahar o la de la ROM de melonDS, que Pokekeep no puede adivinar. En <c>emuladores.json</c> de la carpeta privada;
/// un archivo ilegible vale como vacío. Solo guarda URIs que ya concedió el usuario, nunca contenido de la partida.
/// </summary>
public sealed class PreferenciasEmuladores(string? carpeta)
{
    private sealed class Datos
    {
        public string? Ultimo { get; set; }
        public Dictionary<string, string> Ubicaciones { get; set; } = [];
    }

    private string? Ruta => carpeta is null ? null : Path.Combine(carpeta, "emuladores.json");

    private Datos Leer()
    {
        try
        {
            if (Ruta is not { } r || !File.Exists(r)) return new();
            return JsonSerializer.Deserialize<Datos>(File.ReadAllText(r)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return new(); }
    }

    public string? Ultimo => Leer().Ultimo;

    public string? UbicacionDe(string id) => Leer().Ubicaciones.TryGetValue(id, out var u) ? u : null;

    /// <summary>La ubicación del último emulador usado (para el selector de «Abrir» cuando no hay una partida reciente que sugerir).</summary>
    public string? UbicacionDelUltimo() => Leer() is { Ultimo: { } id } d && d.Ubicaciones.TryGetValue(id, out var u) ? u : null;

    public void Anotar(string id, string uri)
    {
        if (Ruta is not { } r) return;
        var d = Leer();
        d.Ultimo = id;
        d.Ubicaciones[id] = uri;
        Directory.CreateDirectory(carpeta!);
        File.WriteAllText(r + ".tmp", JsonSerializer.Serialize(d));
        File.Move(r + ".tmp", r, true);
    }
}
