// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using Pokekeep.Mobile.Ui.Ajustes;

namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>
/// I-07 (auditoría de diciembre): antes de generar lo que falta con «Completar el juego», ver qué de eso ya está en el banco. La elección es la de <see cref="CompletarConBanco"/>, que comparte con el escritorio
/// (con el mismo banco y la misma partida salen los mismos); aquí solo se traduce la opción de formas de Android.
/// </summary>
public static class DelBancoParaCompletar
{
    public static IReadOnlyList<EntradaBanco> Elegir(IEnumerable<EntradaBanco> entradas, IReadOnlyList<(int Especie, int Forma)> faltan, FormasCompletar formas)
        => CompletarConBanco.Elegir(entradas, faltan, formas == FormasCompletar.OnePerSpecies);
}
