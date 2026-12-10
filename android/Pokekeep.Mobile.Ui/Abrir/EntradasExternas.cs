// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Collections.Concurrent;
using Pokekeep.Mobile.Ui.Almacen;

namespace Pokekeep.Mobile.Ui.Abrir;

/// <summary>Un archivo que otra app le pasa a Pokekeep («Abrir con» o «Compartir»): el documento (URI de contenido) y por dónde llegó.</summary>
public sealed record EntradaExterna(DocumentoRef Documento, OrigenArchivo Origen);

/// <summary>
/// Buzón de los archivos que llegan de fuera (F10-ABRIR-001/002, PK-MENU-045: el equivalente en Android de los argumentos de línea de comandos de PKHeX). La actividad deja aquí lo que trae el Intent (al
/// arrancar o con la app ya abierta) y la Shell lo recoge cuando está lista: si el archivo llega mientras se copian los datos del primer arranque, espera en la cola y no se pierde.
/// </summary>
public static class EntradasExternas
{
    private static readonly ConcurrentQueue<EntradaExterna> Cola = new();

    /// <summary>Se dispara (en el hilo de quien recibe) cada vez que llega un archivo.</summary>
    public static event Action? Llegada;

    public static void Recibir(EntradaExterna entrada)
    {
        Cola.Enqueue(entrada);
        Llegada?.Invoke();
    }

    public static bool TryTomar(out EntradaExterna entrada) => Cola.TryDequeue(out entrada!);

    private static readonly ConcurrentQueue<string> Atajos = new();

    /// <summary>1.3.3: un atajo del icono de la app (<see cref="AtajosApp"/>). Entra por el mismo buzón que un archivo: con la app cerrada espera a que la Shell esté lista.</summary>
    public static void PedirAtajo(string id)
    {
        Atajos.Enqueue(id);
        Llegada?.Invoke();
    }

    public static bool TryTomarAtajo(out string id) => Atajos.TryDequeue(out id!);

    public static int Pendientes => Cola.Count + Atajos.Count;

    /// <summary>
    /// Un «Abrir con» que Android vuelve a entregar al recrear la tarea (S24, 9-dic-2026): tras actualizar la app, la tarea conserva como intent base el
    /// de la otra app, pero el permiso temporal ya no existe. Es la misma URI que la última recibida y ya no se puede leer: se ignora en vez de enseñar
    /// «No se puede abrir este archivo». Con permiso (el proceso murió sin actualizar) o con otra URI, se sigue entregando.
    /// </summary>
    public static bool EsReenvioCaducado(string uri, string? ultimaRecibida, bool puedeLeer)
        => !puedeLeer && string.Equals(uri, ultimaRecibida, StringComparison.Ordinal);
}
