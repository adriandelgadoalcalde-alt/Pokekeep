// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Partida.Formularios.Gen4;

/// <summary>
/// PK-SAV-215: <c>SAV_Safari4</c> con <c>SafariArea4Editor</c> y <c>SafariArea4View</c>, el editor de la Zona Safari de HeartGold y SoulSilver (nuevo en PKHeX 26.12.02; el botón <c>B_OpenSafariZone</c> del SAVEditor se ve si
/// <c>sav is SAV4HGSS</c>). El formulario tiene cuatro partes y aquí están las cuatro:
/// <list type="bullet">
/// <item><b>General</b>: retraso diario, minutos transcurridos, nivel de desbloqueo de objetos (6 bits) y estado del conmutador de zona (el Core solo guarda 0 o 1). El cuadro «Banderas» del diseñador no lo lee ni lo escribe nadie en el
/// formulario (<c>SaveGeneral</c> no lo toca), así que no se porta.</item>
/// <item><b>Propio</b> y <b>Enlace</b>: las seis zonas de cada uno. Cada zona es un elemento de una colección con su mapa, la casilla «Auto» (cuenta y ordena los objetos al guardar, como <c>CleanEmpty</c>), la cantidad, los 30 objetos
/// (tipo, X, Z e Y) con su visor de la zona, «Borrar todo», e importar y exportar la zona como archivo de 0x7A bytes. El clic del visor se vuelve un toque: sobre un objeto lo elige; sobre una casilla vacía lo coloca en la primera fila libre
/// (<c>View_Map_EmptyTileClicked</c>) o, con «Mover» encendido, mueve el objeto elegido; «Quitar objeto» es el Alt-clic (<c>ObjectDeleteRequested</c>).</item>
/// <item><b>Edades</b> de las doce zonas, propias y enlazadas, con «Maximizar todas las edades» (y su Alt, a cero).</item>
/// <item><b>Ajustes del enlace</b>: el <c>PropertyGrid</c> del líder del enlace (marca de tiempo, desfase, enlazado, género, idioma, versión, ID de 32 bits y nombre del entrenador original).</item>
/// </list>
/// <para>Cómo se escribe. El formulario trabaja sobre una copia del guardado y, al pulsar «Guardar», pasa TODAS las zonas al Core: <c>SaveData</c> y <c>FlushConfiguration(i, auto)</c> (con «Auto», <c>CleanEmpty</c> ordena los objetos por tipo, X, Z e Y y
/// deja los vacíos al final). Aquí cada zona es un grupo de escritura: si cambia algo de ella (mapa, cantidad, objetos o «Auto»), se escribe la zona entera de una vez, con la misma llamada y en el mismo orden. Divergencia declarada (ADR 0062, como los
/// árboles de miel): solo se escriben las zonas que se tocan; el formulario reordena también las que no (por ejemplo, el HeartGold de RoC's PC trae la zona 5 desordenada y con la cantidad en 0, y el formulario la corrige al guardar sin que nadie la toque).
/// Otra: el tipo de objeto fuera de la lista (más de 23) se recorta al último al abrir la zona, como la rejilla, pero solo se guarda si se toca esa zona.</para>
/// </summary>
internal static class Safari4
{
    public const string Form = "SAV_Safari4";
    public static readonly string[] Censo = ["PK-SAV-215"];
    private const int CantidadZonas = SafariZoneAreaSet4.MapCountConfiguration;

    private static string L(string control) => EtiquetasLang.Requerir(Form, control);
    private static SafariZone4 Z(ContextoP c) => ((SAV4HGSS)c.Sav).Safari;
    private static SafariZoneAreaSet4 Juego(ContextoP c, bool propio) => propio ? Z(c).Self : Z(c).Link;

    /// <summary>Predicado barato de <see cref="Crear"/>: el botón del Safari solo existe en HeartGold y SoulSilver.</summary>
    public static bool Aplica(SaveFile sav) => sav is SAV4HGSS;

    // ---------------- constructores de campos (los de <c>P</c> no llevan «derivar» en todos los tipos ni «sin escritura» en las listas) ----------------

    private static readonly Action<ContextoP, object?> SinHacer = static (_, _) => { };

    private static CampoP Entero(string id, string etiqueta, Func<ContextoP, long> leer, long min, long max, Action<ContextoP, long>? escribir = null, string? grupo = null, int prioridad = 0, bool aux = false,
        Func<ContextoP, IReadOnlyDictionary<string, object?>>? deriva = null, Func<ContextoP, bool>? visible = null, Func<ContextoP, string?>? detalle = null, string? ayuda = null, string? sufijo = null)
        => new()
        {
            Id = id, Etiqueta = etiqueta, Tipo = TipoP.Entero, Leer = c => leer(c), Escribir = aux ? null : escribir is null ? SinHacer : (c, v) => escribir(c, (long)v!), Min = min, Max = max, GrupoEscritura = grupo, Prioridad = prioridad,
            SinEscritura = aux, Deriva = deriva, Visible = visible, Detalle = detalle, Ayuda = ayuda, Sufijo = sufijo,
        };

    private static CampoP Opcion(string id, string etiqueta, Func<ContextoP, long> leer, Func<ContextoP, IReadOnlyList<OpcionP>> opciones, Action<ContextoP, long>? escribir = null, string? grupo = null, int prioridad = 0, bool aux = false,
        Func<ContextoP, IReadOnlyDictionary<string, object?>>? deriva = null, string? ayuda = null)
        => new()
        {
            Id = id, Etiqueta = etiqueta, Tipo = TipoP.Opcion, Leer = c => leer(c), Escribir = aux ? null : escribir is null ? SinHacer : (c, v) => escribir(c, (long)v!), Opciones = opciones, TituloSelector = etiqueta,
            GrupoEscritura = grupo, Prioridad = prioridad, SinEscritura = aux, Deriva = deriva, Ayuda = ayuda,
        };

    private static CampoP Marca(string id, string etiqueta, Func<ContextoP, bool> leer, Action<ContextoP, bool>? escribir, string? grupo = null, int prioridad = 0, bool aux = false,
        Func<ContextoP, IReadOnlyDictionary<string, object?>>? deriva = null, Func<ContextoP, string?>? detalle = null, string? ayuda = null)
        => new()
        {
            Id = id, Etiqueta = etiqueta, Tipo = TipoP.Marca, Leer = c => leer(c), Escribir = escribir is null ? null : (c, v) => escribir(c, (bool)v!), GrupoEscritura = grupo, Prioridad = prioridad, SinEscritura = aux,
            Deriva = deriva, Detalle = detalle, Ayuda = ayuda,
        };

    // ---------------- General ----------------

    private static IReadOnlyList<SeccionP> General() =>
    [
        new SeccionP(string.Empty,
        [
            Entero("retraso", L("L_GeneralDayDelay"), c => Z(c).DayDelay, 0, byte.MaxValue, (c, v) => Z(c).DayDelay = (byte)v),
            Entero("minutos", L("L_GeneralElapsedMinutes"), c => Z(c).ElapsedPlayMinutes, 0, ushort.MaxValue, (c, v) => Z(c).ElapsedPlayMinutes = (ushort)v, sufijo: "min"),
            Entero("nivel", L("L_GeneralObjectUnlockLevel"), c => Z(c).ObjectUnlockLevel, 0, 63, (c, v) => Z(c).ObjectUnlockLevel = (byte)v),
            // El cuadro de PKHeX llega a 3, pero el Core solo guarda 0 o 1 (cualquier otro valor se queda en 0): el tope es 1, lo que cabe en el dato (ADR 0108).
            Entero("conmutador", L("L_GeneralAreaSwitcherState"), c => Z(c).AreaSwitcherState, 0, 1, (c, v) => Z(c).AreaSwitcherState = (byte)v, ayuda: IdiomaInterfaz.T("Safari4.AyudaConmutador")),
        ]),
    ];

    // ---------------- Una zona ----------------

    private static int TipoMaximo(ContextoP c) => Math.Max(0, c.Textos.safariblocks.Length - 1);

    private static SafariZoneArea4 Area(ContextoP c, bool propio, int i) => Juego(c, propio).Configurations[i];

    /// <summary>Lo que el formulario deja en la partida al pulsar «Guardar» por una zona: <c>SaveData</c> (mapa, cantidad y objetos de la rejilla) y <c>FlushConfiguration(i, auto)</c>.</summary>
    private static void EscribirZona(ContextoP c, bool propio, int i, Safari4Edicion.Ids ids)
    {
        var juego = Juego(c, propio);
        var area = juego.Configurations[i];
        area.Map = Safari4Edicion.Mapa(c, ids);
        area.Count = (byte)Math.Clamp(c.Entero(ids.Cuenta), 0, Safari4Edicion.Objetos);
        var bytes = Safari4Edicion.Bytes(c, ids.Visor);
        for (var k = 0; k < Safari4Edicion.Objetos; k++) area.Objects[k] = Safari4Edicion.Objeto(bytes, k);
        juego.FlushConfiguration(i, c.Marca(ids.Auto));
    }

    private static IReadOnlyList<SeccionP> Zona(ColeccionDefP col, bool propio, int i)
    {
        var ids = new Safari4Edicion.Ids(col.IdCampo(i, "z"));
        var g = $"safari:{(propio ? "propio" : "enlace")}:{i}";
        var nombres = IdiomaInterfaz.T("Safari4.Seccion.Zona");
        SafariZoneObject4 PrimeroDeLaPartida(ContextoP c) => Safari4Edicion.Objeto(Safari4Edicion.Leer(Area(c, propio, i), TipoMaximo(c)), 0);
        var visor = new CampoP
        {
            Id = ids.Visor, Etiqueta = IdiomaInterfaz.T("Safari4.Visor"), Tipo = TipoP.Info, Leer = c => Safari4Edicion.Leer(Area(c, propio, i), TipoMaximo(c)), Escribir = SinHacer, GrupoEscritura = g, Visor = ids.Visores,
            Detalle = c => Safari4Edicion.ResumenZona(c, ids), Ayuda = IdiomaInterfaz.T("Safari4.AyudaVisor"),
        };
        var campos = new List<CampoP>
        {
            Opcion(ids.Mapa, L("L_Map"), c => Math.Min((int)Safari4Edicion.Mapas - 1, (int)Area(c, propio, i).Map), c => TextosPkhex.EnumLista<SafariZoneType4>(), (_, _) => { }, grupo: g),
            // «Auto»: con ella, al guardar el Core cuenta y ordena los objetos (CleanEmpty); sin ella, la cantidad es la del cuadro. Es la que escribe la zona entera, la última de su grupo.
            Marca(ids.Auto, IdiomaInterfaz.T("Safari4.Auto"), _ => true, (c, v) => EscribirZona(c, propio, i, ids), g, prioridad: 100, aux: true,
                deriva: c => Safari4Edicion.AlCambiarAuto(c, ids), detalle: c => c.Marca(ids.Auto) ? IdiomaInterfaz.P("Safari4.AutoDetalle", Safari4Edicion.Ocupados(Safari4Edicion.Bytes(c, ids.Visor))) : null, ayuda: IdiomaInterfaz.T("Safari4.AyudaAuto")),
            Entero(ids.Cuenta, IdiomaInterfaz.T("Safari4.Cuenta"), c => Math.Min(Safari4Edicion.Objetos, (int)Area(c, propio, i).Count), 0, Safari4Edicion.Objetos, (_, _) => { }, g, visible: c => !c.Marca(ids.Auto)),
        };
        var objeto = new List<CampoP>
        {
            Entero(ids.Seleccion, IdiomaInterfaz.T("Safari4.Fila"), _ => 1, 1, Safari4Edicion.Objetos, aux: true, deriva: c => Safari4Edicion.AlElegirObjeto(c, ids),
                detalle: c => Safari4Edicion.Resumen(c, ids, Safari4Edicion.Bytes(c, ids.Visor), Safari4Edicion.Elegida(c, ids)), ayuda: IdiomaInterfaz.T("Safari4.AyudaFila")),
            Opcion(ids.Tipo, L("DGV_DGV_Type"), c => (byte)PrimeroDeLaPartida(c).Type, c => P.Lista(c.Textos.safariblocks), aux: true, deriva: c => Safari4Edicion.AlCambiarObjeto(c, ids)),
            Entero(ids.X, L("DGV_DGV_X"), c => PrimeroDeLaPartida(c).X, 0, byte.MaxValue, aux: true, deriva: c => Safari4Edicion.AlCambiarObjeto(c, ids)),
            Entero(ids.Z, L("DGV_DGV_Z"), c => PrimeroDeLaPartida(c).Z, 0, byte.MaxValue, aux: true, deriva: c => Safari4Edicion.AlCambiarObjeto(c, ids), ayuda: IdiomaInterfaz.T("Safari4.AyudaZ")),
            Entero(ids.Y, L("DGV_DGV_Y"), c => PrimeroDeLaPartida(c).Y, 0, byte.MaxValue, aux: true, deriva: c => Safari4Edicion.AlCambiarObjeto(c, ids), ayuda: IdiomaInterfaz.T("Safari4.AyudaY")),
            Marca(ids.Mover, IdiomaInterfaz.T("Safari4.Mover"), _ => false, null, aux: true, ayuda: IdiomaInterfaz.T("Safari4.AyudaMover")),
            new CampoP
            {
                Id = ids.Quitar, Etiqueta = IdiomaInterfaz.T("Safari4.Quitar"), Tipo = TipoP.Accion, Leer = _ => false, Escribir = SinHacer, GrupoEscritura = g, Deriva = c => Safari4Edicion.AlQuitar(c, ids), TextoBoton = IdiomaInterfaz.T("Safari4.Quitar"),
                Motivo = c => Safari4Edicion.Objeto(Safari4Edicion.Bytes(c, ids.Visor), Safari4Edicion.Elegida(c, ids)).IsEmpty ? IdiomaInterfaz.T("Safari4.FilaYaVacia") : null, Ayuda = IdiomaInterfaz.T("Safari4.AyudaQuitar"),
            },
        };
        var zona = new List<CampoP>
        {
            new()
            {
                Id = ids.Vaciar, Etiqueta = L("B_ClearAll"), Tipo = TipoP.Accion, Leer = _ => false, Escribir = SinHacer, GrupoEscritura = g, Deriva = c => Safari4Edicion.AlVaciar(c, ids), TextoBoton = L("B_ClearAll"),
                Confirmacion = null, Ayuda = IdiomaInterfaz.T("Safari4.AyudaVaciar"),
            },
            new()
            {
                Id = ids.Archivo, Etiqueta = IdiomaInterfaz.T("Safari4.Archivo"), Tipo = TipoP.Archivo, Leer = _ => null, SinEscritura = true, Extension = "bin", TextoBoton = L("B_Import"), Deriva = c => Safari4Edicion.AlImportar(c, ids, TipoMaximo(c)),
                ValidarArchivo = (_, datos) => datos.Length == SafariZoneArea4.SIZE ? null : IdiomaInterfaz.F("Safari4.TamanoArchivo", SafariZoneArea4.SIZE, datos.Length),
                Exporta = c => (TextosPkhex.Enum(Safari4Edicion.Mapa(c, ids)), Safari4Edicion.Exportar(c, ids)),
                Ayuda = IdiomaInterfaz.F("Safari4.AyudaArchivo", SafariZoneArea4.SIZE),
            },
        };
        return
        [
            new SeccionP(nombres, campos),
            new SeccionP(string.Empty, [visor]),
            new SeccionP(IdiomaInterfaz.T("Safari4.Seccion.Objeto"), objeto),
            new SeccionP(IdiomaInterfaz.T("Safari4.Seccion.Archivo"), zona),
        ];
    }

    private static string NombreMapa(SafariZoneArea4 area) => TextosPkhex.Enum((SafariZoneType4)Math.Min((int)Safari4Edicion.Mapas - 1, (int)area.Map));

    private static PestanaP Zonas(bool propio)
    {
        ColeccionDefP? col = null;
        col = new ColeccionDefP
        {
            Id = propio ? "propias" : "enlazadas", Elemento = IdiomaInterfaz.T("Safari4.Zona"), Cantidad = _ => CantidadZonas,
            // Con la posición («Zona 1 de 6») encima, la segunda línea del selector informa del mapa de la zona en vez de repetir el nombre.
            Titulo = (c, i) => $"{L($"Tab_{(propio ? "Self" : "Link")}Area{i + 1}")} · {NombreMapa(Area(c, propio, i))}",
            Resumen = (c, i) =>
            {
                var area = Area(c, propio, i);
                return IdiomaInterfaz.P("Safari4.ResumenElemento", area.Objects.Count(o => !o.IsEmpty), NombreMapa(area));
            },
            Secciones = (_, i) => Zona(col!, propio, i),
        };
        return new PestanaP(propio ? "propias" : "enlazadas", IdiomaInterfaz.T(propio ? "Safari4.Pestana.Propias" : "Safari4.Pestana.Enlazadas"), [], Coleccion: col);
    }

    // ---------------- Edades ----------------

    private static PestanaP Edades(bool propio)
    {
        var id = propio ? "edadesPropias" : "edadesEnlazadas";
        return new PestanaP(id, IdiomaInterfaz.T(propio ? "Safari4.Pestana.EdadesPropias" : "Safari4.Pestana.EdadesEnlazadas"), [], Tabla: new TablaDefP
        {
            Id = id, SinNumero = true, Marcador = IdiomaInterfaz.T("Safari4.BuscarZona"), Ayuda = IdiomaInterfaz.T("Safari4.AyudaEdades"),
            Filas = c => [.. Enumerable.Range(0, Safari4Edicion.Mapas).Select(i => new FilaTablaP
            {
                Id = i, Nombre = TextosPkhex.Enum((SafariZoneType4)i), Min = 0, Max = byte.MaxValue,
                Leer = x => (long)Juego(x, propio).GetMapAge((SafariZoneType4)i),
                // SaveAgeGrid pone las doce edades y vuelca todas con FlushMapAges («Fix ages grid saving»): cada fila, sobre el conjunto que acaba de leer, deja las doce igual.
                Escribir = (x, v) => { var juego = Juego(x, propio); juego.SetMapAge((SafariZoneType4)i, (byte)Math.Clamp((long)v, 0, byte.MaxValue)); juego.FlushMapAges(); },
            })],
            Acciones =
            [
                new AccionTablaP("maximizar", L(propio ? "B_MaxAllSelf" : "B_MaxAllLink"), (_, filas) => [.. filas.Select(f => (f, (object)(long)byte.MaxValue))], IdiomaInterfaz.T("Safari4.AyudaMaximizar")),
                new AccionTablaP("cero", IdiomaInterfaz.T("Safari4.EdadesACero"), (_, filas) => [.. filas.Select(f => (f, (object)0L))], IdiomaInterfaz.T("Safari4.AyudaEdadesACero")),
            ],
        });
    }

    // ---------------- Ajustes del enlace ----------------

    private static SafariZoneLinkLeader4 Lider(ContextoP c) => Z(c).LinkLeader;

    private static IReadOnlyList<OpcionP> Versiones(ContextoP c)
    {
        var nombres = c.Textos.gamelist;
        return [.. Enum.GetValues<GameVersion>().Select(v => (int)v).Where(v => v is >= 0 and <= byte.MaxValue).Distinct().OrderBy(v => v)
            .Select(v => new OpcionP(v, $"{(v < nombres.Length && !string.IsNullOrWhiteSpace(nombres[v]) ? nombres[v] : ((GameVersion)v).ToString())} ({v})"))];
    }

    private static PestanaP AjustesEnlace()
    {
        var campos = new List<CampoP>
        {
            Entero("lider.marca", IdiomaInterfaz.T("Safari4.Lider.Marca"), c => Lider(c).Timestamp, long.MinValue, long.MaxValue, (c, v) => Lider(c).Timestamp = v, grupo: "lider"),
            Entero("lider.desfase", IdiomaInterfaz.T("Safari4.Lider.Desfase"), c => Lider(c).Offset, long.MinValue, long.MaxValue, (c, v) => Lider(c).Offset = v, grupo: "lider"),
            Marca("lider.enlazado", IdiomaInterfaz.T("Safari4.Lider.Enlazado"), c => Lider(c).IsLinked, (c, v) => Lider(c).IsLinked = v, "lider"),
            Entero("lider.genero", IdiomaInterfaz.T("Safari4.Lider.Genero"), c => Lider(c).Gender, 0, byte.MaxValue, (c, v) => Lider(c).Gender = (byte)v, grupo: "lider", ayuda: IdiomaInterfaz.T("Safari4.Lider.AyudaGenero")),
            // El idioma se escribe antes que el nombre: el Core codifica el nombre según el idioma guardado.
            Entero("lider.idioma", IdiomaInterfaz.T("Safari4.Lider.Idioma"), c => Lider(c).Language, 0, byte.MaxValue, (c, v) => Lider(c).Language = (byte)v, grupo: "lider", prioridad: 0),
            Opcion("lider.version", IdiomaInterfaz.T("Safari4.Lider.Version"), c => (byte)Lider(c).Version, Versiones, (c, v) => Lider(c).Version = (GameVersion)(byte)v, grupo: "lider"),
            Entero("lider.id", IdiomaInterfaz.T("Safari4.Lider.Id"), c => Lider(c).ID32, 0, uint.MaxValue, (c, v) => Lider(c).ID32 = (uint)v, grupo: "lider"),
            new()
            {
                Id = "lider.nombre", Etiqueta = IdiomaInterfaz.T("Safari4.Lider.Nombre"), Tipo = TipoP.Texto, Leer = c => Lider(c).OriginalTrainerName, Escribir = (c, v) => Lider(c).OriginalTrainerName = (string)v!, MaxLongitud = 7,
                GrupoEscritura = "lider", Prioridad = 1,
            },
        };
        return new PestanaP("lider", L("Tab_LinkSettings"), [new SeccionP(string.Empty, campos)]);
    }

    // ---------------- El editor ----------------

    public static EditorDefP? Crear(SaveFile sav)
    {
        if (!Aplica(sav)) return null;
        return new EditorDefP("safari4", TituloGen4.De("safari4"),
        [
            new PestanaP("general", L("Tab_General"), General()),
            Zonas(propio: true), Edades(propio: true), Zonas(propio: false), Edades(propio: false), AjustesEnlace(),
        ], Censo, IdiomaInterfaz.T("Partida.Especifico.safari4.Descripcion"));
    }
}
