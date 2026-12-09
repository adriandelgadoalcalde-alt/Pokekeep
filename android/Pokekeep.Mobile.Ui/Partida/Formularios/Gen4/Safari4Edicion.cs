// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Partida.Formularios.Gen4;

/// <summary>
/// La lógica del borrador de una zona del Safari de HeartGold/SoulSilver (PK-SAV-215, <c>SAV_Safari4</c> y <c>SafariArea4Editor</c>), sin pantalla: cómo se guardan los 30 objetos de la zona en el borrador, cómo se derivan
/// de ellos los campos del objeto elegido y a la inversa, y lo que hace pulsar una casilla del visor. La pantalla (<c>VisorSafariVm</c>) y las pruebas llaman a las mismas funciones.
/// <para>El borrador de los 30 objetos es UN campo con 120 bytes en el orden del Core (<see cref="SafariZoneObject4"/>: tipo, X, altura Y, profundidad Z), no 120 campos: así abrir una zona cuesta lo mismo que abrir cualquier otra
/// y «distinto de la partida» es una comparación de bytes. El objeto elegido (tipo, X, Z, Y) se edita con campos normales que se derivan de esos bytes y escriben en ellos (<c>Deriva</c>).</para>
/// </summary>
internal static class Safari4Edicion
{
    public const int Objetos = SafariZoneArea4.BlockCount;
    public const int BytesObjetos = Objetos * SafariZoneObject4.SIZE;
    public const int Mapas = (int)SafariZoneType4.Desert + 1;

    /// <summary>Los ids de los campos de una zona, todos con el prefijo de su elemento de la colección.</summary>
    public sealed record Ids(string Prefijo)
    {
        public string Mapa => Prefijo + ".mapa";
        public string Cuenta => Prefijo + ".cuenta";
        public string Auto => Prefijo + ".auto";
        public string Visor => Prefijo + ".visor";
        public string Seleccion => Prefijo + ".sel";
        public string Tipo => Prefijo + ".tipo";
        public string X => Prefijo + ".x";
        public string Z => Prefijo + ".z";
        public string Y => Prefijo + ".y";
        public string Mover => Prefijo + ".mover";
        public string Quitar => Prefijo + ".quitar";
        public string Vaciar => Prefijo + ".vaciar";
        public string Archivo => Prefijo + ".archivo";
        public VisorZonaP Visores => new(Mapa, Seleccion, Tipo, X, Z, Y, Mover);
    }

    // ---------------- los 120 bytes del borrador ----------------

    /// <summary>Los objetos de la zona tal como están en la partida, con el tipo ya recortado al último de la lista (el formulario lo hace al cargar la rejilla).</summary>
    public static byte[] Leer(SafariZoneArea4 area, int tipoMaximo)
    {
        var bytes = new byte[BytesObjetos];
        for (var k = 0; k < Objetos; k++)
        {
            var o = area.Objects[k];
            o.Type = (SafariZoneObjectType4)Math.Min((int)o.Type, tipoMaximo);
            o.Write(bytes.AsSpan(k * SafariZoneObject4.SIZE, SafariZoneObject4.SIZE));
        }
        return bytes;
    }

    /// <summary>El borrador de los objetos (una copia; si el campo no se pudo leer, 30 objetos vacíos).</summary>
    public static byte[] Bytes(ContextoP c, string idVisor) => c.Valor(idVisor) is byte[] b && b.Length == BytesObjetos ? (byte[])b.Clone() : new byte[BytesObjetos];

    public static SafariZoneObject4 Objeto(ReadOnlySpan<byte> bytes, int k) => new(bytes.Slice(k * SafariZoneObject4.SIZE, SafariZoneObject4.SIZE));

    public static SafariZoneObject4[] Lista(ReadOnlySpan<byte> bytes)
    {
        var l = new SafariZoneObject4[Objetos];
        for (var k = 0; k < l.Length; k++) l[k] = Objeto(bytes, k);
        return l;
    }

    private static void Poner(byte[] bytes, int k, SafariZoneObject4 o) => o.Write(bytes.AsSpan(k * SafariZoneObject4.SIZE, SafariZoneObject4.SIZE));

    /// <summary>Cuántos de los 30 objetos no están vacíos: lo que cuenta la casilla «Auto» (<c>UpdateAutoCount</c>).</summary>
    public static int Ocupados(ReadOnlySpan<byte> bytes)
    {
        var n = 0;
        for (var k = 0; k < Objetos; k++) if (!Objeto(bytes, k).IsEmpty) n++;
        return n;
    }

    /// <summary>La fila (0 a 29) que se ve en la casilla (x, z): la última que la cubre, porque las filas de más abajo se dibujan encima (<c>FindObject</c>). -1 si no hay ninguna.</summary>
    public static int Buscar(ReadOnlySpan<byte> bytes, int x, int z)
    {
        for (var k = Objetos - 1; k >= 0; k--)
        {
            var o = Objeto(bytes, k);
            if (o.IsEmpty) continue;
            var (w, d) = SafariZoneMap4.GetSize(o.Type);
            if (x >= o.X && x < o.X + w && z >= o.Z && z < o.Z + d) return k;
        }
        return -1;
    }

    public static SafariZoneType4 Mapa(ContextoP c, Ids ids) => (SafariZoneType4)Math.Clamp((int)c.Entero(ids.Mapa), 0, Mapas - 1);

    /// <summary>Fila elegida (0 a 29) según el campo «Objeto», de 1 a 30.</summary>
    public static int Elegida(ContextoP c, Ids ids) => (int)Math.Clamp(c.Entero(ids.Seleccion), 1, Objetos) - 1;

    /// <summary>La zona entera según el borrador, con el mismo contenido que dejaría el formulario al pasar la rejilla al Core (<c>SaveData</c>).</summary>
    public static SafariZoneArea4 AreaDeBorrador(ContextoP c, Ids ids)
    {
        var area = new SafariZoneArea4(new byte[SafariZoneArea4.SIZE]) { Map = Mapa(c, ids), Count = (byte)Math.Clamp(c.Entero(ids.Cuenta), 0, Objetos) };
        var bytes = Bytes(c, ids.Visor);
        for (var k = 0; k < Objetos; k++) area.Objects[k] = Objeto(bytes, k);
        return area;
    }

    // ---------------- derivaciones del borrador ----------------

    private static Dictionary<string, object?> DeObjeto(Ids ids, SafariZoneObject4 o) => new()
    {
        [ids.Tipo] = (long)(byte)o.Type, [ids.X] = (long)o.X, [ids.Z] = (long)o.Z, [ids.Y] = (long)o.Y,
    };

    /// <summary>Cambia el objeto elegido: los campos tipo, X, Z e Y pasan a los 120 bytes.</summary>
    public static IReadOnlyDictionary<string, object?> AlCambiarObjeto(ContextoP c, Ids ids)
    {
        var bytes = Bytes(c, ids.Visor);
        var k = Elegida(c, ids);
        Poner(bytes, k, new SafariZoneObject4 { Type = (SafariZoneObjectType4)(byte)c.Entero(ids.Tipo), X = (byte)c.Entero(ids.X), Z = (byte)c.Entero(ids.Z), Y = (byte)c.Entero(ids.Y) });
        return new Dictionary<string, object?> { [ids.Visor] = bytes };
    }

    /// <summary>Cambia el objeto elegido: sus cuatro campos se leen de la fila nueva.</summary>
    public static IReadOnlyDictionary<string, object?> AlElegirObjeto(ContextoP c, Ids ids) => DeObjeto(ids, Objeto(Bytes(c, ids.Visor), Elegida(c, ids)));

    /// <summary>«Quitar objeto» (el Alt-clic del visor, <c>View_Map_ObjectDeleteRequested</c>): la fila elegida pasa a tipo 0 y 0, 0, 0.</summary>
    public static IReadOnlyDictionary<string, object?> AlQuitar(ContextoP c, Ids ids)
    {
        var bytes = Bytes(c, ids.Visor);
        Poner(bytes, Elegida(c, ids), default);
        var r = DeObjeto(ids, default);
        r[ids.Visor] = bytes;
        return r;
    }

    /// <summary>«Borrar todo» (<c>B_ClearAll_Click</c>, <c>Area.ClearObjects</c>): los 30 objetos vacíos y la cuenta a 0; el mapa se queda.</summary>
    public static IReadOnlyDictionary<string, object?> AlVaciar(ContextoP c, Ids ids)
    {
        var r = DeObjeto(ids, default);
        r[ids.Visor] = new byte[BytesObjetos];
        r[ids.Cuenta] = 0L;
        return r;
    }

    /// <summary>Casilla «Auto»: al apagarla, el cuadro del número se queda con lo que contaba el formulario (<c>UpdateAutoCount</c>).</summary>
    public static IReadOnlyDictionary<string, object?> AlCambiarAuto(ContextoP c, Ids ids)
        => c.Marca(ids.Auto) ? new Dictionary<string, object?>() : new Dictionary<string, object?> { [ids.Cuenta] = (long)Ocupados(Bytes(c, ids.Visor)) };

    /// <summary>Importar una zona (<c>B_Import_Click</c>: <c>Area.Read</c> y <c>LoadData</c>): mapa, cuenta y objetos del archivo pasan al borrador; el archivo se consume.</summary>
    public static IReadOnlyDictionary<string, object?> AlImportar(ContextoP c, Ids ids, int tipoMaximo)
    {
        var r = new Dictionary<string, object?> { [ids.Archivo] = null };
        if (c.Valor(ids.Archivo) is not byte[] datos || datos.Length != SafariZoneArea4.SIZE) return r;
        var area = new SafariZoneArea4(datos);
        var bytes = Leer(area, tipoMaximo);
        r[ids.Mapa] = (long)Math.Min(Mapas - 1, (int)area.Map);
        r[ids.Cuenta] = (long)Math.Min(Objetos, (int)area.Count);
        r[ids.Visor] = bytes;
        var k = Elegida(c, ids);
        foreach (var kv in DeObjeto(ids, Objeto(bytes, k))) r[kv.Key] = kv.Value;
        return r;
    }

    /// <summary>Exportar la zona como queda en el borrador (<c>B_Export_Click</c>: <c>SaveData</c> y <c>Area.Write</c>), con el orden y la cuenta automáticos si «Auto» está marcada.</summary>
    public static byte[] Exportar(ContextoP c, Ids ids)
    {
        var datos = new byte[SafariZoneArea4.SIZE];
        AreaDeBorrador(c, ids).Write(datos, c.Marca(ids.Auto));
        return datos;
    }

    // ---------------- lo que hace pulsar el visor ----------------

    /// <summary>
    /// Pulsar la casilla (x, z) del visor. Si hay un objeto, lo elige (el clic sobre un objeto de <c>SafariArea4View</c>). Si está vacía, y con «Mover» apagado, ocupa la primera fila libre con X, Z y la altura del terreno
    /// (<c>View_Map_EmptyTileClicked</c>; el tipo de la fila se queda como estaba). Con «Mover» encendido, y un objeto elegido que no está vacío, lo lleva a esa casilla (el equivalente táctil de editar sus tres números).
    /// Devuelve el motivo si no se puede (la zona ya tiene 30 objetos), o null.
    /// </summary>
    public static string? Tocar(ModeloEditorPartida m, CampoP visor, int x, int z)
    {
        var v = visor.Visor ?? throw new InvalidOperationException("El campo no es un visor de zona.");
        var c = m.Ctx;
        var bytes = Bytes(c, visor.Id);
        var fila = Buscar(bytes, x, z);
        CampoP Campo(string id) => m.Campos.First(f => f.Id == id);
        if (fila >= 0) return m.Poner(Campo(v.Seleccion), (long)(fila + 1));
        var y = Math.Max(0, SafariZoneMap4.GetHeight((SafariZoneType4)Math.Clamp((int)c.Entero(v.Mapa), 0, Mapas - 1), x, z));
        var elegida = (int)Math.Clamp(c.Entero(v.Seleccion), 1, Objetos) - 1;
        int destino;
        if (c.Marca(v.Mover) && !Objeto(bytes, elegida).IsEmpty) destino = elegida;
        else
        {
            destino = -1;
            for (var k = 0; k < Objetos; k++) if (Objeto(bytes, k).IsEmpty) { destino = k; break; }
            if (destino < 0) return IdiomaInterfaz.T("Safari4.ZonaLlena");
        }
        string? r = null;
        if (destino != elegida) r = m.Poner(Campo(v.Seleccion), (long)(destino + 1));
        r ??= m.Poner(Campo(v.X), (long)x);
        r ??= m.Poner(Campo(v.Z), (long)z);
        r ??= m.Poner(Campo(v.Y), (long)y);
        return r;
    }

    /// <summary>Resumen de un objeto: «Banco · X 12 · Z 9 · Y 8» y, si lo hay, qué le pasa en el terreno (solapa con otro, no cabe).</summary>
    public static string Resumen(ContextoP c, Ids ids, byte[] bytes, int k)
    {
        var o = Objeto(bytes, k);
        if (o.IsEmpty) return IdiomaInterfaz.T("Safari4.FilaVacia");
        var nombres = c.Textos.safariblocks;
        var nombre = (int)o.Type < nombres.Length ? nombres[(int)o.Type] : ((int)o.Type).ToString();
        var texto = IdiomaInterfaz.F("Safari4.ResumenObjeto", nombre, o.X, o.Z, o.Y);
        var lista = Lista(bytes);
        var colocacion = new SafariZonePlacement4[Objetos];
        SafariZoneMap4.Evaluate(Mapa(c, ids), lista, colocacion);
        var p = colocacion[k];
        if ((p & SafariZonePlacement4.Overlap) != 0) texto += " · " + IdiomaInterfaz.T("Safari4.Solapa");
        if ((p & SafariZonePlacement4.Unplaceable) != 0) texto += " · " + IdiomaInterfaz.T("Safari4.FueraTerreno");
        return texto;
    }

    /// <summary>Qué dice el visor de la zona entera: cuántos objetos hay y cuántos solapan o no caben.</summary>
    public static string ResumenZona(ContextoP c, Ids ids)
    {
        var bytes = Bytes(c, ids.Visor);
        var colocacion = new SafariZonePlacement4[Objetos];
        SafariZoneMap4.Evaluate(Mapa(c, ids), Lista(bytes), colocacion);
        var solapan = colocacion.Count(p => (p & SafariZonePlacement4.Overlap) != 0);
        var fuera = colocacion.Count(p => (p & SafariZonePlacement4.Unplaceable) != 0);
        return IdiomaInterfaz.F("Safari4.ResumenZona", Ocupados(bytes), Objetos, solapan, fuera);
    }
}
