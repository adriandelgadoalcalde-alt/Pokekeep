// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Desafios.HaciaCien;
using PKHeX.Core;

namespace Pokekeep.Mobile.Ui.Buscador;

/// <summary>
/// Cuánto lleva la partida hacia el 100 % (1.3.0): objetivos cumplidos frente a los que mide «Hacia el 100 %» para ese juego. Solo lee la biblioteca compartida (<see cref="CatalogoCien"/>, su API pública); no escribe nada.
/// El porcentaje se redondea hacia ABAJO: 99,6 % no puede enseñarse como 100 % mientras falte algo.
/// </summary>
public sealed record ResumenCien(int Cumplidos, int Total, IReadOnlyList<ObjetivoCien> Pendientes)
{
    public int Faltan => Total - Cumplidos;
    public int Porcentaje => Total <= 0 ? 0 : (int)Math.Floor(Cumplidos * 100.0 / Total);
    public bool Completo => Total > 0 && Cumplidos >= Total;

    /// <summary>Lo mide para esta partida; null si el juego no tiene objetivos (no hay nada que enseñar, nunca un 0 % inventado).</summary>
    public static ResumenCien? De(SaveFile sav)
    {
        var objetivos = CatalogoCien.Para(sav);
        if (objetivos.Count == 0) return null;
        var pendientes = new List<ObjetivoCien>();
        foreach (var o in objetivos)
        {
            try { if (!o.Medir(sav).Cumplido) pendientes.Add(o); }
            catch (Exception ex) when (ex is IndexOutOfRangeException or ArgumentException or InvalidOperationException) { pendientes.Add(o); }   // un objetivo que no se puede leer cuenta como pendiente, nunca como cumplido
        }
        return new ResumenCien(objetivos.Count - pendientes.Count, objetivos.Count, pendientes);
    }
}
