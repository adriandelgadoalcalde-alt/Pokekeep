// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Compartido;

/// <summary>
/// I-07 (auditoría de diciembre): antes de generar lo que falta con «Completar el juego», ver qué de eso ya está en el banco. Se elige UNO por especie-forma que falta (por especie si las formas son «una por
/// especie»), sin huevos ni lo que está en la papelera: primero los que el banco tiene por legales, después los favoritos y después el guardado más reciente. Aquí no se decide si cabe ni si es legal en esta
/// partida: eso lo hace «Sacar a la partida» del banco, con la conversión y el veredicto del Core, como siempre. Lo usan Android (<c>DelBancoParaCompletar</c>) y el escritorio, así con el mismo banco y la misma
/// partida salen los mismos.
/// </summary>
public static class CompletarConBanco
{
    /// <param name="faltan">Especie y forma de todo lo que se generaría, en el orden del plan.</param>
    /// <param name="unaPorEspecie">Verdadero si las formas son «una por especie»: se elige por especie, sin mirar la forma.</param>
    public static IReadOnlyList<EntradaBanco> Elegir(IEnumerable<EntradaBanco> entradas, IReadOnlyList<(int Especie, int Forma)> faltan, bool unaPorEspecie)
    {
        (int, int) Clave(int especie, int forma) => unaPorEspecie ? (especie, 0) : (especie, forma);
        var orden = new Dictionary<(int, int), int>();
        foreach (var (especie, forma) in faltan) orden.TryAdd(Clave(especie, forma), orden.Count);
        return [.. entradas
            .Where(e => !e.EnPapelera && !e.Huevo && e.Especie > 0 && orden.ContainsKey(Clave(e.Especie, e.Forma)))
            .GroupBy(e => Clave(e.Especie, e.Forma))
            .Select(g => g.OrderBy(e => e.Legalidad switch { EstadoLegalBanco.Legal => 0, EstadoLegalBanco.SinAnalizar => 1, _ => 2 })
                          .ThenByDescending(e => e.Favorito).ThenByDescending(e => e.Guardado).First())
            .OrderBy(e => orden[Clave(e.Especie, e.Forma)])];
    }
}
