// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Cajas;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// Una herramienta de Pokekeep del menú Herramientas de PKHeX: su nombre en el menú, su ayuda, las palabras con que se busca en «¿Dónde se edita…?», cuándo aplica a la partida y cómo se abre.
/// </summary>
/// <param name="Id">El nombre del menú sin prefijo (<c>Menu_Pokekeep</c> + Id).</param>
/// <param name="AbreFormulario">Falso si la entrada no abre una ventana de Pokekeep (abrir la carpeta del banco en el Explorador): no sale en «¿Dónde se edita…?», que lleva a pantallas.</param>
/// <param name="YaEnElMenu">Verdadero si otro parche ya la puso en el menú (Pokémon por lugar, 0115): el registro la conoce para el buscador pero no la vuelve a añadir.</param>
public sealed record HerramientaEscritorio(string Id, Func<string> TextoMenu, Func<string> TextoAyuda, string Claves, Func<SaveFile?, bool> Aplica, Action<IWin32Window?, SaveFile?> Mostrar, bool YaEnElMenu = false, bool AbreFormulario = true)
{
    /// <summary>El texto del menú en el idioma de ahora (se pide cada vez: el idioma puede cambiar con la aplicación abierta).</summary>
    public string Menu => TextoMenu();
    public string Ayuda => TextoAyuda();
    public string NombreMenu => "Menu_Pokekeep" + Id;

    /// <summary>El texto del menú sin los puntos suspensivos (el título de la entrada del buscador).</summary>
    public string Titulo => Menu.TrimEnd('…', '.');
}

/// <summary>
/// El registro de las herramientas que el escritorio tomó de Android en la 1.4.0 (paridad del tramo 10). El parche 0116 de PKHeX recorre esta lista para poner cada una en el menú Herramientas, y «¿Dónde se edita…?»
/// la usa para llevar a cada una: así hay una sola lista y la prueba abre cada entrada de verdad.
/// </summary>
public static class HerramientasEscritorio
{
    public static IReadOnlyList<HerramientaEscritorio> Todas { get; } =
    [
        new("PorLugar", () => PorLugarTextos.Menu, () => PorLugarTextos.MenuAyuda, "encuentros salvajes ruta cueva ciudad lugar donde sale pokemon wild encounters route cave location where", sav => sav is not null,
            (o, sav) => FormPorLugar.Mostrar(o, sav), YaEnElMenu: true),
        new("Feebas", () => FeebasTextos.Menu, () => FeebasTextos.MenuAyuda, "feebas pescar pesca ruta 119 monte corona fishing", FeebasEscritorio.Aplica, (o, sav) => FormFeebas.Mostrar(o, sav)),
        new("Incursiones", () => IncursionesTextos.Menu, () => IncursionesTextos.MenuAyuda, "incursiones teracristal tera raids shiny variocolor brillante semilla seed", IncursionesEscritorio.Aplica, (o, sav) => FormIncursiones.Mostrar(o, sav)),
        new("Equipo", () => EquipoTextos.Menu, () => EquipoTextos.MenuAyuda, "cobertura tipos debilidades plantillas equipo party coverage types weaknesses templates", _ => true, (o, sav) => FormCoberturaEquipo.Mostrar(o, sav)),
        new("Banco", () => BancoTextos.Menu, () => BancoTextos.MenuAyuda, "banco bancos guardar copias favoritos etiquetas papelera duplicados cajas sacar pokemon bank store save favorites tags trash duplicates boxes", _ => true, (o, sav) => FormBanco.Mostrar(o, sav)),
        new("BancoCarpeta", () => BancoTextos.MenuCarpeta, () => BancoTextos.MenuCarpetaAyuda, "carpeta del banco abrir explorador archivos pk bank folder open explorer files", _ => true, (o, _) => FormBanco.AbrirCarpetaDelBanco(o), AbreFormulario: false),
        new("Tarjeta", () => TarjetaTextos.Menu, () => TarjetaTextos.MenuAyuda, "tarjeta imagen compartir equipo png card image share party", EquipoEscritorio.TieneEquipo, (o, sav) => FormTarjetaEquipo.Mostrar(o, sav)),
    ];

    /// <summary>Lo que hace la ventana principal cuando una herramienta modifica la partida abierta (repintar sus cajas y su equipo). Lo pone el parche 0116.</summary>
    public static Action? AlModificarLaPartida { get; set; }

    /// <summary>Las que hay que añadir al menú Herramientas (todas menos las que ya están).</summary>
    public static IEnumerable<HerramientaEscritorio> ParaElMenu => Todas.Where(h => !h.YaEnElMenu);

    /// <summary>Los destinos del buscador que son herramientas de Pokekeep aplicables a esta partida.</summary>
    public static IEnumerable<DestinoEscritorio> Destinos(SaveFile? sav, IWin32Window? duenyo)
        => Todas.Where(h => h.AbreFormulario && h.Aplica(sav)).Select(h => new DestinoEscritorio(h.NombreMenu, h.Titulo, DondeSeEditaTextos.RutaHerramientas, h.Claves, () => h.Mostrar(duenyo, sav)));

    /// <summary>Un botón del editor de la partida de PKHeX (Datos del entrenador, Mochila, Pokédex…) como destino del buscador: lo que se pulsa abre el formulario real.</summary>
    public static IEnumerable<DestinoEscritorio> DeBotones(IEnumerable<Button> botones)
        => botones.Where(b => b is { Visible: true, Enabled: true } && b.Text.Length > 0).Select(b => new DestinoEscritorio(b.Name, Limpiar(b.Text), DondeSeEditaTextos.RutaEditores, string.Empty, b.PerformClick));

    /// <summary>Las entradas hoja de un menú de PKHeX (las que hacen algo) como destinos del buscador.</summary>
    public static IEnumerable<DestinoEscritorio> DeMenus(IEnumerable<ToolStripMenuItem> menus, string ruta)
    {
        foreach (var m in menus)
        {
            if (!m.Visible || !m.Enabled) continue;
            if (m.DropDownItems.Count > 0)
            {
                foreach (var d in DeMenus(m.DropDownItems.OfType<ToolStripMenuItem>(), ruta)) yield return d;
                continue;
            }
            if (m.Name is null || m.Name.StartsWith("Menu_Pokekeep", StringComparison.Ordinal) || m.Text is not { Length: > 0 } texto) continue;   // las de Pokekeep entran por el registro
            yield return new DestinoEscritorio(m.Name, Limpiar(texto), ruta, string.Empty, m.PerformClick);
        }
    }

    /// <summary>Sin el «&amp;» de los atajos de teclado ni los puntos suspensivos finales.</summary>
    public static string Limpiar(string texto) => texto.Replace("&", string.Empty).Trim().TrimEnd('…', '.').Trim();
}
