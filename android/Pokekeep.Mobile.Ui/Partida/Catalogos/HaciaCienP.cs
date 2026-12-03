// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Desafios;
using AutoLegalidad.Desafios.HaciaCien;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Partida.Catalogos;

/// <summary>
/// «Partida › Hacia el 100 %» (pedido de Adrian el 2-dic-2026, 9 generaciones el 3-dic): los objetivos de <see cref="CatalogoCien"/> en dos pestañas, «Estrellas de la ficha» (Gen 3-5) y «Resto del 100 %».
/// Cada objetivo enseña lo que lleva frente a lo que pide el juego, la regla del juego, dónde se edita a mano y un botón «Cumplir» (inmediato, con Deshacer como cualquier acción); cada pestaña tiene
/// además «Cumplir todo». La lógica y las reglas viven en la biblioteca compartida; aquí solo se pintan.
/// </summary>
public static class HaciaCienP
{
    private static readonly string[] Censo = ["R-CIEN"];

    private static bool Espanol => IdiomaInterfaz.Actual.CodigoCore != "en";
    private static string T(TextoDoble t) => t.Para(Espanol);
    private static string Tx(string clave) => IdiomaInterfaz.T(clave);

    public static string? NoAplica(SaveFile sav) => CatalogoCien.Para(sav).Count == 0 ? Tx("Cien.NadaQueCumplir") : null;

    public static EditorDefP? Crear(SaveFile sav)
    {
        var objetivos = CatalogoCien.Para(sav);
        if (objetivos.Count == 0)
            return null;
        var pestanas = new List<PestanaP>();
        var estrellas = objetivos.Where(o => o.Nivel == NivelCien.Estrella).ToList();
        if (estrellas.Count > 0)
            pestanas.Add(Pestana("estrellas", Tx("Cien.Estrellas"), estrellas));
        pestanas.Add(Pestana("resto", Tx("Cien.Resto"), [.. objetivos.Where(o => o.Nivel == NivelCien.Resto)]));
        return new EditorDefP("cien", Tx("Partida.Editor.cien.Titulo"), pestanas, Censo, Tx("Partida.Editor.cien.Descripcion"));
    }

    private static PestanaP Pestana(string id, string titulo, IReadOnlyList<ObjetivoCien> objetivos)
    {
        var secciones = new List<SeccionP>
        {
            new(Tx("Cien.Resumen"),
            [
                P.Info(id + ".cuenta", Tx("Cien.Estado"), c => IdiomaInterfaz.F("Cien.Cuenta", objetivos.Count(o => o.Medir(c.Sav).Cumplido), objetivos.Count)),
                P.Accion(id + ".todo", Tx("Cien.CumplirTodo"),
                    c => c.Aviso = CumplirTodo(c.Sav, objetivos),
                    motivo: c => objetivos.Any(o => o.SePuedeCumplir && !o.Medir(c.Sav).Cumplido) ? null : Tx("Cien.NadaQueCumplir"),
                    ayuda: Tx("Cien.AyudaCumplirTodo"), textoBoton: Tx("Cien.CumplirTodo"), confirmacion: Tx("Cien.ConfirmaCumplirTodo"), inmediata: true,
                    textoHistorial: _ => $"{Tx("Partida.Editor.cien.Titulo")} · {titulo} · {Tx("Cien.CumplirTodo")}"),
            ]),
        };
        secciones.AddRange(objetivos.Select(o => Seccion(id, o)));
        return new PestanaP(id, titulo, secciones);
    }

    private static SeccionP Seccion(string pestana, ObjetivoCien o)
    {
        var id = $"{pestana}.{o.Clave}";
        return new SeccionP(T(o.Nombre),
        [
            P.Info(id + ".estado", Tx("Cien.Estado"), c => Estado(o.Medir(c.Sav))),
            P.Accion(id + ".cumplir", Tx("Cien.Cumplir"),
                c => { var antes = o.Medir(c.Sav); o.Cumplir(c.Sav); c.Aviso = $"{T(o.Nombre)}: {antes.Texto} → {o.Medir(c.Sav).Texto}"; },
                motivo: c => !o.SePuedeCumplir ? Tx("Cien.SoloEnSuEditor") : o.Medir(c.Sav).Cumplido ? Tx("Cien.YaCumplido") : null,
                ayuda: T(o.Regla), textoBoton: Tx("Cien.Cumplir"), inmediata: true, detalle: _ => $"{T(o.Regla)} {Tx("Cien.DondeEditar")}: {T(o.DondeEditar)}.",
                textoHistorial: _ => $"{Tx("Cien.Cumplir")} · {T(o.Nombre)}"),
        ]);
    }

    private static string Estado(MedidaCien m) => $"{m.Texto} · {(m.Cumplido ? Tx("Cien.Cumplido") : Tx("Cien.Falta"))}";

    private static string CumplirTodo(SaveFile sav, IReadOnlyList<ObjetivoCien> objetivos)
    {
        var hechos = new List<string>();
        foreach (var o in objetivos)
        {
            if (!o.SePuedeCumplir || o.Medir(sav).Cumplido)
                continue;
            o.Cumplir(sav);
            hechos.Add(T(o.Nombre));
        }
        return $"{Tx("Cien.CumplirTodo")}: {string.Join(", ", hechos)}. {IdiomaInterfaz.F("Cien.Cuenta", objetivos.Count(x => x.Medir(sav).Cumplido), objetivos.Count)}";
    }
}
