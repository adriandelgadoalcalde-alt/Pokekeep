// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Guardados;

/// <summary>
/// Un emulador de Android con juegos de Pokémon (auditoría I-01): qué archivo buscar y dónde lo deja de verdad. Los textos salen de la localización
/// (<c>Emuladores.&lt;Id&gt;.Archivo</c> y <c>.Donde</c>), en español y en inglés. La fuente de cada dato está en <c>docs/android/emuladores-carpetas-partidas.md</c>.
/// </summary>
/// <param name="Id">Clave estable (preferencias y textos).</param>
/// <param name="Paquetes">Los paquetes de Android con los que se reconoce instalado (y que el manifiesto declara en &lt;queries&gt;).</param>
/// <param name="CarpetaInicial">
/// La ubicación en la que conviene abrir el selector (<c>EXTRA_INITIAL_URI</c>), solo cuando se sabe con certeza; null si Android no deja entrar ahí
/// (<c>Android/data</c>) o depende de lo que eligió el usuario. Es una pista: el selector puede ignorarla.
/// </param>
public sealed record EmuladorAndroid(string Id, string Nombre, string Consolas, IReadOnlyList<string> Paquetes, string? CarpetaInicial)
{
    public string Archivo => IdiomaInterfaz.T($"Emuladores.{Id}.Archivo");
    public string Donde => IdiomaInterfaz.T($"Emuladores.{Id}.Donde");
}

public static class EmuladoresAndroid
{
    /// <summary>Documento de una carpeta del almacenamiento compartido («primary:RetroArch/saves») para <c>EXTRA_INITIAL_URI</c>.</summary>
    public static string CarpetaCompartida(string rutaRelativa) =>
        "content://com.android.externalstorage.documents/document/" + Uri.EscapeDataString("primary:" + rutaRelativa);

    /// <summary>Los que se conocen, en el orden de la guía (Switch, 3DS, DS, GB/GBA, GameCube).</summary>
    public static IReadOnlyList<EmuladorAndroid> Todos { get; } =
    [
        new("eden", "Eden · Sudachi · Citron", "Nintendo Switch",
            ["dev.eden.eden_emulator", "dev.eden.eden_emulator.nightly", "dev.legacy.eden_emulator", "org.sudachi.sudachi_emu", "org.citron.citron_emu"], null),
        new("azahar", "Azahar · Lime3DS · Citra", "Nintendo 3DS",
            ["org.azahar_emu.azahar", "io.github.lime3ds.android", "org.citra.citra_emu", "org.citra.citra_emu.canary"], null),
        new("melonds", "melonDS", "Nintendo DS", ["me.magnum.melonds", "me.magnum.melonds.dev", "me.magnum.melonds.nightly"], null),
        new("drastic", "DraStic", "Nintendo DS", ["com.dsemu.drastic"], null),
        new("noods", "NooDS", "Nintendo DS · GBA", ["com.hydra.noods"], null),
        new("retroarch", "RetroArch (mGBA, Gambatte…)", "Game Boy · Color · Advance",
            ["com.retroarch", "com.retroarch.aarch64", "com.retroarch.ra32"], CarpetaCompartida("RetroArch/saves")),
        new("myboy", "My Boy!", "Game Boy Advance", ["com.fastemulator.gba", "com.fastemulator.gbafree"], null),
        new("pizzaboy", "Pizza Boy", "Game Boy · Color · Advance", ["it.dbtecno.pizzaboygba", "it.dbtecno.pizzaboygbapro", "it.dbtecno.pizzaboy", "it.dbtecno.pizzaboypro"], null),
        new("lemuroid", "Lemuroid", "Game Boy · Color · Advance · DS", ["com.swordfish.lemuroid"], null),
        new("dolphin", "Dolphin", "GameCube (Colosseum, XD)", ["org.dolphinemu.dolphinemu"], "content://org.dolphinemu.dolphinemu.user/document/root"),
    ];

    /// <summary>Todos los paquetes, para el &lt;queries&gt; del manifiesto (una prueba comprueba que coinciden).</summary>
    public static IEnumerable<string> Paquetes => Todos.SelectMany(e => e.Paquetes);

    /// <summary>
    /// Qué paquetes de la lista están instalados. Lo pone la plataforma (en Android, el gestor de paquetes con los &lt;queries&gt; del manifiesto); sin ella, ninguno.
    /// </summary>
    public static Func<IEnumerable<string>, IReadOnlySet<string>>? Instalados { get; set; }

    public static EmuladorAndroid? Por(string? id) => id is null ? null : Todos.FirstOrDefault(e => e.Id == id);
}
