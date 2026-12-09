// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using System.Text;
using AutoLegalidad.Desafios;
using AutoLegalidad.Desafios.HaciaCien;
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Una respuesta de «¿Dónde se edita…?»: qué es, dónde está y cómo se llega (<see cref="Ir"/> lleva a la pantalla, al formulario o a la fila).</summary>
public sealed record EntradaDonde(string Titulo, string Detalle, string Claves, Action Ir);

/// <summary>
/// «¿Dónde se edita…?» (1.3.0 en Android, 1.4.0 en el escritorio): la parte que los dos lados comparten. Se escribe una cosa del juego («medalla», «dinero», «estrellas», el nombre de un objeto o de un desafío) y se llega
/// al editor donde se cambia. Cada lado construye su índice sobre lo que su partida ofrece de verdad (en Android, sus pantallas; en el escritorio, los formularios de PKHeX y de Pokekeep); aquí viven lo que no cambia:
/// las palabras sueltas que la gente usa y que no están en ningún título, las entradas de «Hacia el 100 %» y la búsqueda sin tildes ni mayúsculas.
/// </summary>
public static class DondeSeEditaComun
{
    /// <summary>Palabras que se buscan con frecuencia y que no aparecen en el título de su editor: id del editor de Partida → palabras en español e inglés.</summary>
    public static readonly IReadOnlyDictionary<string, string> SinonimosDeEditor = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["entrenador"] = "dinero money pokedolares pokedollars nombre name id tid sid tiempo de juego play time medallas medals insignias badges",
        ["pokedex"] = "visto vistos capturado capturados seen caught dex registro",
        ["eventos"] = "marcas flags eventos events variables constantes work",
        ["regalos"] = "regalo misterioso mystery gift tarjetas wondercard",
        ["cartas"] = "cartas cards wonder",
        ["cien"] = "estrellas stars completar 100 completo completionist",
    };

    /// <summary>Minúsculas y sin diacríticos: «helice» encuentra «Hélice».</summary>
    public static string Normalizar(string s)
    {
        var d = s.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(d.Length);
        foreach (var c in d) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(c));
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>
    /// Los objetivos de «Hacia el 100 %» de la partida: cada uno es una entrada que lleva a su pestaña («estrellas» o «resto») de ese editor.
    /// </summary>
    /// <param name="castellano">El idioma del título.</param>
    /// <param name="tituloEditor">El nombre del editor «Hacia el 100 %» en el idioma de la interfaz (va en el detalle).</param>
    /// <param name="cumplido">Texto de «cumplido»; <paramref name="falta"/>, el de «falta».</param>
    /// <param name="abrir">Lo que hace la entrada: recibe la pestaña («estrellas» o «resto») y el objetivo medido.</param>
    public static IEnumerable<EntradaDonde> EntradasCien(SaveFile sav, bool castellano, string tituloEditor, string cumplido, string falta, Action<string, ObjetivoCien> abrir)
    {
        foreach (var o in CatalogoCien.Para(sav))
        {
            var pestana = o.Nivel == NivelCien.Estrella ? "estrellas" : "resto";
            string medida;
            try { var m = o.Medir(sav); medida = $"{m.Texto} · {(m.Cumplido ? cumplido : falta)}"; }
            catch (Exception ex) when (ex is IndexOutOfRangeException or ArgumentException or InvalidOperationException) { medida = falta; }
            yield return new EntradaDonde(castellano ? o.Nombre.Es : o.Nombre.En, $"{tituloEditor} · {medida}",
                $"{o.Nombre.Es} {o.Nombre.En} {o.Regla.Es} {o.Regla.En} {o.DondeEditar.Es} {o.DondeEditar.En} {SinonimosDeEditor["cien"]}",
                () => abrir(pestana, o));
        }
    }

    /// <summary>
    /// Filtra el índice con lo escrito: cada palabra tiene que aparecer (sin tildes ni mayúsculas) en el título, el detalle o las palabras clave; primero las que empiezan por lo escrito y los títulos que lo contienen.
    /// Sin texto devuelve todo en el orden del índice.
    /// </summary>
    public static IReadOnlyList<EntradaDonde> Buscar(IReadOnlyList<EntradaDonde> indice, string texto)
    {
        var palabras = Normalizar(texto.Trim()).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (palabras.Length == 0) return indice;
        int Puntos(EntradaDonde e)
        {
            var titulo = Normalizar(e.Titulo);
            var todo = titulo + " " + Normalizar(e.Detalle) + " " + Normalizar(e.Claves);
            if (!palabras.All(todo.Contains)) return -1;
            return titulo.StartsWith(palabras[0], StringComparison.Ordinal) ? 0 : palabras.All(titulo.Contains) ? 1 : 2;
        }
        return [.. indice.Select(e => (e, p: Puntos(e))).Where(x => x.p >= 0).OrderBy(x => x.p).Select(x => x.e)];
    }
}
