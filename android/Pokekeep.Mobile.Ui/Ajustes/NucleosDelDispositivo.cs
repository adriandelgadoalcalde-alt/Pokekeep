// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.Ajustes;

/// <summary>
/// Núcleos que la app da por visibles para elegir cuántos procesos en paralelo propone por defecto («Procesos en paralelo», <see cref="AjustesPokekeep.BulkWorkers"/>, y con él
/// la pantalla de «Completar el juego»). En producción es <see cref="Environment.ProcessorCount"/>; las pruebas visuales lo fijan a 8 (un PC de 8 núcleos) para que una referencia
/// aprobada no dependa de la afinidad con la que se lance el ejecutor (auditoría de dic-2026, P-07: con 3 núcleos la vista previa decía «1 proceso» en vez de «4»).
/// </summary>
public static class NucleosDelDispositivo
{
    /// <summary>Proveedor del número de núcleos. Solo se sustituye en pruebas; en la app no se toca.</summary>
    public static Func<int> Proveedor { get; set; } = static () => Environment.ProcessorCount;

    /// <summary>Núcleos visibles ahora (al menos 1).</summary>
    public static int Actuales => Math.Max(1, Proveedor());

    /// <summary>Procesos en paralelo por defecto: la mitad de los núcleos, entre 1 y 4 (la política de siempre del escritorio).</summary>
    public static int ProcesosPorDefecto() => Math.Clamp(Actuales / 2, 1, 4);
}
