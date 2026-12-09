// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de «Incursiones variocolor» (I-08) en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class IncursionesTextos
{
    public static string Menu => AppIdioma.T("Incursiones variocolor…", "Shiny raids…");
    public static string MenuAyuda => AppIdioma.T("Qué incursiones teracristal de tu partida de Escarlata o Púrpura saldrán variocolor y qué Pokémon puede salir en cada una", "Which Tera Raids in your Scarlet or Violet save will be shiny and which Pokémon can appear in each");
    public static string Titulo => AppIdioma.T("Incursiones variocolor", "Shiny raids");
    public static string Subtitulo => AppIdioma.T("Calculado con la semilla de cada incursión y las tablas de PKHeX. Las estrellas dependen de lo que lleves de historia. Para cambiar una incursión, usa el editor de incursiones de la partida.",
        "Worked out from each raid's seed and PKHeX's tables. The star count depends on your story progress. To change a raid, use the save's raid editor.");
    public static string SoloSV => AppIdioma.T("Solo para partidas de Escarlata y Púrpura", "Only for Scarlet and Violet saves");
    public static string SinPartida => AppIdioma.T("Abre primero una partida.", "Open a save first.");
    public static string Origen(TeraRaidOrigin o) => o switch
    {
        TeraRaidOrigin.Kitakami => AppIdioma.T("Noroteo", "Kitakami"),
        TeraRaidOrigin.BlueberryAcademy => AppIdioma.T("Instituto Arándano", "Blueberry Academy"),
        _ => "Paldea",
    };
    public static string Fila(TeraRaidOrigin o, int n) => AppIdioma.F("{0} · incursión {1}", "{0} · raid {1}", Origen(o), n);
    public static string Detalle(uint zona, string semilla, string contenido) => AppIdioma.F("Zona {0} · semilla {1} · {2}", "Area {0} · seed {1} · {2}", zona, semilla, contenido);
    public static string Candidato(int estrellas, string nombre) => $"{estrellas}★ {nombre}";
    public static string EsVariocolor => AppIdioma.T("Variocolor", "Shiny");
    public static string NoVariocolor => AppIdioma.T("No variocolor", "Not shiny");
    public static string Evento => AppIdioma.T("Incursión de evento: lo que sale viene de los datos del evento, que no están en la partida. El variocolor es el de la semilla, si el evento no lo fija.", "Event raid: what appears comes from the event data, which is not in the save. Shininess is the seed's, unless the event fixes it.");
    public static string SinCandidatos => AppIdioma.T("Ningún Pokémon de las tablas casa con esta semilla.", "No Pokémon in the tables matches this seed.");
    public static string SoloVariocolor => AppIdioma.T("Solo las variocolor", "Shiny ones only");
    public static string Ninguna => AppIdioma.T("La partida no tiene incursiones activas.", "The save has no active raids.");
    public static string NingunaVariocolor => AppIdioma.T("Ninguna incursión activa sale variocolor.", "No active raid is shiny.");
    public static string Activas(int n) => n == 1 ? AppIdioma.F("{0} incursión activa", "{0} active raid", n) : AppIdioma.F("{0} incursiones activas", "{0} active raids", n);
    public static string Variocolores(int n) => n == 1 ? AppIdioma.F("{0} variocolor", "{0} shiny", n) : AppIdioma.F("{0} variocolores", "{0} shiny", n);
    public static string Resumen(int activas, int variocolores) => $"{Activas(activas)}, {Variocolores(variocolores)}";
    public static string Calculando => AppIdioma.T("Leyendo las incursiones de la partida…", "Reading the save's raids…");
    public static string ColumnaIncursion => AppIdioma.T("Incursión", "Raid");
    public static string ColumnaVariocolor => AppIdioma.T("Variocolor", "Shiny");
    public static string ColumnaPokemon => AppIdioma.T("Puede salir", "May appear");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string Contenido(TeraRaidContentType t) => t switch
    {
        TeraRaidContentType.Base05 => AppIdioma.T("Base (1 a 5 estrellas)", "Base (1 to 5 stars)"),
        TeraRaidContentType.Black6 => AppIdioma.T("Cristal negro (6 estrellas)", "Black crystal (6 stars)"),
        TeraRaidContentType.Distribution => AppIdioma.T("Distribución (evento)", "Distribution (event)"),
        TeraRaidContentType.Might7 => AppIdioma.T("Poderosa (7 estrellas)", "Mighty (7 stars)"),
        _ => AppIdioma.F("Sin nombre ({0})", "Unnamed ({0})", (uint)t),
    };
}

/// <summary>Una fila de la lista: dónde está la incursión, si es variocolor y qué puede salir.</summary>
public sealed record FilaIncursion(IncursionVista Datos, string Titulo, string Detalle, string TextoVariocolor, IReadOnlyList<string> Candidatos, string Nota)
{
    public bool Variocolor => Datos.Variocolor;
    public string Accesible => $"{Titulo}. {TextoVariocolor}. {string.Join(", ", Candidatos)} {Nota}".Trim();
}

/// <summary>
/// I-08 en el escritorio (1.4.0): «Incursiones variocolor». Lee las incursiones activas de la partida de Escarlata o Púrpura con la misma lógica que Android (<see cref="BuscadorIncursiones"/>, compartido):
/// el mismo variocolor por semilla y los mismos Pokémon posibles por incursión. Solo lee.
/// </summary>
public static class IncursionesEscritorio
{
    public static bool Aplica(SaveFile? sav) => sav is not null && BuscadorIncursiones.Aplica(sav);

    public static FilaIncursion Fila(IncursionVista i)
    {
        var nota = !i.Calculable ? IncursionesTextos.Evento : i.Candidatos.Count == 0 ? IncursionesTextos.SinCandidatos : string.Empty;
        return new FilaIncursion(i, IncursionesTextos.Fila(i.Origen, i.Numero),
            IncursionesTextos.Detalle(i.Zona, i.Semilla.ToString("X8", CultureInfo.InvariantCulture), IncursionesTextos.Contenido(i.Contenido)),
            i.Variocolor ? IncursionesTextos.EsVariocolor : IncursionesTextos.NoVariocolor,
            [.. i.Candidatos.Select(c => IncursionesTextos.Candidato(c.Estrellas, c.Nombre))], nota);
    }

    /// <summary>Las incursiones activas de la partida con sus textos, las variocolor primero (el mismo orden que Android). Se llama en un hilo de segundo plano: tarda unos segundos la primera vez.</summary>
    public static IReadOnlyList<FilaIncursion> Leer(SaveFile sav, GameStrings textos, CancellationToken cancelar = default)
    {
        if (sav is not SAV9SV sv) throw new InvalidOperationException(IncursionesTextos.SoloSV);
        return [.. BuscadorIncursiones.Buscar(sv, textos, cancelar).OrderByDescending(i => i.Variocolor).Select(Fila)];
    }

    public static string Resumen(IReadOnlyList<FilaIncursion> filas) => filas.Count == 0 ? IncursionesTextos.Ninguna : IncursionesTextos.Resumen(filas.Count, filas.Count(f => f.Variocolor));
}
