// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Desafios;
using AutoLegalidad.Desafios.HaciaCien;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Buscador;

/// <summary>Una respuesta de «¿Dónde se edita…?»: qué es, dónde está y cómo se llega (<see cref="Ir"/> lleva a la pantalla o a la fila).</summary>
public sealed record EntradaDonde(string Titulo, string Detalle, string Claves, Action Ir);

/// <summary>
/// El índice de «¿Dónde se edita…?» (1.3.0): se escribe una cosa del juego («medalla», «dinero», «estrellas», el nombre de un objeto o de un desafío) y se llega al editor donde se cambia o a la fila de «Hacia el 100 %»
/// que la mide. Se construye sobre lo que la partida abierta ofrece de verdad (sus editores, sus específicos, sus objetivos de «Hacia el 100 %» y las pantallas de Más), nunca sobre una lista fija: lo que no aplica a este
/// juego no sale. Las palabras sueltas que la gente usa y que no están en ningún título («dinero», «tiempo de juego») van en <see cref="SinonimosDeEditor"/>.
/// </summary>
public static class DondeSeEdita
{
    /// <summary>Palabras que se buscan con frecuencia y que no aparecen en el título de su editor: id del editor de Partida → palabras en español e inglés.</summary>
    internal static readonly IReadOnlyDictionary<string, string> SinonimosDeEditor = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["entrenador"] = "dinero money pokedolares pokedollars nombre name id tid sid tiempo de juego play time medallas medals insignias badges",
        ["pokedex"] = "visto vistos capturado capturados seen caught dex registro",
        ["eventos"] = "marcas flags eventos events variables constantes work",
        ["regalos"] = "regalo misterioso mystery gift tarjetas wondercard",
        ["cartas"] = "cartas cards wonder",
        ["cien"] = "estrellas stars completar 100 completo completionist",
    };

    private static string Es(TextoDoble t) => t.Para(IdiomaInterfaz.Actual.CodigoCore != "en");

    public static IReadOnlyList<EntradaDonde> Indice(ShellViewModel shell)
    {
        var l = new List<EntradaDonde>();
        if (shell.Sesion is not { } sesion) return l;
        var partida = shell.PartidaVm;

        // 1) Los objetivos de «Hacia el 100 %»: cada uno lleva a su pestaña de ese editor.
        foreach (var o in CatalogoCien.Para(sesion.Guardado))
        {
            var pestana = o.Nivel == NivelCien.Estrella ? "estrellas" : "resto";
            string medida;
            try { var m = o.Medir(sesion.Guardado); medida = $"{m.Texto} · {IdiomaInterfaz.T(m.Cumplido ? "Cien.Cumplido" : "Cien.Falta")}"; }
            catch (Exception ex) when (ex is IndexOutOfRangeException or ArgumentException or InvalidOperationException) { medida = IdiomaInterfaz.T("Cien.Falta"); }
            l.Add(new EntradaDonde(Es(o.Nombre), $"{IdiomaInterfaz.T("Partida.Editor.cien.Titulo")} · {medida}",
                $"{o.Nombre.Es} {o.Nombre.En} {o.Regla.Es} {o.Regla.En} {o.DondeEditar.Es} {o.DondeEditar.En} {SinonimosDeEditor["cien"]}",
                () => shell.AbrirEditorDePartida("cien", pestana)));
        }

        // 2) Los editores de la partida (Entrenador, Pokédex, Eventos…) y los específicos del juego que aplican a este guardado.
        foreach (var e in partida.Editores.Concat(partida.Especificos).Where(e => e.Aplica))
        {
            var sinonimos = SinonimosDeEditor.GetValueOrDefault(e.Id, string.Empty);
            var id = e.Id;
            var ruta = id.StartsWith("esp:", StringComparison.Ordinal) ? IdiomaInterfaz.T("Donde.EspecificosJuego") : IdiomaInterfaz.T("Nav.Partida");
            l.Add(new EntradaDonde(e.Titulo, $"{ruta} · {e.Descripcion}", sinonimos + " " + e.Descripcion, () => shell.AbrirEditorDePartida(id, null)));
        }

        // 3) Las páginas de la barra de abajo y las pantallas de Más (Ajustes, Historial, Banco, herramientas…).
        l.Add(new EntradaDonde(IdiomaInterfaz.T("Nav.Pokemon"), IdiomaInterfaz.T("Donde.Pokemon"), "caja cajas box boxes equipo party pc casilla slot editar pokemon", () => shell.IrADestino(Destino.Pokemon)));
        l.Add(new EntradaDonde(IdiomaInterfaz.T("Nav.Mochila"), IdiomaInterfaz.T("Donde.Mochila"), "objeto objetos item items bolsa bolsillo bag pocket cantidad quantity", () => shell.IrADestino(Destino.Mochila)));
        l.Add(new EntradaDonde(IdiomaInterfaz.T("Nav.Libreria"), IdiomaInterfaz.T("Donde.Libreria"), "evento eventos catalogo catalog añadir add generar", () => shell.IrADestino(Destino.Libreria)));
        foreach (var m in shell.MenuMas.Where(m => m.Accionable))
        {
            var comando = m.Comando!;
            l.Add(new EntradaDonde(m.Titulo, $"{IdiomaInterfaz.T("Nav.Mas")} · {m.Descripcion}", m.Descripcion, () => { shell.IrADestino(Destino.Mas); comando.Execute(null); }));
        }
        return l;
    }

    /// <summary>
    /// Filtra el índice con lo escrito: cada palabra tiene que aparecer (sin tildes ni mayúsculas) en el título, el detalle o las palabras clave; primero las que empiezan por lo escrito y los títulos que lo contienen.
    /// Sin texto devuelve todo en el orden del índice.
    /// </summary>
    public static IReadOnlyList<EntradaDonde> Buscar(IReadOnlyList<EntradaDonde> indice, string texto)
    {
        var palabras = SelectorHojaViewModel.Normalizar(texto.Trim()).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (palabras.Length == 0) return indice;
        int Puntos(EntradaDonde e)
        {
            var titulo = SelectorHojaViewModel.Normalizar(e.Titulo);
            var todo = titulo + " " + SelectorHojaViewModel.Normalizar(e.Detalle) + " " + SelectorHojaViewModel.Normalizar(e.Claves);
            if (!palabras.All(todo.Contains)) return -1;
            return titulo.StartsWith(palabras[0], StringComparison.Ordinal) ? 0 : palabras.All(titulo.Contains) ? 1 : 2;
        }
        return [.. indice.Select(e => (e, p: Puntos(e))).Where(x => x.p >= 0).OrderBy(x => x.p).Select(x => x.e)];
    }
}
