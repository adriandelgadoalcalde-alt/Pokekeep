// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Portable;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de «Cobertura y plantillas del equipo» (X37 en Android, 1.4.0 en el escritorio): los de Android, en castellano y en inglés.</summary>
public static class EquipoTextos
{
    public static string Menu => AppIdioma.T("Cobertura y plantillas del equipo…", "Party coverage and templates…");
    public static string MenuAyuda => AppIdioma.T("Mira qué tipos castigan o aguantan al equipo y guarda equipos enteros como plantillas", "See which types the party is weak to or resists, and save whole parties as templates");
    public static string Titulo => AppIdioma.T("Cobertura y plantillas del equipo", "Party coverage and templates");
    public static string Subtitulo => AppIdioma.T("Mira qué tipos aguantan o castigan a tu equipo y guarda equipos enteros como plantillas. Todo se calcula en este equipo, sin red.", "See which types the party resists or is weak to, and save whole parties as templates. Everything is calculated on this computer, offline.");
    public static string SinPartida => AppIdioma.T("Abre una partida para ver la cobertura de su equipo.", "Open a save to see its party's coverage.");
    public static string PartidaSinEquipo => AppIdioma.T("Esta partida no tiene equipo de combate.", "This save has no battle party.");
    public static string EquipoVacio => AppIdioma.T("El equipo de la partida no tiene ningún Pokémon.", "The save's party has no Pokémon.");
    public static string EquipoDeLaPartida => AppIdioma.T("Equipo de la partida", "Save party");
    public static string EtiquetaFuente => AppIdioma.T("Qué equipo mirar", "Which party to look at");
    public static string EtiquetaPlantillas => AppIdioma.T("Plantillas guardadas", "Saved templates");
    public static string SinPlantillas => AppIdioma.T("Todavía no hay plantillas. Guarda el equipo de la partida con el botón de abajo.", "There are no templates yet. Save the save's party with the button below.");
    public static string NombreMarca => AppIdioma.T("Nombre de la plantilla", "Template name");
    public static string GuardarComoPlantilla => AppIdioma.T("Guardar el equipo como plantilla", "Save the party as a template");
    public static string Renombrar => AppIdioma.T("Renombrar", "Rename");
    public static string Borrar => AppIdioma.T("Borrar", "Delete");
    public static string PuntosDebiles => AppIdioma.T("Puntos débiles del equipo", "Party weaknesses");
    public static string PuntosDebilesAyuda => AppIdioma.T("Tipos que golpean supereficaz a tres o más Pokémon sin que ninguno los resista.", "Types that hit three or more Pokémon super effectively without any of them resisting.");
    public static string NingunPuntoDebil => AppIdioma.T("Ninguno: no hay un tipo que castigue a tres o más sin que alguien lo aguante.", "None: no type hits three or more without someone resisting it.");
    public static string TiposSinCubrir => AppIdioma.T("Tipos sin cubrir", "Uncovered types");
    public static string TiposSinCubrirAyuda => AppIdioma.T("Tipos a los que ningún movimiento con daño del equipo golpea supereficaz.", "Types that no damaging move on the party hits super effectively.");
    public static string TodoCubierto => AppIdioma.T("Ninguno: los movimientos del equipo golpean supereficaz a todos los tipos.", "None: the party's moves hit every type super effectively.");
    public static string SinMovimientosConDano => AppIdioma.T("El equipo no tiene ningún movimiento con daño: no se puede calcular qué tipos cubre.", "The party has no damaging moves: the types it covers can't be calculated.");
    public static string EtiquetaMiembros => AppIdioma.T("Pokémon", "Pokémon");
    public static string EtiquetaDefensa => AppIdioma.T("Defensa por tipo atacante", "Defense by attacking type");
    public static string DefensaAyuda => AppIdioma.T("Cuántos Pokémon del equipo reciben daño doble o más, lo resisten o son inmunes, según el tipo del ataque.", "How many party Pokémon take double damage or more, resist it or are immune, depending on the attack's type.");
    public static string EtiquetaOfensiva => AppIdioma.T("Cobertura ofensiva", "Offensive coverage");
    public static string OfensivaAyuda => AppIdioma.T("Qué movimientos con daño golpean supereficaz a cada tipo.", "Which damaging moves hit each type super effectively.");
    public static string Cubierto => AppIdioma.T("Cubierto", "Covered");
    public static string SinCubrir => AppIdioma.T("Sin cubrir", "Uncovered");
    public static string SinMovimientosCubren => AppIdioma.T("Ningún movimiento", "No move");
    public static string Ninguno => AppIdioma.T("ninguno", "none");
    public static string PorHabilidad => AppIdioma.T("habilidad", "ability");
    public static string NotaAlcance => AppIdioma.T("El cálculo usa la tabla de tipos de la generación del juego. Cuenta las habilidades que dan inmunidad o reducen el daño (marcadas con «habilidad»); no cuenta objetos, clima, Teratipo ni el tipo variable de movimientos como Bola Clima. Un movimiento cuyo tipo depende de los IV (Poder Oculto) usa el de ese Pokémon.",
        "The calculation uses the type chart of the game's generation. It counts abilities that grant immunity or reduce damage (marked “ability”); it doesn't count items, weather, Tera Type or the variable type of moves such as Weather Ball. A move whose type depends on IVs (Hidden Power) uses that Pokémon's.");
    public static string NotaSinHabilidades => AppIdioma.T("Esta generación no tiene habilidades.", "This generation has no abilities.");
    public static string ColumnaTipo => AppIdioma.T("Tipo", "Type");
    public static string ColumnaDebiles => AppIdioma.T("Débiles", "Weak");
    public static string ColumnaResisten => AppIdioma.T("Resisten", "Resist");
    public static string ColumnaInmunes => AppIdioma.T("Inmunes", "Immune");
    public static string ColumnaDetalle => AppIdioma.T("Detalle", "Detail");
    public static string ColumnaEstado => AppIdioma.T("Estado", "State");
    public static string ColumnaMovimientos => AppIdioma.T("Movimientos que lo golpean supereficaz", "Moves that hit it super effectively");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string Resumen => AppIdioma.T("Resumen", "Summary");
    public static string ColumnaHabilidad => AppIdioma.T("Habilidad", "Ability");
    public static string ColumnaMovimientosPokemon => AppIdioma.T("Movimientos", "Moves");

    // ---- Aplicar la plantilla a la partida (mismos textos que Android) ----
    public static string AplicarALaPartida => AppIdioma.T("Aplicar a la partida", "Apply to save");
    public static string AplicarAyuda => AppIdioma.T("La plantilla pasa a ser tu equipo y el equipo actual pasa a las primeras casillas libres de las cajas; pide confirmación.", "The template becomes your party and the current party goes to the first free slots in the boxes; it asks for confirmation.");
    public static string AplicarTitulo => AppIdioma.T("Aplicar la plantilla", "Apply the template");
    public static string AplicarSinPartida => AppIdioma.T("Abre una partida para aplicar la plantilla.", "Open a save to apply the template.");
    public static string AplicarNadaQueColocar => AppIdioma.T("No se puede colocar ningún Pokémon de esta plantilla en la partida abierta.", "No Pokémon from this template can be placed in the open save.");
    public static string AplicarSinSitio => AppIdioma.T("no hay ninguna casilla libre", "there is no free slot");
    public static string AplicarEnEquipo(int n) => n == 1 ? AppIdioma.T("La plantilla pasa a ser tu equipo: 1 Pokémon.", "The template becomes your party: 1 Pokémon.") : AppIdioma.F("La plantilla pasa a ser tu equipo: {0} Pokémon.", "The template becomes your party: {0} Pokémon.", n);
    public static string AplicarEquipoActualACajas => AppIdioma.T("Tu equipo actual pasa a las cajas:", "Your current party goes to the boxes:");
    public static string AplicarEnCaja(int n, string caja) => n == 1 ? AppIdioma.F("No cabe en el equipo: 1 Pokémon de la plantilla irá a la primera casilla libre ({0}).", "It doesn’t fit in the party: 1 Pokémon from the template will go to the first free slot ({0}).", caja) : AppIdioma.F("No caben en el equipo: {0} Pokémon de la plantilla irán a las primeras casillas libres (desde {1}).", "They don’t fit in the party: {0} Pokémon from the template will go to the first free slots (from {1}).", n, caja);
    public static string AplicarSinSitioEnCajas(int necesarias, int libres) => AppIdioma.F("No hay sitio en las cajas para tu equipo actual: hacen falta {0} casillas libres y solo hay {1}. No se ha cambiado nada; haz hueco en las cajas y vuelve a probar.", "There is no room in the boxes for your current party: {0} free slots are needed and there are only {1}. Nothing was changed; make room in the boxes and try again.", necesarias, libres);
    public static string AplicarSoloHuevos => AppIdioma.T("La plantilla dejaría el equipo solo con huevos y el juego no lo admite. No se ha cambiado nada.", "The template would leave the party with only Eggs and the game doesn’t allow that. Nothing was changed.");
    public static string AplicarNoColocado(string nombre, string motivo) => AppIdioma.F("{0} no se coloca: {1}.", "{0} is not placed: {1}.", nombre, motivo);
    public static string AplicadaSustituyendo(string plantilla, int n, int alasCajas) => (n == 1 ? AppIdioma.F("Plantilla «{0}» aplicada: 1 Pokémon colocado", "Template “{0}” applied: 1 Pokémon placed", plantilla) : AppIdioma.F("Plantilla «{0}» aplicada: {1} Pokémon colocados", "Template “{0}” applied: {1} Pokémon placed", plantilla, n))
        + (alasCajas == 0 ? "." : alasCajas == 1 ? AppIdioma.T(" y 1 Pokémon del equipo anterior ha pasado a las cajas.", " and 1 Pokémon from the previous party went to the boxes.") : AppIdioma.F(" y {0} Pokémon del equipo anterior han pasado a las cajas.", " and {0} Pokémon from the previous party went to the boxes.", alasCajas))
        + AppIdioma.T(" La partida se ha modificado: guárdala para conservar el cambio.", " The save was modified: save it to keep the change.");
    public static string AplicadaOmitidos(int omitidos) => omitidos == 1 ? AppIdioma.T(" 1 no se ha colocado.", " 1 was not placed.") : AppIdioma.F(" {0} no se han colocado.", " {0} were not placed.", omitidos);
    public static string PartidaCambio => AppIdioma.T("La partida ha cambiado desde que se enseñó el plan. No se ha escrito nada: pulsa «Aplicar a la partida» otra vez.", "The save changed since the plan was shown. Nothing was written: press “Apply to save” again.");
    public static string AplicadaFallo => AppIdioma.T("No se ha podido escribir ningún Pokémon en la partida. No se ha cambiado nada.", "No Pokémon could be written to the save. Nothing was changed.");
    public static string NoExisteEnElJuego => AppIdioma.T("no existe en este juego", "it doesn’t exist in this game");
    public static string NoSePuedeConvertir(string detalle) => AppIdioma.F("no se puede convertir a este juego ({0})", "it can’t be converted to this game ({0})", detalle);
    public static string PlantillaDanadaMotivo => AppIdioma.T("los datos de la plantilla están dañados", "the template’s data is damaged");
    /// <summary>El texto de la confirmación: lo que pasará con cada Pokémon (el mismo orden y las mismas frases que la hoja de Android).</summary>
    public static string ResumenPlan(PlanAplicacion plan)
    {
        var parrafos = new List<string>();
        if (plan.EnEquipo > 0)
        {
            parrafos.Add(AplicarEnEquipo(plan.EnEquipo));
            parrafos.Add(string.Join("\n", plan.Items.Where(i => i.Destino == DestinoPlantilla.Equipo).Select((i, n) => $"{n + 1}. {i.Nombre}")));
        }
        if (plan.Desplazados.Count > 0)
        {
            parrafos.Add(AplicarEquipoActualACajas);
            parrafos.Add(string.Join("\n", plan.Desplazados.Select(d => $"{d.Nombre} → {(d.Casilla is not null ? d.DescripcionCasilla : d.Motivo ?? string.Empty)}")));
        }
        if (plan.EnCaja > 0) parrafos.Add(AplicarEnCaja(plan.EnCaja, plan.Items.First(i => i.Destino == DestinoPlantilla.Caja).DescripcionCasilla));
        foreach (var i in plan.Items.Where(i => i.Destino == DestinoPlantilla.NoSeColoca)) parrafos.Add(AplicarNoColocado(i.Nombre, i.Motivo ?? string.Empty));
        foreach (var i in plan.Items.Where(i => i.Destino != DestinoPlantilla.NoSeColoca)) foreach (var a in i.Avisos.Take(2)) parrafos.Add($"{i.Nombre}: {a}");
        if (plan.Bloqueo is not null) parrafos.Insert(0, plan.Bloqueo);
        return string.Join("\n\n", parrafos);
    }

    public static string Pokemones(int n) => n == 1 ? "1 Pokémon" : $"{n} Pokémon";
    public static string DatosFuenteEquipo(int pokemon, string juego) => $"{Pokemones(pokemon)} · {juego}";
    public static string DatosPlantilla(int pokemon, int generacion, DateTime creada) => AppIdioma.F("{0} · generación {1} · {2:dd/MM/yyyy}", "{0} · generation {1} · {2:dd/MM/yyyy}", Pokemones(pokemon), generacion, creada);
    public static string Encabezado(string fuente, int generacion) => AppIdioma.F("Cobertura de «{0}» · generación {1}", "Coverage of “{0}” · generation {1}", fuente, generacion);
    public static string Debiles(int n) => n == 1 ? AppIdioma.T("1 débil", "1 weak") : AppIdioma.F("{0} débiles", "{0} weak", n);
    public static string Resisten(int n) => n == 1 ? AppIdioma.T("1 resiste", "1 resists") : AppIdioma.F("{0} resisten", "{0} resist", n);
    public static string Inmunes(int n) => n == 1 ? AppIdioma.T("1 inmune", "1 immune") : AppIdioma.F("{0} inmunes", "{0} immune", n);
    public static string PuntoDebilLinea(string tipo, int debiles) => AppIdioma.F("{0} · {1} débiles", "{0} · {1} weak", tipo, debiles);
    public static string Multiplicador(double m) => m switch { 0 => "×0", 0.125 => "×⅛", 0.25 => "×¼", 0.5 => "×½", 1 => "×1", 2 => "×2", 4 => "×4", 8 => "×8", _ => $"×{m:0.##}" };
    public static string Habilidad(string h) => AppIdioma.F("Habilidad: {0}", "Ability: {0}", h);
    public static string Movimientos(string m) => AppIdioma.F("Movimientos: {0}", "Moves: {0}", m);
    public static string MovimientoSinDano(string m) => AppIdioma.F("{0} (sin daño)", "{0} (no damage)", m);

    // Avisos de las plantillas
    public static string NombreVacio => AppIdioma.T("Escribe un nombre para la plantilla.", "Enter a name for the template.");
    public static string NombreRepetido => AppIdioma.T("Ya hay una plantilla con ese nombre.", "A template with that name already exists.");
    public static string SinEquipoQueGuardar => AppIdioma.T("No hay ningún Pokémon en el equipo que guardar.", "There is no Pokémon in the party to save.");
    public static string SinPlantillaSeleccionada => AppIdioma.T("Elige primero una plantilla de la lista.", "Choose a template from the list first.");
    public static string PlantillaGuardada(string n) => AppIdioma.F("Plantilla «{0}» guardada.", "Template “{0}” saved.", n);
    public static string PlantillaRenombrada(string n) => AppIdioma.F("Plantilla renombrada a «{0}».", "Template renamed to “{0}”.", n);
    public static string PlantillaBorrada(string n) => AppIdioma.F("Plantilla «{0}» borrada.", "Template “{0}” deleted.", n);
    public static string FalloAlGuardar(string d) => AppIdioma.F("No se ha podido guardar la plantilla: {0}", "The template could not be saved: {0}", d);
    public static string PlantillaIlegible(string n) => AppIdioma.F("La plantilla «{0}» está dañada y no se puede leer.", "The template “{0}” is damaged and can't be read.", n);
    public static string ConfirmarBorrar(string n) => AppIdioma.F("Se borrará «{0}» de este equipo. Los Pokémon de la partida no se tocan.", "“{0}” will be deleted from this computer. The save's Pokémon are not touched.", n);
}

/// <summary>Una fila de la defensa: el tipo atacante y cuántos del equipo lo sufren, lo resisten o son inmunes.</summary>
public sealed record FilaDefensaVista(string Tipo, bool PuntoDebil, int Debiles, int Resisten, int Inmunes, string Detalle);

/// <summary>Una fila de la ofensiva: el tipo defensor y los movimientos con daño del equipo que lo golpean supereficaz.</summary>
public sealed record FilaOfensivaVista(string Tipo, bool Cubierto, string Estado, string Movimientos);

/// <summary>Un Pokémon del equipo con sus tipos, su habilidad y sus movimientos.</summary>
public sealed record FilaMiembroVista(string Linea, string Habilidad, string Movimientos);

/// <summary>El resultado del cálculo ya en texto: lo que la ventana de cobertura enseña (el cálculo es el de Android, <see cref="ModeloCobertura"/>).</summary>
public sealed record VistaCobertura(string Encabezado, ResultadoCobertura Resultado, IReadOnlyList<string> PuntosDebiles, IReadOnlyList<string> TiposSinCubrir, IReadOnlyList<FilaMiembroVista> Miembros,
    IReadOnlyList<FilaDefensaVista> Defensa, IReadOnlyList<FilaOfensivaVista> Ofensiva, string Nota)
{
    public bool NingunPuntoDebil => PuntosDebiles.Count == 0;
    public bool NingunSinCubrir => TiposSinCubrir.Count == 0 && Resultado.HayMovimientosConDano;
    public bool SinMovimientosConDano => !Resultado.HayMovimientosConDano;
}

/// <summary>Resultado de guardar, renombrar o borrar una plantilla: si salió bien y qué decir.</summary>
public sealed record ResultadoPlantilla(bool Correcto, string Mensaje, PlantillaEquipo? Plantilla);

/// <summary>
/// Cobertura de tipos y plantillas del equipo en el escritorio (1.4.0). El cálculo es el de Android (<see cref="ModeloCobertura"/>, con la tabla de tipos de Showdown) y las plantillas son las mismas
/// (<see cref="PlantillaEquipo"/>: los bytes que escribe el Core, con la extensión del formato, en un JSON por plantilla en <c>plantillas-equipo\</c> junto al programa). Aquí se ponen los textos de cada fila
/// y las reglas del nombre de una plantilla (no vacío, sin repetir). Solo guarda plantillas: no escribe nada en la partida.
/// </summary>
public static class EquipoEscritorio
{
    private static IAlmacenPlantillas? _almacen;

    /// <summary>Las plantillas del usuario, una por archivo en <c>plantillas-equipo\</c> junto al programa (como el resto de ajustes de PKHeX).</summary>
    public static IAlmacenPlantillas Almacen => _almacen ??= new AlmacenPlantillasArchivos(Path.Combine(PortableMode.Root, "plantillas-equipo"));

    /// <summary>Para las pruebas: otro almacén (una carpeta temporal o la memoria).</summary>
    public static void UsarAlmacen(IAlmacenPlantillas? almacen) => _almacen = almacen;

    public static bool TieneEquipo(SaveFile? sav) => sav is { HasParty: true };

    /// <summary>Los Pokémon del equipo de la partida (sin huecos).</summary>
    public static IReadOnlyList<PKM> PokemonDelEquipo(SaveFile sav) => sav.HasParty ? [.. sav.PartyData.Where(p => p.Species != 0)] : [];

    /// <summary>Calcula la cobertura de un equipo con los nombres de <paramref name="textos"/> y la deja en texto.</summary>
    public static VistaCobertura Calcular(string nombre, int generacion, IEnumerable<PKM> pokemon, GameStrings textos)
    {
        var r = ModeloCobertura.Calcular(generacion, pokemon, textos);
        string NombreTipo(int t) => t >= 0 && t < textos.Types.Count ? textos.Types[t] : "#" + t;
        var miembros = r.Miembros.Select(m =>
        {
            var tipos = string.Join(" / ", m.Tipos.Select(NombreTipo));
            var movs = m.Movimientos.Count == 0 ? EquipoTextos.Ninguno : string.Join(", ", m.Movimientos.Select(x => x.HaceDano ? $"{x.Nombre} ({NombreTipo(x.Tipo)})" : EquipoTextos.MovimientoSinDano(x.Nombre)));
            return new FilaMiembroVista($"{m.Nombre} · {tipos}", generacion >= 3 && m.NombreHabilidad.Length > 0 ? m.NombreHabilidad : string.Empty, movs);
        }).ToList();
        var defensa = r.Defensa.Select(f =>
        {
            var grupos = f.Miembros.Where(m => m.Multiplicador != 1).GroupBy(m => m.Multiplicador).OrderByDescending(g => g.Key)
                .Select(g => $"{EquipoTextos.Multiplicador(g.Key)}: {string.Join(", ", g.Select(m => m.PorHabilidad ? $"{m.Nombre} ({EquipoTextos.PorHabilidad})" : m.Nombre))}");
            return new FilaDefensaVista(f.NombreTipo, f.EsPuntoDebil, f.Debiles, f.Resisten, f.Inmunes, string.Join(" · ", grupos));
        }).ToList();
        var ofensiva = r.Ofensiva.Select(f => new FilaOfensivaVista(f.NombreTipo, f.Cubierto, f.Cubierto ? EquipoTextos.Cubierto : EquipoTextos.SinCubrir, f.Cubierto ? string.Join(", ", f.Movimientos) : EquipoTextos.SinMovimientosCubren)).ToList();
        return new VistaCobertura(EquipoTextos.Encabezado(nombre, generacion), r,
            [.. r.PuntosDebiles.Select(f => EquipoTextos.PuntoDebilLinea(f.NombreTipo, f.Debiles))], [.. r.TiposSinCubrir.Select(f => f.NombreTipo)], miembros, defensa, ofensiva,
            EquipoTextos.NotaAlcance + (r.TieneHabilidades ? string.Empty : " " + EquipoTextos.NotaSinHabilidades));
    }

    /// <summary>La cobertura del equipo de la partida.</summary>
    public static VistaCobertura CalcularPartida(SaveFile sav, GameStrings textos) => Calcular(EquipoTextos.EquipoDeLaPartida, sav.Generation, PokemonDelEquipo(sav), textos);

    /// <summary>La cobertura de una plantilla, o <see langword="null"/> si ninguno de sus Pokémon se puede leer.</summary>
    public static VistaCobertura? CalcularPlantilla(PlantillaEquipo p, GameStrings textos)
    {
        var pokemon = p.Pokemon(out _);
        return pokemon.Count == 0 ? null : Calcular(p.Nombre, p.Generacion, pokemon, textos);
    }

    private static string? ValidarNombre(IAlmacenPlantillas almacen, string nombre, string? idActual)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return EquipoTextos.NombreVacio;
        var existentes = almacen.Listar(out _);
        if (existentes.Any(p => p.Id != idActual && string.Equals(p.Nombre.Trim(), nombre.Trim(), StringComparison.CurrentCultureIgnoreCase))) return EquipoTextos.NombreRepetido;
        return null;
    }

    /// <summary>Guarda el equipo de la partida como plantilla con ese nombre.</summary>
    public static ResultadoPlantilla GuardarEquipo(IAlmacenPlantillas almacen, SaveFile sav, string nombre, string juego)
    {
        var equipo = PokemonDelEquipo(sav);
        if (equipo.Count == 0) return new ResultadoPlantilla(false, EquipoTextos.SinEquipoQueGuardar, null);
        if (ValidarNombre(almacen, nombre, null) is { } motivo) return new ResultadoPlantilla(false, motivo, null);
        var p = PlantillaEquipo.Nueva(nombre, equipo, sav.Generation, juego);
        return almacen.Guardar(p) is { } fallo ? new ResultadoPlantilla(false, EquipoTextos.FalloAlGuardar(fallo), null) : new ResultadoPlantilla(true, EquipoTextos.PlantillaGuardada(p.Nombre), p);
    }

    public static ResultadoPlantilla Renombrar(IAlmacenPlantillas almacen, PlantillaEquipo p, string nombre)
    {
        if (ValidarNombre(almacen, nombre, p.Id) is { } motivo) return new ResultadoPlantilla(false, motivo, null);
        var nueva = p with { Nombre = nombre.Trim() };
        return almacen.Guardar(nueva) is { } fallo ? new ResultadoPlantilla(false, EquipoTextos.FalloAlGuardar(fallo), null) : new ResultadoPlantilla(true, EquipoTextos.PlantillaRenombrada(nueva.Nombre), nueva);
    }

    public static ResultadoPlantilla Borrar(IAlmacenPlantillas almacen, PlantillaEquipo p)
        => almacen.Borrar(p.Id) is { } fallo ? new ResultadoPlantilla(false, EquipoTextos.FalloAlGuardar(fallo), null) : new ResultadoPlantilla(true, EquipoTextos.PlantillaBorrada(p.Nombre), null);
}
