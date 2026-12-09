// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;

namespace AutoLegalidad.Ui;

/// <summary>
/// I-18 en el escritorio (1.4.0): la frase que explica por qué «este archivo no abre». El análisis (qué es el archivo) es el mismo de Android (<see cref="AnalisisArchivo"/>, proyecto compartido);
/// los textos son los de Android, en castellano y en inglés. Solo se añade al aviso de PKHeX cuando PKHeX no reconoce el archivo: nunca cambia lo que se abre.
/// </summary>
public static class DiagnosticoArchivoTextos
{
    /// <summary>Solo por el nombre (para un archivo demasiado grande o pequeño para leerlo, como una ROM).</summary>
    public static string? PorNombre(string nombre) => AnalisisArchivo.PorNombre(Path.GetFileName(nombre)) is { } h ? Frase(h) : null;

    /// <summary>Con el contenido de un archivo que PKHeX no reconoce.</summary>
    public static string? Explicar(ReadOnlySpan<byte> datos, string nombre) => AnalisisArchivo.Analizar(datos, Path.GetFileName(nombre)) is { } h ? Frase(h) : null;

    /// <summary>
    /// Lo que se añade al aviso de PKHeX: una línea en blanco y la frase, o nada si no hay nada concreto que decir. Con <paramref name="datos"/> vacío solo se mira el nombre.
    /// </summary>
    public static string Anexo(string ruta, ReadOnlySpan<byte> datos)
    {
        var frase = datos.IsEmpty ? PorNombre(ruta) : Explicar(datos, ruta);
        return frase is null ? string.Empty : Environment.NewLine + Environment.NewLine + frase;
    }

    public static string Frase(HallazgoArchivo h) => h.Tipo switch
    {
        TipoHallazgoArchivo.Rom => AppIdioma.F(
            "«{0}» es una ROM (el juego), no la partida. La partida es otro archivo que crea el emulador: en mGBA, VBA, melonDS y RetroArch, un .sav o .srm con el mismo nombre que la ROM (RetroArch los guarda en su carpeta «saves»); en DeSmuME, un .dsv; en Azahar y Citra, la carpeta «sdmc/Nintendo 3DS/…/title/…/data» del juego; en Eden y Yuzu, «nand/user/save».",
            "“{0}” is a ROM (the game), not the save. The save is another file the emulator creates: in mGBA, VBA, melonDS and RetroArch, a .sav or .srm with the same name as the ROM (RetroArch keeps them in its “saves” folder); in DeSmuME, a .dsv; in Azahar and Citra, the game’s “sdmc/Nintendo 3DS/…/title/…/data” folder; in Eden and Yuzu, “nand/user/save”.", h.Nombre),
        TipoHallazgoArchivo.EstadoGuardado => AppIdioma.F(
            "«{0}» es un estado guardado del emulador (una foto de la memoria en un instante), no la partida del juego. Pokekeep necesita la partida que el juego guarda desde su propio menú: suele ser un .sav o .srm (en RetroArch, en la carpeta «saves», no en «states»; en DeSmuME, un .dsv).",
            "“{0}” is an emulator save state (a snapshot of memory at one moment), not the game’s save. Pokekeep needs the save the game writes from its own menu: usually a .sav or .srm (in RetroArch, in the “saves” folder, not “states”; in DeSmuME, a .dsv).", h.Nombre),
        TipoHallazgoArchivo.Zip => AppIdioma.F(
            "«{0}» es un .zip sin ninguna partida que Pokekeep reconozca, o con varias cosas a la vez. Descomprímelo y abre directamente el archivo de la partida (.sav, .dsv, .srm…).",
            "“{0}” is a .zip with no save Pokekeep recognises, or with several things at once. Extract it and open the save file itself (.sav, .dsv, .srm…).", h.Nombre),
        TipoHallazgoArchivo.CasiSobra => AppIdioma.F(
            "Mide {0} bytes: {1} más que una partida de {2} KB. Puede llevar un añadido del emulador (reloj interno o un pie) que no se reconoce. Exportar la partida desde el emulador como .sav «en bruto» suele arreglarlo.",
            "It is {0} bytes: {1} more than a {2} KB save. It may carry something the emulator adds (a real-time clock or a footer) that isn’t recognized. Exporting the save from the emulator as a “raw” .sav usually fixes it.",
            h.Longitud.ToString("N0"), h.Diferencia.ToString("N0"), h.TamanoKb.ToString("N0")),
        _ => AppIdioma.F(
            "Mide {0} bytes: {1} menos que una partida de {2} KB. Parece recortada; vuelve a copiarla desde el emulador o el dispositivo.",
            "It is {0} bytes: {1} fewer than a {2} KB save. It looks cut short; copy it again from the emulator or the device.",
            h.Longitud.ToString("N0"), (-h.Diferencia).ToString("N0"), h.TamanoKb.ToString("N0")),
    };
}
