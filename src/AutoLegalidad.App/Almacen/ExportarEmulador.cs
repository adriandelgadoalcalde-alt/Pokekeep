// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Security.Cryptography;
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>El resultado de exportar: si salió bien, qué decir y dónde quedó el archivo.</summary>
public sealed record ResultadoExportarEmulador(bool Correcto, string Mensaje, string? Ruta);

/// <summary>Textos de «Exportar para otro emulador» (I-19) en el escritorio: los mismos de Android, en castellano y en inglés.</summary>
public static class ExportarEmuladorTextos
{
    public static string Menu => AppIdioma.T("Exportar para otro emulador…", "Export for another emulator…");
    public static string MenuAyuda => AppIdioma.T("La misma partida sin lo que añade el emulador de origen, para abrirla en otro", "The same save without what the original emulator adds, so another one can open it");
    public static string Titulo => AppIdioma.T("Exportar para otro emulador", "Export for another emulator");
    public static string Introduccion => AppIdioma.T(
        "Cada emulador guarda los mismos datos del juego, pero algunos les añaden una cabecera o un pie. Elige cómo quieres el archivo; después eliges dónde guardarlo. La partida abierta no cambia.",
        "Every emulator stores the same game data, but some add a header or a footer to it. Choose the kind of file you want, then where to save it. The open save does not change.");
    public static string Sav => AppIdioma.T("Archivo .sav sin cabecera ni pie", ".sav file without header or footer");
    public static string SavAyuda => AppIdioma.T(
        "Para melonDS, DraStic, NooDS, mGBA, My Boy!, Pizza Boy, Lemuroid y la Consola Virtual de 3DS. Quita el pie de DeSmuME (.dsv) y el del reloj que añaden algunos emuladores de Game Boy y GBA.",
        "For melonDS, DraStic, NooDS, mGBA, My Boy!, Pizza Boy, Lemuroid and the 3DS Virtual Console. Removes the DeSmuME footer (.dsv) and the clock footer some Game Boy and GBA emulators add.");
    public static string Srm => AppIdioma.T("RetroArch (.srm)", "RetroArch (.srm)");
    public static string SrmAyuda => AppIdioma.T(
        "Los mismos datos con la extensión que busca RetroArch. Ponle el mismo nombre que la ROM y déjalo en su carpeta saves.",
        "The same data with the extension RetroArch looks for. Give it the same name as the ROM and put it in its saves folder.");
    public static string NoAplica => AppIdioma.T("Esta partida solo tiene un formato: usa «Exportar copia».", "This save only has one format: use “Export copy”.");
    public static string Exportar => AppIdioma.T("Exportar…", "Export…");
    public static string Cancelar => AppIdioma.T("Cancelar", "Cancel");
    public static string SinPartida => AppIdioma.T("Abre primero una partida.", "Open a save first.");
    public static string FiltroSav => AppIdioma.T("Partida (*.sav)|*.sav", "Save (*.sav)|*.sav");
    public static string FiltroSrm => AppIdioma.T("Partida de RetroArch (*.srm)|*.srm", "RetroArch save (*.srm)|*.srm");
    public static string EsElOriginal => AppIdioma.T("Ese es el archivo que tienes abierto. Elige otro nombre o carpeta: la partida abierta no se toca.", "That is the file you have open. Choose another name or folder: the open save is not touched.");
    public static string Comprobada(string nombre) => AppIdioma.F("Copia exportada y comprobada: «{0}».", "Copy exported and checked: “{0}”.", nombre);
    public static string NoCoincide => AppIdioma.T("Se escribió el archivo, pero al volver a leerlo no coincide con lo esperado. No lo uses.", "The file was written, but reading it back does not match what was expected. Do not use it.");
    public static string NoSeEscribe(string motivo) => AppIdioma.F("No se ha podido escribir el archivo: {0}", "The file could not be written: {0}", motivo);
}

/// <summary>
/// I-19 en el escritorio (1.4.0): «Exportar para otro emulador». PKHeX ya tiene «Exportar archivo de guardado» con el mismo formato que se abrió; esto añade los formatos limpios de Android
/// (<see cref="FormatosExportacion"/>, compartido): los datos del juego sin la cabecera ni el pie de ningún emulador, como <c>.sav</c> o como <c>.srm</c> de RetroArch. Solo para las portátiles de
/// Game Boy a DS. Escribe SIEMPRE en un archivo nuevo, lo relee y lo compara; nunca sustituye el archivo que PKHeX tiene abierto.
/// </summary>
public static class ExportarEmulador
{
    public static bool Aplica(SaveFile? sav) => sav is not null && FormatosExportacion.Aplica(sav);

    /// <summary>El nombre que se propone: el del archivo abierto con la extensión del formato (una partida en blanco no tiene nombre: «partida»).</summary>
    public static string NombrePropuesto(SaveFile sav, FormatoExportacion formato)
    {
        var origen = sav.Metadata.FileName;
        if (string.IsNullOrWhiteSpace(origen)) origen = "partida.sav";
        return FormatosExportacion.Nombre(origen, formato);
    }

    /// <summary>Los bytes que se escribirían con ese formato.</summary>
    public static byte[] Bytes(SaveFile sav, FormatoExportacion formato) => formato == FormatoExportacion.Original ? sav.Write().ToArray() : FormatosExportacion.Limpio(sav);

    public static ResultadoExportarEmulador Exportar(SaveFile sav, FormatoExportacion formato, string destino)
    {
        if (!Aplica(sav)) return new(false, ExportarEmuladorTextos.NoAplica, null);
        var completa = Path.GetFullPath(destino);
        if (sav.Metadata.FilePath is { } abierto && string.Equals(Path.GetFullPath(abierto), completa, StringComparison.OrdinalIgnoreCase))
            return new(false, ExportarEmuladorTextos.EsElOriginal, null);
        var bytes = Bytes(sav, formato);
        try
        {
            File.WriteAllBytes(completa, bytes);
            var relee = File.ReadAllBytes(completa);
            return SHA256.HashData(relee).AsSpan().SequenceEqual(SHA256.HashData(bytes))
                ? new(true, ExportarEmuladorTextos.Comprobada(Path.GetFileName(completa)), completa)
                : new(false, ExportarEmuladorTextos.NoCoincide, completa);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return new(false, ExportarEmuladorTextos.NoSeEscribe(ex.Message), null);
        }
    }
}
