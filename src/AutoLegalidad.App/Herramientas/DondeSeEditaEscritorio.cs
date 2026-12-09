// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Desafios.HaciaCien;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de «¿Dónde se edita…?» en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class DondeSeEditaTextos
{
    public static string Menu => AppIdioma.T("¿Dónde se edita…?", "Where do I edit…?");
    public static string MenuAyuda => AppIdioma.T("Escribe una medalla, el dinero, estrellas, un objeto o un desafío y te lleva al formulario donde se cambia", "Type a badge, money, stars, an item or a challenge and it takes you to the form where it is changed");
    public static string Titulo => AppIdioma.T("¿Dónde se edita…?", "Where do I edit…?");
    public static string Marcador => AppIdioma.T("Dinero, medallas…", "Money, badges…");
    public static string Buscar => AppIdioma.T("Qué quieres editar", "What do you want to edit");
    public static string SinPartida => AppIdioma.T("Abre una partida para buscar dónde se edita algo.", "Open a save to look up where something is edited.");
    public static string SinResultados => AppIdioma.T("Nada coincide. Prueba con otra palabra.", "Nothing matches. Try another word.");
    public static string Resultados(int n) => n == 1 ? AppIdioma.T("1 resultado", "1 result") : AppIdioma.F("{0} resultados", "{0} results", n);
    public static string Ir => AppIdioma.T("Abrir", "Open");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string ColumnaQue => AppIdioma.T("Qué", "What");
    public static string ColumnaDonde => AppIdioma.T("Dónde", "Where");
    public static string RutaEditores => AppIdioma.T("Editor de la partida", "Save editor");
    public static string RutaHerramientas => AppIdioma.T("Menú Herramientas", "Tools menu");
    public static string RutaDatos => AppIdioma.T("Menú Datos", "Data menu");
    public static string HaciaCien => AppIdioma.T("Hacia el 100 %", "Toward 100 %");
    public static string Cumplido => AppIdioma.T("cumplido", "done");
    public static string Falta => AppIdioma.T("falta", "missing");
}

/// <summary>
/// Un sitio al que lleva una entrada de «¿Dónde se edita…?» en el escritorio: un botón del editor de la partida o una entrada de menú de PKHeX o de Pokekeep. <see cref="Abrir"/> abre el formulario real.
/// </summary>
/// <param name="Id">El nombre del control (<c>B_OpenTrainerInfo</c>, <c>Menu_PokekeepFeebas</c>…): sirve para las palabras clave y para la prueba.</param>
/// <param name="Titulo">Lo que el usuario ve (el texto del botón o del menú, ya en el idioma de PKHeX).</param>
/// <param name="Ruta">Dónde está («Editor de la partida», «Menú Herramientas»).</param>
/// <param name="Claves">Palabras sueltas que la gente busca y que no salen en el título.</param>
public sealed record DestinoEscritorio(string Id, string Titulo, string Ruta, string Claves, Action Abrir);

/// <summary>
/// «¿Dónde se edita…?» (1.4.0) en el escritorio: el mismo índice por palabras de Android (<see cref="DondeSeEditaComun"/>: los mismos sinónimos, los objetivos de «Hacia el 100 %» y la misma búsqueda sin tildes), con los destinos
/// de PKHeX: cada botón de editor que la partida muestra y cada entrada de los menús Herramientas y Datos. Lo que no aplica a la partida (un botón oculto o una entrada desactivada) no se ofrece.
/// </summary>
public static class DondeSeEditaEscritorio
{
    /// <summary>Palabras clave de los botones de editor de PKHeX que la gente busca por otro nombre (los sinónimos de Android más las de lo que en Android son pantallas aparte: objetos y cajas).</summary>
    public static string ClavesDeBoton(string id) => id switch
    {
        "B_OpenTrainerInfo" => DondeSeEditaComun.SinonimosDeEditor["entrenador"],
        "B_OpenPokedex" => DondeSeEditaComun.SinonimosDeEditor["pokedex"],
        "B_OpenEventFlags" => DondeSeEditaComun.SinonimosDeEditor["eventos"],
        "B_OpenWondercards" => DondeSeEditaComun.SinonimosDeEditor["regalos"] + " " + DondeSeEditaComun.SinonimosDeEditor["cartas"],
        "B_PokekeepCien" => DondeSeEditaComun.SinonimosDeEditor["cien"],
        "B_OpenItemPouch" => "objeto objetos item items bolsa bolsillo mochila bag pocket cantidad quantity",
        "B_OpenBoxLayout" => "caja cajas box boxes fondo nombre de caja wallpaper",
        "B_PokekeepDesafios" => "desafios challenges rachas streaks torre tower records",
        _ => string.Empty,
    };

    /// <param name="sav">La partida abierta.</param>
    /// <param name="destinos">Los botones y entradas de menú que ofrece la partida.</param>
    /// <param name="abrirCien">Abre «Hacia el 100 %» en ese objetivo (<c>pestaña</c>, objetivo).</param>
    public static IReadOnlyList<EntradaDonde> Indice(SaveFile? sav, IEnumerable<DestinoEscritorio> destinos, Action<string, ObjetivoCien> abrirCien)
    {
        var l = new List<EntradaDonde>();
        if (sav is null) return l;
        l.AddRange(DondeSeEditaComun.EntradasCien(sav, !AppIdioma.Ingles, DondeSeEditaTextos.HaciaCien, DondeSeEditaTextos.Cumplido, DondeSeEditaTextos.Falta, abrirCien));
        foreach (var d in destinos)
        {
            var claves = string.IsNullOrEmpty(d.Claves) ? ClavesDeBoton(d.Id) : d.Claves;
            l.Add(new EntradaDonde(d.Titulo, d.Ruta, claves, d.Abrir));
        }
        return l;
    }

    public static IReadOnlyList<EntradaDonde> Buscar(IReadOnlyList<EntradaDonde> indice, string texto) => DondeSeEditaComun.Buscar(indice, texto);
}
