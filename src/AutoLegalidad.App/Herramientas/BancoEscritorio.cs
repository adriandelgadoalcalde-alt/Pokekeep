// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Diagnostics;
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Portable;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos del banco propio (X38 en Android, 1.4.0 en el escritorio): los de Android, en castellano y en inglés.</summary>
public static class BancoTextos
{
    public static string Menu => AppIdioma.T("Banco de Pokémon…", "Pokémon bank…");
    public static string MenuAyuda => AppIdioma.T("Tu banco propio, fuera de cualquier partida: guarda copias con etiquetas, favoritos, cajas con nombre y papelera, y sácalas a la partida abierta", "Your own bank, outside any save: keep copies with tags, favorites, named boxes and a trash, and take them out to the open save");
    public static string MenuCarpeta => AppIdioma.T("Abrir carpeta del banco", "Open the bank folder");
    public static string MenuCarpetaAyuda => AppIdioma.T("Abre en el Explorador la carpeta donde están los archivos del banco", "Opens the folder with the bank's files in Explorer");
    public static string Titulo => AppIdioma.T("Banco de Pokémon", "Pokémon bank");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string Cancelar => AppIdioma.T("Cancelar", "Cancel");
    public static string Aceptar => AppIdioma.T("Aceptar", "OK");
    public static string Ninguno => AppIdioma.T("(ninguno)", "(none)");

    // ---- Dónde está ----
    public static string Ubicacion(string carpeta) => AppIdioma.F("Carpeta del banco: {0}", "Bank folder: {0}", carpeta);
    public static string AvisoCopiable => AppIdioma.T("Cada Pokémon es un archivo estándar (.pk*) y el índice un JSON: la carpeta se puede copiar entre el PC y el móvil y se abre igual en los dos.", "Each Pokémon is a standard file (.pk*) and the index is a JSON: the folder can be copied between the PC and the phone and opens the same in both.");
    public static string CarpetaNoAbre(string carpeta) => AppIdioma.F("No se ha podido abrir la carpeta del banco: {0}", "The bank folder could not be opened: {0}", carpeta);

    // ---- Filtros ----
    public static string Buscar => AppIdioma.T("Buscar", "Search");
    public static string EtiquetaTodas => AppIdioma.T("Todas las etiquetas", "Any tag");
    public static string CajaTodas => AppIdioma.T("Todas las cajas", "Any box");
    public static string CajaSin => AppIdioma.T("Sin caja", "No box");
    public static string SoloFavoritos => AppIdioma.T("Solo favoritos", "Favorites only");
    public static string VerPapelera => AppIdioma.T("Ver la papelera", "Show the trash");
    public static string Orden => AppIdioma.T("Orden", "Order");
    public static string OrdenReciente => AppIdioma.T("Más reciente", "Most recent");
    public static string OrdenPokedex => AppIdioma.T("Pokédex", "Pokédex");
    public static string OrdenNombre => AppIdioma.T("Nombre", "Name");
    public static string OrdenNivel => AppIdioma.T("Nivel", "Level");
    public static string LegalCualquiera => AppIdioma.T("Cualquier legalidad", "Any legality");
    public static string LegalSi => AppIdioma.T("Solo legales", "Legal only");
    public static string LegalNo => AppIdioma.T("Solo ilegales", "Illegal only");

    // ---- Lista ----
    public static string ColFavorito => AppIdioma.T("Fav.", "Fav.");
    public static string ColPokemon => AppIdioma.T("Pokémon", "Pokémon");
    public static string ColNivel => AppIdioma.T("Nv.", "Lv.");
    public static string ColJuego => AppIdioma.T("Juego de origen", "Origin game");
    public static string ColLegal => AppIdioma.T("Legalidad", "Legality");
    public static string ColEtiquetas => AppIdioma.T("Etiquetas", "Tags");
    public static string ColCaja => AppIdioma.T("Caja", "Box");
    public static string ColGuardado => AppIdioma.T("Guardado", "Saved");
    public static string Favorito => AppIdioma.T("★", "★");
    public static string Legal => AppIdioma.T("Legal", "Legal");
    public static string Ilegal => AppIdioma.T("Ilegal", "Illegal");
    public static string SinAnalizar => AppIdioma.T("Sin analizar", "Not analyzed");
    public static string Huevo => AppIdioma.T("Huevo", "Egg");
    public static string Variocolor => AppIdioma.T("variocolor", "shiny");
    public static string Vacio => AppIdioma.T("El banco está vacío. Guarda Pokémon de la partida abierta o añade archivos .pk*.", "The bank is empty. Save Pokémon from the open save or add .pk* files.");
    public static string SinCoincidencias => AppIdioma.T("Ningún Pokémon coincide con los filtros.", "No Pokémon matches the filters.");
    public static string PapeleraVacia => AppIdioma.T("La papelera está vacía.", "The trash is empty.");
    public static string Resumen(int activos, int papelera, int mostrados)
        => AppIdioma.F("{0} en el banco · {1} en la papelera · se muestran {2}", "{0} in the bank · {1} in the trash · showing {2}", activos, papelera, mostrados);

    // ---- Acciones sobre lo elegido ----
    public static string Favoritos => AppIdioma.T("Favorito sí/no", "Toggle favorite");
    public static string FavoritosAyuda => AppIdioma.T("Marca o desmarca como favoritos los Pokémon elegidos", "Marks or unmarks the chosen Pokémon as favorites");
    public static string Etiquetar => AppIdioma.T("Etiquetas…", "Tags…");
    public static string EtiquetarAyuda => AppIdioma.F("Añade o quita etiquetas a lo elegido (hasta {0} por Pokémon)", "Add or remove tags on the chosen ones (up to {0} per Pokémon)", BancoPokemon.MaxEtiquetas);
    public static string AlaPapelera => AppIdioma.T("A la papelera", "To the trash");
    public static string AlaPapeleraAyuda => AppIdioma.T("Quita lo elegido de la lista sin borrar el archivo: se puede restaurar", "Takes the chosen ones off the list without deleting the file: they can be restored");
    public static string Restaurar => AppIdioma.T("Restaurar", "Restore");
    public static string VaciarPapelera => AppIdioma.T("Vaciar la papelera…", "Empty the trash…");
    public static string Duplicados => AppIdioma.T("Duplicados…", "Duplicates…");
    public static string DuplicadosAyuda => AppIdioma.T("Busca Pokémon repetidos: idénticos o versiones del mismo", "Looks for repeated Pokémon: identical ones or versions of the same one");
    public static string MeterEnCaja => AppIdioma.T("Meter en la caja", "Put in the box");
    public static string MeterEnCajaAyuda => AppIdioma.T("Mete lo elegido en la caja que está elegida en el filtro de cajas", "Puts the chosen ones in the box that is selected in the box filter");
    public static string SacarDeCaja => AppIdioma.T("Sacar de su caja", "Take out of its box");
    public static string NuevaCaja => AppIdioma.T("Nueva caja…", "New box…");
    public static string RenombrarCaja => AppIdioma.T("Renombrar caja…", "Rename box…");
    public static string BorrarCaja => AppIdioma.T("Borrar caja", "Delete box");
    public static string BorrarCajaAyuda => AppIdioma.T("Quita la caja elegida en el filtro; sus Pokémon quedan sin caja, no se borra ninguno", "Removes the box selected in the filter; its Pokémon stay without a box, none is deleted");
    public static string ConfirmarBorrarCaja(string caja) => AppIdioma.F("¿Borrar la caja «{0}»? Sus Pokémon quedan sin caja; no se borra ninguno.", "Delete the box “{0}”? Its Pokémon stay without a box; none is deleted.", caja);
    public static string ConfirmarVaciar(int n) => n == 1
        ? AppIdioma.T("¿Borrar para siempre el archivo de 1 Pokémon de la papelera? No se puede deshacer.", "Delete the file of 1 Pokémon in the trash for good? This can't be undone.")
        : AppIdioma.F("¿Borrar para siempre los archivos de {0} Pokémon de la papelera? No se puede deshacer.", "Delete the files of {0} Pokémon in the trash for good? This can't be undone.", n);
    public static string ElijaCaja => AppIdioma.T("Elige una caja concreta en el filtro de cajas.", "Pick a specific box in the box filter.");
    public static string NombreCajaTitulo => AppIdioma.T("Nombre de la caja", "Box name");
    public static string NombreCajaEtiqueta => AppIdioma.T("Nombre de la caja del banco", "Name of the bank box");
    public static string ColocadoEnCaja(int n, string caja) => AppIdioma.F("{0} en la caja «{1}».", "{0} in the box “{1}”.", n, caja);
    public static string SinCajaAhora(int n) => AppIdioma.F("{0} sin caja.", "{0} without a box.", n);
    public static string HechoFavoritos(int n, bool favorito) => favorito ? AppIdioma.F("{0} marcados como favoritos.", "{0} marked as favorites.", n) : AppIdioma.F("{0} ya no son favoritos.", "{0} are no longer favorites.", n);
    public static string HechoPapelera(int n) => AppIdioma.F("{0} enviados a la papelera.", "{0} sent to the trash.", n);
    public static string HechoRestaurados(int n) => AppIdioma.F("{0} restaurados.", "{0} restored.", n);
    public static string HechoBorrados(int borrados, int fallos) => fallos == 0 ? AppIdioma.F("{0} borrados para siempre.", "{0} deleted for good.", borrados) : AppIdioma.F("{0} borrados para siempre; {1} no se han podido borrar.", "{0} deleted for good; {1} could not be deleted.", borrados, fallos);
    public static string Error(string motivo) => AppIdioma.F("No se ha podido: {0}", "It couldn't be done: {0}", motivo);

    // ---- Etiquetas ----
    public static string EtiquetasTitulo => AppIdioma.T("Etiquetas del banco", "Bank tags");
    public static string EtiquetasAnadir => AppIdioma.T("Etiquetas que añadir (separadas por comas)", "Tags to add (separated by commas)");
    public static string EtiquetasQuitar => AppIdioma.T("Marca las que quieres quitar de lo elegido", "Tick the ones to remove from the chosen ones");
    public static string EtiquetasSinNinguna => AppIdioma.T("Lo elegido no lleva ninguna etiqueta.", "The chosen ones carry no tags.");
    public static string HechoEtiquetas(int n) => AppIdioma.F("Etiquetas cambiadas en {0} Pokémon.", "Tags changed on {0} Pokémon.", n);

    // ---- Guardar de la partida ----
    public static string DeLaPartida => AppIdioma.T("Con la partida abierta", "With the open save");
    public static string GrupoElegido => AppIdioma.T("Con lo elegido en la lista", "With what is chosen in the list");
    public static string GrupoCajas => AppIdioma.T("Cajas con nombre", "Named boxes");
    public static string OrigenEquipo => AppIdioma.T("El equipo", "The party");
    public static string OrigenTodas => AppIdioma.T("Todas las cajas", "All boxes");
    public static string OrigenCaja(int n) => AppIdioma.F("Caja {0}", "Box {0}", n);
    public static string GuardarCopia => AppIdioma.T("Guardar copia en el banco", "Save a copy in the bank");
    public static string GuardarCopiaAyuda => AppIdioma.T("Copia lo de ese sitio al banco; la partida no se toca", "Copies what is there to the bank; the save is not touched");
    public static string MoverAlBanco => AppIdioma.T("Mover al banco", "Move to the bank");
    public static string MoverAlBancoAyuda => AppIdioma.T("Copia al banco y quita de la partida solo lo que ya está a salvo en el banco", "Copies to the bank and removes from the save only what is already safe in the bank");
    public static string ConfirmarMover(int n) => AppIdioma.F("Se quitarán de la partida los {0} Pokémon que queden a salvo en el banco. La partida se modifica: guárdala para conservar el cambio. ¿Seguir?", "The {0} Pokémon that end up safe in the bank will be removed from the save. The save is modified: save it to keep the change. Continue?", n);
    public static string SinPartida => AppIdioma.T("Abre una partida para guardar Pokémon en el banco o sacarlos a ella.", "Open a save to store Pokémon in the bank or take them out to it.");
    public static string PartidaSinCajas => AppIdioma.T("Esta partida no tiene cajas.", "This save has no boxes.");
    public static string NadaQueGuardar => AppIdioma.T("No hay ningún Pokémon en ese sitio.", "There is no Pokémon there.");
    public static string InformeGuardado(ResumenGuardadoBanco r)
    {
        var partes = new List<string>();
        if (r.Guardados > 0) partes.Add(AppIdioma.F("{0} guardados", "{0} saved", r.Guardados));
        if (r.YaEstaban > 0) partes.Add(AppIdioma.F("{0} ya estaban", "{0} were already there", r.YaEstaban));
        if (r.Recuperados > 0) partes.Add(AppIdioma.F("{0} recuperados de la papelera", "{0} brought back from the trash", r.Recuperados));
        if (r.Quitados > 0) partes.Add(AppIdioma.F("{0} quitados de la partida", "{0} removed from the save", r.Quitados));
        if (r.NoQuitados > 0) partes.Add(AppIdioma.F("{0} no se han podido quitar de la partida", "{0} could not be removed from the save", r.NoQuitados));
        if (r.Fallos > 0) partes.Add(AppIdioma.F("{0} con fallo ({1})", "{0} failed ({1})", r.Fallos, r.Motivo ?? "?"));
        return partes.Count == 0 ? NadaQueGuardar : string.Join(" · ", partes) + ".";
    }

    // ---- Añadir archivos ----
    public static string AnadirArchivos => AppIdioma.T("Añadir archivos…", "Add files…");
    public static string AnadirArchivosAyuda => AppIdioma.T("Guarda en el banco archivos .pk* sueltos (una copia; el original no se toca)", "Stores loose .pk* files in the bank (a copy; the original is not touched)");
    public static string FiltroArchivos => AppIdioma.T("Pokémon (*.pk*;*.ck3;*.xk3;*.bk4;*.rk4;*.sk2;*.pb7;*.pa8;*.pb8;*.pa9)|*.pk*;*.ck3;*.xk3;*.bk4;*.rk4;*.sk2;*.pb7;*.pa8;*.pb8;*.pa9|Todos los archivos|*.*", "Pokémon (*.pk*;*.ck3;*.xk3;*.bk4;*.rk4;*.sk2;*.pb7;*.pa8;*.pb8;*.pa9)|*.pk*;*.ck3;*.xk3;*.bk4;*.rk4;*.sk2;*.pb7;*.pa8;*.pb8;*.pa9|All files|*.*");
    public static string ArchivoNoValido(string nombre) => AppIdioma.F("«{0}» no se puede leer como un Pokémon.", "“{0}” can't be read as a Pokémon.", nombre);

    // ---- Duplicados ----
    public static string DuplicadosTitulo => AppIdioma.T("Duplicados del banco", "Bank duplicates");
    public static string DuplicadosIdenticos => AppIdioma.T("Idénticos (la misma copia guardada dos veces)", "Identical (the same copy saved twice)");
    public static string DuplicadosVersiones => AppIdioma.T("Versiones del mismo Pokémon (guardado antes y después de cambiarlo)", "Versions of the same Pokémon (saved before and after changing it)");
    public static string DuplicadosNinguno => AppIdioma.T("No hay Pokémon repetidos en el banco.", "There are no repeated Pokémon in the bank.");
    public static string DuplicadosExplicacion => AppIdioma.T("De cada grupo de idénticos se conserva el favorito o, si no hay, el más antiguo. Las versiones del mismo Pokémon no se tocan: tú decides cuál queda.", "From each group of identical ones the favorite is kept or, if there is none, the oldest. Versions of the same Pokémon are not touched: you decide which one stays.");
    public static string MandarSobrantes(int n) => AppIdioma.F("Mandar {0} sobrantes a la papelera", "Send {0} extras to the trash", n);
    public static string GrupoIdenticos(int n) => AppIdioma.F("Idénticos ({0})", "Identical ({0})", n);
    public static string GrupoVersiones(int n) => AppIdioma.F("Versiones del mismo ({0})", "Versions of the same one ({0})", n);

    // ---- Sacar a la partida ----
    public static string Sacar => AppIdioma.T("Sacar a la partida…", "Take out to the save…");
    public static string SacarAyuda => AppIdioma.T("Convierte lo elegido al formato de la partida abierta y lo coloca en casillas vacías de las cajas, sin sustituir nada", "Converts the chosen ones to the open save's format and places them in empty box slots, replacing nothing");
    public static string SacarTitulo => AppIdioma.T("Sacar a la partida", "Take out to the save");
    public static string SacarColocar => AppIdioma.T("Colocar en la partida", "Place in the save");
    public static string SacarColPokemon => AppIdioma.T("Pokémon", "Pokémon");
    public static string SacarColDestino => AppIdioma.T("Dónde irá", "Where it goes");
    public static string SacarColLegal => AppIdioma.T("Veredicto del Core", "Core verdict");
    public static string SacarColAvisos => AppIdioma.T("Avisos", "Warnings");
    public static string SacarNadaElegido => AppIdioma.T("Elige primero algún Pokémon del banco.", "Pick some Pokémon from the bank first.");
    public static string SacarResumen(int colocables, int noColocados, int libres) => AppIdioma.F("{0} se colocarán en casillas vacías de las cajas, {1} no se pueden colocar. Casillas vacías ahora: {2}. Nada se sustituye.", "{0} will go into empty box slots, {1} can't be placed. Empty slots now: {2}. Nothing is replaced.", colocables, noColocados, libres);
    public static string SacarIlegales(int n) => AppIdioma.F("{0} no son legales según el Core: se colocan tal cual están. Puedes legalizarlos después con «Legalizar automáticamente».", "{0} are not legal according to the Core: they are placed as they are. You can legalize them afterwards with “Legalize automatically”.", n);
    public static string SacarHecho(int colocados, int omitidos) => omitidos == 0
        ? AppIdioma.F("{0} colocados en la partida. La partida se ha modificado: guárdala para conservar el cambio.", "{0} placed in the save. The save was modified: save it to keep the change.", colocados)
        : AppIdioma.F("{0} colocados en la partida y {1} se han saltado. La partida se ha modificado: guárdala para conservar el cambio.", "{0} placed in the save and {1} were skipped. The save was modified: save it to keep the change.", colocados, omitidos);
    public static string SacarNadaColocado => AppIdioma.T("No se ha colocado ningún Pokémon. La partida no ha cambiado.", "No Pokémon was placed. The save did not change.");
    public static string NoExisteEnElJuego => AppIdioma.T("no existe en este juego", "it doesn’t exist in this game");
    public static string NoSePuedeConvertir(string detalle) => AppIdioma.F("no se puede convertir a este juego ({0})", "it can’t be converted to this game ({0})", detalle);
    public static string SinSitio => AppIdioma.T("no hay ninguna casilla libre", "there is no free slot");
    public static string CasillaYaOcupada => AppIdioma.T("la casilla ya no está vacía", "the slot is no longer empty");
    public static string NoSeHaPodidoEscribir => AppIdioma.T("no se ha podido escribir en la casilla", "it could not be written to the slot");
    public static string NoSeColoca => AppIdioma.T("no se coloca", "not placed");

    // ---- Completar el juego (I-07) ----
    public static string CompletarDelBanco(int n) => n == 1
        ? AppIdioma.T("1 de lo que falta ya está en tu banco.", "1 of what is missing is already in your bank.")
        : AppIdioma.F("{0} de lo que falta ya están en tu banco.", "{0} of what is missing are already in your bank.", n);
    public static string CompletarTraer => AppIdioma.T("Traerlos del banco…", "Bring them from the bank…");
    public static string CompletarTraerAyuda => AppIdioma.T("Abre «Sacar a la partida» del banco con esos Pokémon elegidos: ves la conversión, el veredicto del Core y la casilla de cada uno antes de colocar nada. Al volver, el plan se recalcula.", "Opens the bank's “Take out to the save” with those Pokémon chosen: you see each one's conversion, the Core's verdict and its slot before anything is placed. When you come back the plan is recalculated.");
}

/// <summary>De dónde de la partida abierta se guardan Pokémon en el banco.</summary>
public enum OrigenGuardadoBanco { Equipo, Caja, TodasLasCajas }

/// <summary>Qué pasó al guardar Pokémon de la partida en el banco (los mismos números que <c>InformeGuardadoBanco</c> de Android).</summary>
public sealed record ResumenGuardadoBanco(int Guardados, int YaEstaban, int Recuperados, int Fallos, int Quitados, int NoQuitados, string? Motivo)
{
    public int EnElBanco => Guardados + YaEstaban + Recuperados;
    public bool Limpio => Fallos == 0 && NoQuitados == 0;
}

public enum DestinoSacarBanco { Caja, NoSeColoca }

/// <summary>Qué pasará con un Pokémon del banco al sacarlo a la partida: ya en el formato de la partida, con el veredicto del Core, la casilla vacía que le toca (o por qué no se coloca) y los avisos de compatibilidad.</summary>
public sealed record ItemSacarBanco(EntradaBanco Entrada, string Nombre, PKM? Pokemon, EstadoLegalBanco Veredicto, string InformeLegal, DestinoSacarBanco Destino, ISlotInfo? Casilla, string? Motivo, IReadOnlyList<string> Avisos)
{
    public bool Colocable => Destino == DestinoSacarBanco.Caja && Pokemon is not null && Casilla is not null;
    public bool Ilegal => Colocable && Veredicto == EstadoLegalBanco.Ilegal;
    public string DescripcionCasilla => Casilla is null ? string.Empty : AplicadorPlantillaEscritorio.Describir(Casilla);
}

public sealed record PlanSacarBanco(IReadOnlyList<ItemSacarBanco> Items, int CasillasLibres, string? Bloqueo = null)
{
    public int Colocables => Items.Count(i => i.Colocable);
    public int NoColocados => Items.Count(i => !i.Colocable);
    public int Ilegales => Items.Count(i => i.Ilegal);
    public bool Aplicable => Bloqueo is null && Colocables > 0;
}

public sealed record ResultadoSacarBanco(IReadOnlyList<EntradaBanco> Colocados, IReadOnlyList<(EntradaBanco Entrada, string Motivo)> Omitidos);

/// <summary>
/// El banco propio en el escritorio (1.4.0): la misma lógica y el mismo formato de carpeta que el de Android (<see cref="BancoPokemon"/>, en <c>AutoLegalidad.Compartido</c>), con una carpeta normal en lugar del
/// selector de Android: <c>banco\</c> junto a <c>PKHeX.exe</c> (si ahí no se puede escribir, <c>%LOCALAPPDATA%\Pokekeep\banco</c>, como los registros de la ADR 0040). Un banco copiado del móvil al PC, o al revés, se abre
/// igual. Privacidad: el banco lleva Pokémon del usuario con su entrenador; la carpeta está en <c>.gitignore</c>, nunca va en el ZIP del portable y <c>auditar-privacidad.ps1</c> la vigila.
/// </summary>
public static class BancoEscritorio
{
    public const string NombreCarpeta = "banco";

    /// <summary>Quien abre una carpeta en el Explorador. Se sustituye en las pruebas para no abrir ninguna ventana.</summary>
    public static Func<string, bool> AbridorCarpeta { get; set; } = AbrirEnElExplorador;

    private static bool _preparado;

    /// <summary>Enchufa al banco compartido lo que depende del escritorio: el idioma de sus mensajes y el nombre de cada edición. Es idempotente.</summary>
    public static void Preparar()
    {
        if (_preparado) return;
        _preparado = true;
        MensajesBanco.Ingles = () => AppIdioma.Ingles;
        FichaBanco.NombreDeJuego = v => { try { return GameInfo.GetVersionName(v); } catch (Exception ex) when (ex is IndexOutOfRangeException or ArgumentException) { return v.ToString(); } };
    }

    /// <summary>
    /// La carpeta del banco: <c>banco\</c> junto al ejecutable (<paramref name="raiz"/>) si se puede escribir en ella; si no, <paramref name="alternativa"/> (por defecto <c>%LOCALAPPDATA%\Pokekeep\banco</c>).
    /// En desarrollo y pruebas (no en el paquete), la variable <c>POKEKEEP_BANCO_DIR</c> fija la carpeta.
    /// </summary>
    public static string CarpetaDelBanco(string? raiz = null, string? alternativa = null)
    {
#if !POKEKEEP_PORTABLE
        if (raiz is null && Environment.GetEnvironmentVariable("POKEKEEP_BANCO_DIR") is { Length: > 0 } fija) return fija;
#endif
        var preferida = Path.Combine(raiz ?? PortableMode.Root, NombreCarpeta);
        if (SePuedeEscribir(preferida)) return preferida;
        return alternativa ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Pokekeep", NombreCarpeta);
    }

    private static bool SePuedeEscribir(string carpeta)
    {
        var prueba = Path.Combine(carpeta, ".prueba-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            Directory.CreateDirectory(carpeta);
            File.WriteAllBytes(prueba, []);
            File.Delete(prueba);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return false; }
    }

    /// <summary>Un banco sobre esa carpeta (por defecto la de <see cref="CarpetaDelBanco"/>), ya cargado.</summary>
    public static BancoPokemon Abrir(string? carpeta = null)
    {
        Preparar();
        var banco = new BancoPokemon(new DepositoBancoCarpeta(carpeta ?? CarpetaDelBanco(), privado: false));
        banco.Cargar();
        return banco;
    }

    /// <summary>
    /// El banco del usuario si ya existe (la carpeta preferida o la alternativa tiene algo), sin crear nada: «Completar el juego» solo lo MIRA, y quien nunca ha usado el banco no ve carpetas nuevas. Null si no hay banco.
    /// </summary>
    public static BancoPokemon? AbrirSiExiste(string? raiz = null, string? alternativa = null)
    {
        var candidatas = new List<string>();
#if !POKEKEEP_PORTABLE
        if (raiz is null && Environment.GetEnvironmentVariable("POKEKEEP_BANCO_DIR") is { Length: > 0 } fija) candidatas.Add(fija);
#endif
        candidatas.Add(Path.Combine(raiz ?? PortableMode.Root, NombreCarpeta));
        candidatas.Add(alternativa ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Pokekeep", NombreCarpeta));
        foreach (var c in candidatas)
            if (Directory.Exists(c) && Directory.EnumerateFileSystemEntries(c).Any(e => !Path.GetFileName(e).StartsWith('.')))
                return Abrir(c);
        return null;
    }

    /// <summary>Abre la carpeta del banco en el Explorador (la crea si no existe). Devuelve falso si no se ha podido.</summary>
    public static bool AbrirCarpeta(string? carpeta = null)
    {
        carpeta ??= CarpetaDelBanco();
        try { Directory.CreateDirectory(carpeta); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        return AbridorCarpeta(carpeta);
    }

    private static bool AbrirEnElExplorador(string carpeta)
    {
        try { Process.Start(new ProcessStartInfo(carpeta) { UseShellExecute = true }); return true; }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { return false; }
    }

    // ---------------------------------------------------------------------------------------------------------------- guardar de la partida
    /// <summary>Las casillas con Pokémon del sitio elegido de la partida, con una COPIA de cada uno (las vacías se saltan).</summary>
    public static IReadOnlyList<(ISlotInfo Casilla, PKM Pokemon)> Leer(SaveFile sav, OrigenGuardadoBanco origen, int caja = 0)
    {
        var r = new List<(ISlotInfo, PKM)>();
        void Poner(ISlotInfo info) { var pk = info.Read(sav); if (pk.Species != 0) r.Add((info, pk.Clone())); }
        switch (origen)
        {
            case OrigenGuardadoBanco.Equipo:
                if (sav.HasParty) for (var i = 0; i < Math.Min(6, sav.PartyCount); i++) Poner(new SlotInfoParty(i));
                break;
            case OrigenGuardadoBanco.Caja:
                if (sav.HasBox && caja >= 0 && caja < sav.BoxCount) for (var s = 0; s < sav.BoxSlotCount; s++) Poner(new SlotInfoBox(caja, s, sav));
                break;
            default:
                if (sav.HasBox) for (var b = 0; b < sav.BoxCount; b++) for (var s = 0; s < sav.BoxSlotCount; s++) Poner(new SlotInfoBox(b, s, sav));
                break;
        }
        return r;
    }

    /// <summary>
    /// «Guardar copia en el banco» y «Mover al banco» (X38): copia los Pokémon al banco; copiar NUNCA toca la partida. Mover quita de la partida SOLO los que ya están a salvo en el banco (y nunca deja el equipo sin
    /// ningún Pokémon que no sea un huevo): si uno no se pudo guardar, se queda donde estaba.
    /// </summary>
    public static ResumenGuardadoBanco Guardar(SaveFile sav, BancoPokemon banco, IReadOnlyList<(ISlotInfo Casilla, PKM Pokemon)> origen, bool mover)
    {
        if (origen.Count == 0) return new ResumenGuardadoBanco(0, 0, 0, 0, 0, 0, BancoTextos.NadaQueGuardar);
        var resultados = banco.Guardar([.. origen.Select(o => o.Pokemon)]);
        var motivo = resultados.FirstOrDefault(r => r.Tipo == TipoGuardado.Fallo)?.Motivo;
        int quitados = 0, noQuitados = 0;
        if (mover)
        {
            var aQuitar = new List<ISlotInfo>();
            for (var i = 0; i < origen.Count; i++)
            {
                if (!resultados[i].Correcto) continue;   // sin copia a salvo, no se quita
                if (!origen[i].Casilla.CanWriteTo(sav)) { noQuitados++; continue; }
                aQuitar.Add(origen[i].Casilla);
            }
            // Como EditorCasillas.Borrar de Android: el equipo se comprueba en conjunto. Si con lo que sale no quedara ningún Pokémon capaz de combatir, los que combaten se quedan (los huevos sí salen).
            var enEquipo = aQuitar.OfType<SlotInfoParty>().OrderByDescending(p => p.Slot).ToList();
            var capacesQueQuedan = 0;
            for (var i = 0; i < Math.Min(6, sav.HasParty ? sav.PartyCount : 0); i++)
            {
                var pk = sav.GetPartySlotAtIndex(i);
                if (pk.Species != 0 && !pk.IsEgg && enEquipo.All(x => x.Slot != i)) capacesQueQuedan++;
            }
            var protegerEquipo = enEquipo.Count > 0 && capacesQueQuedan == 0;
            foreach (var p in aQuitar.OfType<SlotInfoBox>())
            {
                if (p.WriteTo(sav, sav.BlankPKM, EntityImportSettings.Verbatim)) quitados++; else noQuitados++;
            }
            foreach (var p in enEquipo)
            {
                var pk = sav.GetPartySlotAtIndex(p.Slot);
                if (protegerEquipo && !pk.IsEgg) { noQuitados++; continue; }
                if (p.WriteTo(sav, sav.BlankPKM, EntityImportSettings.Verbatim)) quitados++; else noQuitados++;
            }
        }
        return new ResumenGuardadoBanco(resultados.Count(r => r.Tipo == TipoGuardado.Guardado), resultados.Count(r => r.Tipo == TipoGuardado.YaEstaba), resultados.Count(r => r.Tipo == TipoGuardado.Recuperado),
            resultados.Count(r => r.Tipo == TipoGuardado.Fallo), quitados, noQuitados, motivo);
    }

    /// <summary>
    /// Añade al banco archivos <c>.pk*</c> sueltos (una copia de cada uno; los originales no se tocan). Devuelve los que no se han podido leer como un Pokémon.
    /// </summary>
    public static (ResumenGuardadoBanco Resumen, IReadOnlyList<string> Ilegibles) AnadirArchivos(BancoPokemon banco, IEnumerable<string> rutas)
    {
        var pokemon = new List<PKM>(); var ilegibles = new List<string>();
        foreach (var ruta in rutas)
        {
            byte[] bytes;
            try { bytes = File.ReadAllBytes(ruta); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { ilegibles.Add(Path.GetFileName(ruta)); continue; }
            var pk = FichaBanco.Leer(bytes, Path.GetExtension(ruta));
            if (pk is null) ilegibles.Add(Path.GetFileName(ruta)); else pokemon.Add(pk);
        }
        if (pokemon.Count == 0) return (new ResumenGuardadoBanco(0, 0, 0, 0, 0, 0, BancoTextos.NadaQueGuardar), ilegibles);
        var resultados = banco.Guardar(pokemon);
        return (new ResumenGuardadoBanco(resultados.Count(r => r.Tipo == TipoGuardado.Guardado), resultados.Count(r => r.Tipo == TipoGuardado.YaEstaba), resultados.Count(r => r.Tipo == TipoGuardado.Recuperado),
            resultados.Count(r => r.Tipo == TipoGuardado.Fallo), 0, 0, resultados.FirstOrDefault(r => r.Tipo == TipoGuardado.Fallo)?.Motivo), ilegibles);
    }

    // ---------------------------------------------------------------------------------------------------------------- sacar a la partida
    /// <summary>
    /// «Sacar a la partida» (X38): cada Pokémon del banco se convierte al formato de la partida abierta con el Core (la misma conversión y las mismas comprobaciones que Android), pasa por el análisis de legalidad ANTES de
    /// colocarse y se coloca en casillas vacías de las cajas SIN sustituir nunca nada. Planificar no escribe nada; <see cref="Aplicar"/> escribe el plan que se enseñó, comprobando otra vez cada casilla.
    /// </summary>
    public static PlanSacarBanco Planificar(SaveFile sav, IReadOnlyList<(EntradaBanco Entrada, PKM Pokemon)> elegidos, int cajaInicial, GameStrings textos, string idioma)
    {
        Preparar();
        var libres = LibresEnCajas(sav);
        if (!sav.HasBox || sav.BoxCount == 0)
            return new PlanSacarBanco([.. elegidos.Select(e => SinColocar(e.Entrada, e.Entrada.Titulo(textos), BancoTextos.PartidaSinCajas))], 0, BancoTextos.PartidaSinCajas);
        var reservadas = new HashSet<(int Caja, int Casilla)>();
        var items = new List<ItemSacarBanco>();
        foreach (var (entrada, origen) in elegidos)
        {
            var nombre = entrada.Titulo(textos);
            var pk = Convertir(sav, origen, out var motivo);
            if (pk is null) { items.Add(SinColocar(entrada, nombre, motivo)); continue; }
            var avisos = sav.EvaluateCompatibility(pk, idioma);
            var libre = PrimeraLibre(sav, pk, cajaInicial, reservadas);
            var (veredicto, informe) = Veredicto(pk);
            if (libre is null) { items.Add(new ItemSacarBanco(entrada, nombre, pk, veredicto, informe, DestinoSacarBanco.NoSeColoca, null, BancoTextos.SinSitio, avisos)); continue; }
            if (libre is SlotInfoBox b) reservadas.Add((b.Box, b.Slot));
            items.Add(new ItemSacarBanco(entrada, nombre, pk, veredicto, informe, DestinoSacarBanco.Caja, libre, null, avisos));
        }
        return new PlanSacarBanco(items, libres);
    }

    private static ItemSacarBanco SinColocar(EntradaBanco entrada, string nombre, string? motivo)
        => new(entrada, nombre, null, EstadoLegalBanco.SinAnalizar, string.Empty, DestinoSacarBanco.NoSeColoca, null, motivo, []);

    /// <summary>El veredicto del Core para un Pokémon ya en el formato de la partida, y las primeras líneas de su informe si no es legal.</summary>
    public static (EstadoLegalBanco Estado, string Informe) Veredicto(PKM pk)
    {
        var estado = FichaBanco.Legalidad(pk);
        if (estado != EstadoLegalBanco.Ilegal) return (estado, string.Empty);
        try
        {
            var la = new LegalityAnalysis(pk, StorageSlotType.Box);
            var lineas = la.Report(AppIdioma.Ingles ? "en" : "es").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(4);
            return (estado, string.Join("\n", lineas));
        }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException or InvalidOperationException or NullReferenceException) { return (estado, string.Empty); }
    }

    /// <summary>El Pokémon convertido al formato de la partida, o null con el motivo (no existe en el juego, o el Core no lo convierte).</summary>
    public static PKM? Convertir(SaveFile sav, PKM origen, out string? motivo)
    {
        motivo = null;
        if (origen.Species > sav.MaxSpeciesID) { motivo = BancoTextos.NoExisteEnElJuego; return null; }
        var destino = sav.PKMType;
        var pk = EntityConverter.ConvertToType(origen.Clone(), destino, out var resultado);
        if (pk is null) { motivo = BancoTextos.NoSePuedeConvertir(resultado.GetDisplayString(origen, destino)); return null; }
        if (sav is ILangDeviantSave il && !EntityConverter.IsCompatibleGB(origen, il.Japanese, pk.Japanese)) { motivo = BancoTextos.NoSePuedeConvertir(EntityConverterResult.IncompatibleLanguageGB.GetIncompatibleGBMessage(pk, il.Japanese)); return null; }
        if (!sav.Personal.IsPresentInGame(pk.Species, pk.Form)) { motivo = BancoTextos.NoExisteEnElJuego; return null; }
        return pk;
    }

    private static int LibresEnCajas(SaveFile sav)
    {
        if (!sav.HasBox || sav.BoxCount == 0) return 0;
        var n = 0;
        for (var b = 0; b < sav.BoxCount; b++)
            for (var s = 0; s < sav.BoxSlotCount; s++)
            {
                var info = new SlotInfoBox(b, s, sav);
                if (info.CanWriteTo(sav) && info.Read(sav).Species == 0) n++;
            }
        return n;
    }

    private static ISlotInfo? PrimeraLibre(SaveFile sav, PKM pk, int cajaInicial, HashSet<(int Caja, int Casilla)> reservadas)
    {
        for (var b = 0; b < sav.BoxCount; b++)
        {
            var caja = (cajaInicial + b) % sav.BoxCount;
            for (var s = 0; s < sav.BoxSlotCount; s++)
            {
                if (reservadas.Contains((caja, s))) continue;
                var info = new SlotInfoBox(caja, s, sav);
                if (info.CanWriteTo(sav) && info.Read(sav).Species == 0 && AplicadorPlantillaEscritorio.Bloqueo(sav, info, pk) is null) return info;
            }
        }
        return null;
    }

    /// <summary>
    /// Escribe los elementos colocables del plan. Antes de cada escritura se comprueba otra vez que la casilla sigue vacía y se puede escribir: si no, ese Pokémon se salta y se cuenta como omitido; NUNCA se sobrescribe
    /// nada. La partida no cambia si no se coloca ninguno.
    /// </summary>
    public static ResultadoSacarBanco Aplicar(SaveFile sav, PlanSacarBanco plan)
    {
        var colocados = new List<EntradaBanco>(); var omitidos = new List<(EntradaBanco, string)>();
        if (!plan.Aplicable) return new ResultadoSacarBanco([], [.. plan.Items.Select(i => (i.Entrada, i.Motivo ?? BancoTextos.NoSeColoca))]);
        foreach (var i in plan.Items)
        {
            if (!i.Colocable) { omitidos.Add((i.Entrada, i.Motivo ?? BancoTextos.NoSeColoca)); continue; }
            var info = i.Casilla!;
            if (!info.CanWriteTo(sav) || info.Read(sav).Species != 0) { omitidos.Add((i.Entrada, BancoTextos.CasillaYaOcupada)); continue; }
            if (info.WriteTo(sav, i.Pokemon!, default)) colocados.Add(i.Entrada); else omitidos.Add((i.Entrada, BancoTextos.NoSeHaPodidoEscribir));
        }
        return new ResultadoSacarBanco(colocados, omitidos);
    }

    // ---------------------------------------------------------------------------------------------------------------- completar el juego (I-07)
    /// <summary>
    /// Lo que falta en «Completar el juego» y ya está en el banco: uno por especie-forma, el mismo criterio que Android (<see cref="CompletarConBanco"/>). <paramref name="faltan"/> son la especie y la forma de todo lo que se
    /// generaría, en el orden del plan.
    /// </summary>
    public static IReadOnlyList<EntradaBanco> DelBancoParaCompletar(BancoPokemon banco, IReadOnlyList<(int Especie, int Forma)> faltan, bool unaPorEspecie)
        => CompletarConBanco.Elegir(banco.Entradas, faltan, unaPorEspecie);

    /// <summary>Lo que falta de un plan de «Completar el juego», como pares especie-forma en el orden del plan.</summary>
    public static IReadOnlyList<(int Especie, int Forma)> Faltan(Bulk.LivingDexPlan plan) => [.. plan.Targets.Select(t => (t.Candidate.Species, t.Candidate.Form))];
}
