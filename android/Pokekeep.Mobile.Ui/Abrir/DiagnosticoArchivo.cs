// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Abrir;

/// <summary>
/// Por qué «este archivo no abre» (auditoría I-18, dic-2026): el primer tropiezo de quien empieza con un emulador es abrir la ROM o un estado guardado en vez de la partida, o un
/// archivo con un pie que el emulador añade. PKHeX solo dice «formato no soportado»; esto añade una frase concreta con qué es el archivo y qué buscar. Solo se usa cuando PKHeX
/// no lo reconoce (o por tamaño ni se lee): nunca cambia lo que se abre. El mensaje de PKHeX se conserva tal cual; esto va delante del detalle.
/// Desde la 1.4.0 el análisis (qué es el archivo) vive en <see cref="AnalisisArchivo"/>, compartido con el escritorio; aquí quedan solo las frases de Android.
/// </summary>
public static class DiagnosticoArchivo
{
    /// <summary>Solo por el nombre, antes de leer (un archivo de más de 32 MB no se lee: una ROM de DS o de 3DS suele pasar de eso).</summary>
    public static string? PorNombre(string nombre) => AnalisisArchivo.PorNombre(nombre) is { } h ? Frase(h) : null;

    /// <summary>Con el contenido de un archivo que PKHeX no reconoce: la frase que lo explica, o null si no hay nada concreto que decir.</summary>
    public static string? Explicar(ReadOnlySpan<byte> datos, string nombre) => AnalisisArchivo.Analizar(datos, nombre) is { } h ? Frase(h) : null;

    private static string Frase(HallazgoArchivo h) => h.Tipo switch
    {
        TipoHallazgoArchivo.Rom => IdiomaInterfaz.F("DiagnosticoArchivo.Rom", h.Nombre),
        TipoHallazgoArchivo.EstadoGuardado => IdiomaInterfaz.F("DiagnosticoArchivo.Estado", h.Nombre),
        TipoHallazgoArchivo.Zip => IdiomaInterfaz.F("DiagnosticoArchivo.Zip", h.Nombre),
        TipoHallazgoArchivo.CasiSobra => IdiomaInterfaz.F("DiagnosticoArchivo.CasiSobra", h.Longitud.ToString("N0"), h.Diferencia.ToString("N0"), h.TamanoKb.ToString("N0")),
        _ => IdiomaInterfaz.F("DiagnosticoArchivo.CasiFalta", h.Longitud.ToString("N0"), (-h.Diferencia).ToString("N0"), h.TamanoKb.ToString("N0")),
    };
}
