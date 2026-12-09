// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Buscador;

/// <summary>
/// El índice de «¿Dónde se edita…?» (1.3.0): se escribe una cosa del juego («medalla», «dinero», «estrellas», el nombre de un objeto o de un desafío) y se llega al editor donde se cambia o a la fila de «Hacia el 100 %»
/// que la mide. Se construye sobre lo que la partida abierta ofrece de verdad (sus editores, sus específicos, sus objetivos de «Hacia el 100 %» y las pantallas de Más), nunca sobre una lista fija: lo que no aplica a este
/// juego no sale. Las palabras sueltas que la gente usa y que no están en ningún título («dinero», «tiempo de juego») van en <see cref="DondeSeEditaComun.SinonimosDeEditor"/>.
/// </summary>
public static class DondeSeEdita
{
    public static IReadOnlyList<EntradaDonde> Indice(ShellViewModel shell)
    {
        var l = new List<EntradaDonde>();
        if (shell.Sesion is not { } sesion) return l;
        var partida = shell.PartidaVm;

        // 1) Los objetivos de «Hacia el 100 %»: cada uno lleva a su pestaña de ese editor.
        l.AddRange(DondeSeEditaComun.EntradasCien(sesion.Guardado, IdiomaInterfaz.Actual.CodigoCore != "en", IdiomaInterfaz.T("Partida.Editor.cien.Titulo"), IdiomaInterfaz.T("Cien.Cumplido"), IdiomaInterfaz.T("Cien.Falta"),
            (pestana, _) => shell.AbrirEditorDePartida("cien", pestana)));

        // 2) Los editores de la partida (Entrenador, Pokédex, Eventos…) y los específicos del juego que aplican a este guardado.
        foreach (var e in partida.Editores.Concat(partida.Especificos).Where(e => e.Aplica))
        {
            var sinonimos = DondeSeEditaComun.SinonimosDeEditor.GetValueOrDefault(e.Id, string.Empty);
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

    /// <summary>Filtra el índice con lo escrito (la lógica es la compartida con el escritorio: <see cref="DondeSeEditaComun.Buscar"/>).</summary>
    public static IReadOnlyList<EntradaDonde> Buscar(IReadOnlyList<EntradaDonde> indice, string texto) => DondeSeEditaComun.Buscar(indice, texto);
}
