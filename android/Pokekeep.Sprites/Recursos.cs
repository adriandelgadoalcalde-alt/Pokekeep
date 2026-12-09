// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Security.Cryptography;

namespace Pokekeep.Sprites;

/// <summary>
/// Origen de los recursos de PKHeX por nombre (<c>Resources.ResourceManager.GetObject(nombre)</c> en el original). Lo devuelto es COMPARTIDO e inmutable:
/// quien quiera modificarlo debe clonarlo antes (<see cref="SpriteImage.Clone"/>). Un nombre sin recurso devuelve null (el compositor lo trata como PKHeX).
/// </summary>
public interface IRecursosSprites
{
    SpriteImage? Obtener(string nombre);
}

/// <summary>
/// Paquetes que se leen POR RANGO (auditoría A-01, dic-2026): solo los bytes del recurso pedido, sin cargar el paquete entero. En Android, el descriptor del asset
/// (los <c>.pkpack</c> van sin comprimir); en el PC y las pruebas, el fichero.
/// </summary>
public interface IPaquetesPorRango
{
    /// <summary>Bytes reales del paquete (para compararlos con el manifiesto).</summary>
    long Longitud(string archivo);

    /// <summary>Los bytes <c>[desplazamiento, desplazamiento + longitud)</c> del paquete.</summary>
    byte[] Leer(string archivo, long desplazamiento, int longitud);
}

/// <summary>Paquetes de una carpeta, leídos por rango con <see cref="RandomAccess"/>.</summary>
public sealed class PaquetesEnCarpeta(string carpeta) : IPaquetesPorRango
{
    public long Longitud(string archivo) => new FileInfo(Path.Combine(carpeta, archivo)).Length;

    public byte[] Leer(string archivo, long desplazamiento, int longitud)
    {
        using var h = File.OpenHandle(Path.Combine(carpeta, archivo));
        var b = new byte[longitud];
        var leidos = 0;
        while (leidos < longitud)
        {
            var n = RandomAccess.Read(h, b.AsSpan(leidos), desplazamiento + leidos);
            if (n == 0) throw new EndOfStreamException("El paquete " + archivo + " acaba antes de lo que dice su manifiesto.");
            leidos += n;
        }
        return b;
    }
}

/// <summary>
/// Huellas de paquete ya comprobadas en esta instalación (A-01: la huella de un paquete se calcula una sola vez por versión instalada, no en cada sesión). La clave es el
/// ARCHIVO más el SHA-256 del manifiesto: si una versión nueva cambia el paquete, cambia la huella y se vuelve a comprobar. Solo la huella no basta: hay paquetes idénticos
/// (vista-rojo y vista-azul) y comprobar uno no dice nada del archivo del otro.
/// </summary>
public interface IRegistroHuellas
{
    bool Comprobada(string archivo, string sha256);
    void Anotar(string archivo, string sha256);
}

/// <summary>Un fichero vacío por huella comprobada, en la carpeta indicada (en Android, la caché de la app).</summary>
public sealed class RegistroHuellasEnCarpeta(string carpeta) : IRegistroHuellas
{
    private string Ruta(string archivo, string sha256) => Path.Combine(carpeta, Path.GetFileName(archivo) + "." + sha256.ToLowerInvariant());

    public bool Comprobada(string archivo, string sha256) => File.Exists(Ruta(archivo, sha256));

    public void Anotar(string archivo, string sha256)
    {
        try { Directory.CreateDirectory(carpeta); File.WriteAllBytes(Ruta(archivo, sha256), []); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } // sin registro se vuelve a comprobar la próxima vez: nunca impide dibujar
    }
}

/// <summary>
/// Recursos leidos de los paquetes generados por <c>herramientas\generar-sprites-android.ps1</c>. Dos formas de leer un paquete:
/// <list type="bullet">
/// <item>entero (<c>Func&lt;string, byte[]&gt;</c>): se carga la primera vez que se pide un recurso suyo y se guarda (paquetes pequeños, herramientas de generación);</item>
/// <item>por rango (<see cref="IPaquetesPorRango"/>, auditoría A-01): solo se leen los bytes del recurso; el paquete no se guarda. Antes de la primera lectura se comprueba
/// el paquete (tamaño y SHA-256, leyendo por trozos de 1 MB) si se pidió.</item>
/// </list>
/// Cada sprite se decodifica bajo demanda con <see cref="PngLite"/> o <see cref="WebpLite"/> y se guarda en una cache LRU con tope de bytes.
/// </summary>
public sealed class RecursosEmpaquetados : IRecursosSprites
{
    private readonly Manifiesto _manifiesto;
    private readonly Func<string, byte[]>? _abrirPaquete;
    private readonly IPaquetesPorRango? _porRango;
    private readonly bool _comprobarPorRango;
    private readonly IRegistroHuellas? _registro;
    private readonly bool[] _comprobados;
    private readonly byte[]?[] _paquetes;
    private readonly long _tope;
    private readonly object _cierre = new();
    private readonly Dictionary<string, LinkedListNode<(string Nombre, SpriteImage? Imagen, long Bytes)>> _cache = new(StringComparer.Ordinal);
    private readonly LinkedList<(string Nombre, SpriteImage? Imagen, long Bytes)> _orden = new();
    private long _bytesCache;

    public RecursosEmpaquetados(Manifiesto manifiesto, Func<string, byte[]> abrirPaquete, long topeCacheBytes = 24L * 1024 * 1024)
    {
        _manifiesto = manifiesto; _abrirPaquete = abrirPaquete; _tope = topeCacheBytes;
        _paquetes = new byte[]?[manifiesto.Paquetes.Count];
        _comprobados = new bool[manifiesto.Paquetes.Count];
    }

    /// <summary>Lectura por rango: no se guarda ningún paquete. Con <paramref name="comprobarHuella"/>, cada paquete se comprueba contra el manifiesto antes de su primera lectura
    /// (una vez por versión instalada si hay <paramref name="registro"/>); un paquete alterado o truncado lanza <see cref="InvalidDataException"/> y no se dibuja.</summary>
    public RecursosEmpaquetados(Manifiesto manifiesto, IPaquetesPorRango paquetes, long topeCacheBytes = 24L * 1024 * 1024, bool comprobarHuella = true, IRegistroHuellas? registro = null)
    {
        _manifiesto = manifiesto; _porRango = paquetes; _comprobarPorRango = comprobarHuella; _registro = registro; _tope = topeCacheBytes;
        _paquetes = new byte[]?[manifiesto.Paquetes.Count];
        _comprobados = new bool[manifiesto.Paquetes.Count];
    }

    public Manifiesto Manifiesto => _manifiesto;

    public bool Contiene(string nombre) => _manifiesto.Recursos.ContainsKey(nombre);

    public long BytesEnCache { get { lock (_cierre) return _bytesCache; } }
    public int SpritesEnCache { get { lock (_cierre) return _cache.Count; } }
    /// <summary>Bytes de paquetes ENTEROS retenidos en memoria (con lectura por rango, siempre 0).</summary>
    public long BytesPaquetesCargados { get { lock (_cierre) return _paquetes.Sum(p => p?.LongLength ?? 0); } }

    /// <summary>Descarta los paquetes cargados y la cache (presion de memoria: <c>OnTrimMemory</c> en Android).</summary>
    public void Liberar()
    {
        lock (_cierre) { Array.Clear(_paquetes); _cache.Clear(); _orden.Clear(); _bytesCache = 0; }
    }

    /// <summary>
    /// Comprueba ya, fuera del cierre, los paquetes que aún no lo están (lectura por rango con huella): para hacerlo en segundo plano al arrancar y que el primer sprite de un
    /// juego no pague la lectura de su paquete entero. Devuelve los paquetes que no casan con su huella (no se marcan: al pedirlos lanzan como siempre).
    /// </summary>
    public IReadOnlyList<string> ComprobarPendientes(CancellationToken cancelar = default)
    {
        var malos = new List<string>();
        if (_porRango is null || !_comprobarPorRango) return malos;
        for (var i = 0; i < _manifiesto.Paquetes.Count; i++)
        {
            cancelar.ThrowIfCancellationRequested();
            lock (_cierre) if (_comprobados[i]) continue;
            try
            {
                Comprobar(_manifiesto.Paquetes[i]);
                lock (_cierre) _comprobados[i] = true;
            }
            catch (InvalidDataException) { malos.Add(_manifiesto.Paquetes[i].Archivo); }
        }
        return malos;
    }

    private void Comprobar(PaqueteInfo p)
    {
        if (_registro?.Comprobada(p.Archivo, p.Sha256) == true) return;
        long longitud;
        try { longitud = _porRango!.Longitud(p.Archivo); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { throw new InvalidDataException("No se puede leer el paquete de sprites " + p.Archivo + ".", ex); }
        if (longitud != p.Bytes) throw new InvalidDataException($"El paquete de sprites {p.Archivo} mide {longitud} bytes y su manifiesto dice {p.Bytes}.");
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        const int trozo = 1 << 20;
        for (long d = 0; d < p.Bytes; d += trozo)
        {
            try { sha.AppendData(_porRango.Leer(p.Archivo, d, (int)Math.Min(trozo, p.Bytes - d))); }
            catch (Exception ex) when (ex is IOException) { throw new InvalidDataException("El paquete de sprites " + p.Archivo + " no se puede leer entero.", ex); }
        }
        if (!string.Equals(Convert.ToHexString(sha.GetHashAndReset()), p.Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("El paquete de sprites no coincide con su huella: " + p.Archivo);
        _registro?.Anotar(p.Archivo, p.Sha256);
    }

    /// <summary>Los bytes del recurso dentro de su paquete. Se llama con el cierre tomado.</summary>
    private ReadOnlySpan<byte> Crudo(in EntradaRecurso e)
    {
        var p = _manifiesto.Paquetes[e.Paquete];
        if (_porRango is not null)
        {
            if (_comprobarPorRango && !_comprobados[e.Paquete]) { Comprobar(p); _comprobados[e.Paquete] = true; }
            try { return _porRango.Leer(p.Archivo, e.Desplazamiento, e.Longitud); }
            catch (Exception ex) when (ex is IOException) { throw new InvalidDataException("No se puede leer el recurso del paquete " + p.Archivo + ".", ex); }
        }
        var paquete = _paquetes[e.Paquete] ??= _abrirPaquete!(p.Archivo);
        return paquete.AsSpan(checked((int)e.Desplazamiento), e.Longitud);
    }

    /// <summary>Los bytes del PNG ORIGINAL de PKHeX (sin recodificar), o null si no existe. Para <c>ISpriteSource.TryGetPng</c>.</summary>
    public byte[]? ObtenerPng(string nombre)
    {
        lock (_cierre)
        {
            if (!_manifiesto.Recursos.TryGetValue(nombre, out var e)) return null;
            return Crudo(e).ToArray();
        }
    }

    public SpriteImage? Obtener(string nombre)
    {
        lock (_cierre)
        {
            if (_cache.TryGetValue(nombre, out var nodo))
            {
                _orden.Remove(nodo); _orden.AddFirst(nodo);
                return nodo.Value.Imagen;
            }
            if (!_manifiesto.Recursos.TryGetValue(nombre, out var e)) return null; // los candidatos que no existen son normales (cadena de respaldo de PKHeX): no es un aviso
            var crudo = Crudo(e);
            var img = WebpLite.EsWebp(crudo) ? WebpLite.Decodificar(crudo) : PngLite.Decodificar(crudo);   // X53b: los paquetes de PLA y SV llevan WebP sin perdida
            var bytes = (long)img.Pixels.Length;
            var n = _orden.AddFirst((nombre, img, bytes));
            _cache[nombre] = n;
            _bytesCache += bytes;
            while (_bytesCache > _tope && _orden.Count > 1)
            {
                var ultimo = _orden.Last!;
                _orden.RemoveLast(); _cache.Remove(ultimo.Value.Nombre); _bytesCache -= ultimo.Value.Bytes;
            }
            return img;
        }
    }
}
