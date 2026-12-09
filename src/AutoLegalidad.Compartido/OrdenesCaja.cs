// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.Json;
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Un criterio de un orden propio: una de las ordenaciones del menú de caja y si va al revés.</summary>
public sealed record CriterioOrden(BoxManipType Tipo, bool Invertir);

/// <summary>Un orden propio: hasta <see cref="OrdenesCajaAlmacen.MaxCriterios"/> criterios, el primero manda y los siguientes deshacen los empates.</summary>
public sealed record OrdenGuardado(string Nombre, IReadOnlyList<CriterioOrden> Criterios);

/// <summary>Por qué no se pudo guardar o borrar un orden propio (cada lado lo dice en su idioma).</summary>
public enum ErrorOrden { Ninguno, Criterios, YaExiste, Demasiados, NoSeGuarda }

/// <summary>Resultado de guardar o borrar: <see cref="ErrorOrden.Ninguno"/> si salió bien; <paramref name="Detalle"/> lleva el motivo técnico de un <see cref="ErrorOrden.NoSeGuarda"/>.</summary>
public readonly record struct ResultadoOrden(ErrorOrden Error, string? Detalle = null)
{
    public bool Correcto => Error == ErrorOrden.Ninguno;
}

/// <summary>
/// I-14 (auditoría de diciembre; PKHeX #4585): órdenes de caja propios que se guardan y se repiten con un toque, de varios criterios a la vez («por especie y, dentro de cada especie, por nivel de mayor a menor»).
/// Se guardan en <c>ordenes-caja.json</c> de la carpeta de preferencias; sin carpeta (pruebas, o un anfitrión sin ella) viven solo mientras la app está abierta. Es la misma lista en Android y en el escritorio.
/// </summary>
public sealed class OrdenesCajaAlmacen(string? carpeta)
{
    public const int MaxCriterios = 3;
    public const int MaxOrdenes = 12;
    private List<OrdenGuardado>? _ordenes;

    private string? Ruta => carpeta is null ? null : Path.Combine(carpeta, "ordenes-caja.json");

    public IReadOnlyList<OrdenGuardado> Lista => _ordenes ??= Leer();

    private List<OrdenGuardado> Leer()
    {
        if (Ruta is not { } ruta || !File.Exists(ruta)) return [];
        try
        {
            var leidos = JsonSerializer.Deserialize<List<OrdenGuardado>>(File.ReadAllText(ruta)) ?? [];
            // Un archivo tocado a mano o de otra versión: fuera lo que no tenga sentido, sin perder lo demás.
            return [.. leidos.Where(o => !string.IsNullOrWhiteSpace(o.Nombre) && o.Criterios is { Count: > 0 and <= MaxCriterios } && o.Criterios.All(c => Enum.IsDefined(c.Tipo)))
                .DistinctBy(o => o.Nombre, StringComparer.OrdinalIgnoreCase).Take(MaxOrdenes)];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException) { return []; }
    }

    /// <summary>Guarda un orden nuevo (con el nombre numerado si ya había otro igual).</summary>
    public ResultadoOrden Guardar(OrdenGuardado orden)
    {
        var lista = (List<OrdenGuardado>)Lista;
        if (orden.Criterios.Count is 0 or > MaxCriterios) return new(ErrorOrden.Criterios);
        if (lista.Any(o => o.Criterios.SequenceEqual(orden.Criterios))) return new(ErrorOrden.YaExiste);
        if (lista.Count >= MaxOrdenes) return new(ErrorOrden.Demasiados);
        var nombre = orden.Nombre;
        for (var n = 2; lista.Any(o => string.Equals(o.Nombre, nombre, StringComparison.OrdinalIgnoreCase)); n++) nombre = $"{orden.Nombre} ({n})";
        lista.Add(orden with { Nombre = nombre });
        return Escribir();
    }

    public ResultadoOrden Borrar(string nombre)
    {
        var lista = (List<OrdenGuardado>)Lista;
        return lista.RemoveAll(o => string.Equals(o.Nombre, nombre, StringComparison.OrdinalIgnoreCase)) == 0 ? new(ErrorOrden.Ninguno) : Escribir();
    }

    private ResultadoOrden Escribir()
    {
        if (Ruta is not { } ruta) return new(ErrorOrden.Ninguno);
        try
        {
            Directory.CreateDirectory(carpeta!);
            File.WriteAllText(ruta + ".tmp", JsonSerializer.Serialize(_ordenes));
            File.Move(ruta + ".tmp", ruta, true);
            return new(ErrorOrden.Ninguno);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return new(ErrorOrden.NoSeGuarda, ex.Message); }
    }
}

/// <summary>
/// Cómo se aplica un orden propio a las cajas: lo mismo en Android (dentro de su historial) y en el escritorio. Los criterios se aplican del último al primero con las mismas ordenaciones del Core: cada una es
/// estable (los empates conservan el orden que traían), así que el primero manda y los siguientes ordenan dentro de sus empates. Un criterio al revés se hace dando la vuelta a la caja antes y después de
/// ordenarla, para que sus empates no se inviertan (el «orden inverso» del Core da la vuelta a todo, empates incluidos).
/// </summary>
public static class OrdenCajaPropio
{
    /// <summary>Las ordenaciones que puede llevar un orden propio en esta partida: las de «Ordenar» y «Ordenar (avanzado)» que el guardado admite, una vez cada tipo.</summary>
    public static IReadOnlyList<IBoxManip> CriteriosPosibles(SaveFile sav)
    {
        var resultado = new List<IBoxManip>();
        foreach (var categoria in new[] { 1, 2 })   // BoxManipUtil.ManipCategories: 0 Limpiar, 1 Ordenar, 2 Ordenar (avanzado), 3 Modificar
            foreach (var manip in BoxManipUtil.ManipCategories[categoria])
            {
                if (!manip.Usable(sav)) continue;
                if (resultado.Any(r => r.Type == manip.Type)) continue;   // la fecha de Gen. 2 tiene otra variante: solo vale la primera que el guardado admite
                resultado.Add(manip);
            }
        return resultado;
    }

    /// <summary>La pareja «inversa» de una ordenación del menú (especie e inversa, nivel bajo y alto): ordenaría por lo mismo.</summary>
    public static BoxManipType Pareja(BoxManipType t) => t switch
    {
        BoxManipType.SortSpecies => BoxManipType.SortSpeciesReverse,
        BoxManipType.SortSpeciesReverse => BoxManipType.SortSpecies,
        BoxManipType.SortLevel => BoxManipType.SortLevelReverse,
        BoxManipType.SortLevelReverse => BoxManipType.SortLevel,
        _ => t,
    };

    /// <summary>Si todos los criterios del orden los admite esta partida.</summary>
    public static bool Admite(SaveFile sav, OrdenGuardado orden)
    {
        var posibles = CriteriosPosibles(sav);
        return orden.Criterios.Count > 0 && orden.Criterios.All(c => posibles.Any(p => p.Type == c.Tipo));
    }

    /// <summary>
    /// Aplica el orden a las cajas de <paramref name="inicio"/> a <paramref name="fin"/> y devuelve cuántas casillas ha tocado la ordenación más amplia (0 si no cambió nada). El que llama comprueba antes que
    /// ninguna casilla esté bloqueada y que <see cref="Admite"/> el orden; el que quiera deshacerlo envuelve la llamada en su historial.
    /// </summary>
    public static int Aplicar(SaveFile sav, OrdenGuardado orden, int inicio, int fin)
    {
        var posibles = CriteriosPosibles(sav);
        var pasos = orden.Criterios.Select(c => (Criterio: c, Manip: posibles.First(p => p.Type == c.Tipo))).ToList();
        var param = new BoxManipParam(inicio, fin, false);
        var n = 0;
        for (var i = pasos.Count - 1; i >= 0; i--)
        {
            var (criterio, manip) = pasos[i];
            if (criterio.Invertir) sav.SortBoxes(inicio, fin, static (p, _) => p, reverse: true);
            n = Math.Max(n, manip.Execute(sav, param));
            if (criterio.Invertir) sav.SortBoxes(inicio, fin, static (p, _) => p, reverse: true);
        }
        return n;
    }
}
