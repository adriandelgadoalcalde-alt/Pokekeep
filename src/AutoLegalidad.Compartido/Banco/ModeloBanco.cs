// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Lo último que se supo de la legalidad de un Pokémon del banco (el análisis del Core al guardarlo). «Sin analizar» no es un veredicto: no se filtra como legal ni como ilegal.</summary>
public enum EstadoLegalBanco { SinAnalizar = 0, Legal = 1, Ilegal = 2 }

/// <summary>
/// Una fila del índice del banco (X38): lo necesario para listar, filtrar y buscar sin abrir los archivos. El Pokémon vive en su propio archivo estándar (<see cref="Archivo"/>, <c>.pk*</c> sin cifrar) y el índice
/// se puede reconstruir desde los archivos: lo único que NO sale de ellos (favorito, etiquetas, papelera, fecha) se conserva en la copia <c>.bak</c> del índice.
/// </summary>
/// <param name="Id">Identificador estable (16 hexadecimales); va también en el nombre del archivo, entre corchetes.</param>
/// <param name="Archivo">Nombre del archivo en el depósito.</param>
/// <param name="Extension">Extensión del formato (<c>pk9</c>, <c>pk4</c>...); de ella sale cómo se lee, no del tamaño.</param>
/// <param name="Contexto">Contexto del Core (<see cref="EntityContext"/>).</param>
/// <param name="Generacion">Generación de ORIGEN del Pokémon (donde se capturó o creó).</param>
/// <param name="Juego">Versión de origen (<see cref="GameVersion"/>); 0 si el formato no la guarda (Gen. 1 y 2).</param>
/// <param name="Legalidad">Veredicto del Core al guardarlo.</param>
/// <param name="Huella">SHA-256 de lo guardado del Pokémon (parte de caja descifrada): dos iguales son el mismo Pokémon, copiado dos veces.</param>
/// <param name="Individuo">SHA-256 de lo que identifica a UN Pokémon y no cambia al subirlo de nivel, evolucionarlo o moverlo de formato.</param>
public sealed record EntradaBanco(
    string Id,
    string Archivo,
    string Extension,
    int Contexto,
    int Especie,
    int Forma,
    bool Variocolor,
    bool Huevo,
    int Nivel,
    string Apodo,
    int Generacion,
    int Juego,
    int Tipo1,
    int Tipo2,
    EstadoLegalBanco Legalidad,
    string Huella,
    string Individuo,
    int Bytes,
    DateTime Guardado,
    bool Favorito = false,
    IReadOnlyList<string>? Etiquetas = null,
    bool EnPapelera = false,
    DateTime? Eliminado = null,
    string? Caja = null)
{
    public IReadOnlyList<string> EtiquetasOVacio => Etiquetas ?? [];

    /// <summary>El nombre del Pokémon: su mote si lo tiene; si no, la especie (con su forma si es una forma con nombre).</summary>
    public string Titulo(GameStrings t)
        => Apodo.Length > 0 ? Apodo : NombreEspecie(t);

    public string NombreEspecie(GameStrings t) => Especie > 0 && Especie < t.Species.Count ? t.Species[Especie] : "#" + Especie;

    /// <summary>La forma con nombre («Alola», «Hembra»...) o vacío si es la forma normal o el Core no la nombra.</summary>
    public string NombreForma(GameStrings t)
    {
        if (Forma == 0) return string.Empty;
        try
        {
            var formas = FormConverter.GetFormList((ushort)Especie, t.Types, t.forms, GameInfo.GenderSymbolUnicode, (EntityContext)Contexto);
            return Forma < formas.Length ? formas[Forma] : string.Empty;
        }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException) { return string.Empty; }
    }

    public string NombreJuego => Juego > 0 && ((GameVersion)Juego).IsValidSavedVersion() ? FichaBanco.NombreDeJuego((GameVersion)Juego) : string.Empty;
}

/// <summary>El índice completo tal y como se guarda (<c>indice.json</c>). <paramref name="Cajas"/> (I-06) son las cajas con nombre en su orden, también las vacías; un índice anterior no las trae.</summary>
public sealed record IndiceBanco(int Version, IReadOnlyList<EntradaBanco> Entradas, IReadOnlyList<string>? Cajas = null)
{
    public const int VersionActual = 1;
}

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.Never)]
[JsonSerializable(typeof(IndiceBanco))]
internal sealed partial class BancoJson : JsonSerializerContext;

/// <summary>Cómo se calcula lo que el banco sabe de un Pokémon al guardarlo: datos del índice, huellas y legalidad. Todo sale del Core; nada se inventa.</summary>
public static class FichaBanco
{
    /// <summary>Huella del Pokémon guardado: SHA-256 de su parte de caja descifrada (<c>DecryptedBoxData</c>). La parte de equipo (nivel actual, PS) no cuenta: el mismo Pokémon sacado de la caja o del equipo tiene la misma huella.</summary>
    public static string Huella(PKM pk)
    {
        var guardado = new byte[pk.SIZE_STORED];
        pk.WriteDecryptedDataStored(guardado);
        // El formato entra en la huella: los mismos bytes en dos formatos (un PK4 y un PK5 en blanco) no son el mismo Pokémon.
        return Convert.ToHexString(SHA256.HashData([.. Encoding.ASCII.GetBytes(pk.Extension + ":"), .. guardado]));
    }

    /// <summary>
    /// Lo que identifica a UN Pokémon aunque cambie: personalidad (PID y constante de cifrado), entrenador original, juego de origen y los IV; en Gen. 1 y 2, que no tienen PID, los IV y el entrenador. No incluye especie
    /// ni nivel (evolucionar o subir de nivel no lo convierte en otro) ni movimientos.
    /// </summary>
    public static string Individuo(PKM pk)
    {
        var s = pk.Format < 3
            ? $"gb|{pk.TID16}|{pk.OriginalTrainerName}|{pk.GetIVs()}"
            : $"pid|{pk.EncryptionConstant}|{pk.PID}|{pk.TID16}|{pk.SID16}|{pk.OriginalTrainerName}|{(int)pk.Version}|{pk.GetIVs()}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    }

    /// <summary>El tipo de la especie normalizado a la numeración de <see cref="MoveType"/> (también en Gen. 1 y 2); -1 si no hay segundo tipo.</summary>
    public static (int Tipo1, int Tipo2) Tipos(PKM pk)
    {
        if (pk.PersonalInfo is not IPersonalType pt) return (-1, -1);
        int T(byte crudo) => (int)((MoveType)crudo).GetMoveTypeGeneration((byte)pk.Format);
        var a = T(pt.Type1); var b = T(pt.Type2);
        return (a, b == a ? -1 : b);
    }

    /// <summary>
    /// Cómo se analiza la legalidad al guardar. Por defecto, el análisis del Core como lo hace PKHeX con una casilla de caja; cada lado puede poner el suyo (Android lo hace con su caché y su cerrojo del Core).
    /// Un Pokémon vacío o un análisis que falla sale como «sin analizar».
    /// </summary>
    public static Func<PKM, EstadoLegalBanco> AnalizadorDeLegalidad { get; set; } = AnalizarConElCore;

    /// <summary>Cómo se escribe el nombre de la edición de un Pokémon («Pokémon Espada»). Por defecto, el nombre que da el Core; cada lado puede poner el suyo.</summary>
    public static Func<GameVersion, string> NombreDeJuego { get; set; } = v => v.ToString();

    private static EstadoLegalBanco AnalizarConElCore(PKM pk)
    {
        if (pk.Species == 0) return EstadoLegalBanco.SinAnalizar;
        try { return new LegalityAnalysis(pk, StorageSlotType.Box).Valid ? EstadoLegalBanco.Legal : EstadoLegalBanco.Ilegal; }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException or InvalidOperationException or NullReferenceException) { return EstadoLegalBanco.SinAnalizar; }
    }

    public static EstadoLegalBanco Legalidad(PKM pk) => AnalizadorDeLegalidad(pk);

    /// <summary>Nombre del archivo en el depósito: el de PKHeX de escritorio (<c>FileNameWithoutExtension</c>, sin caracteres no válidos) más la marca del banco <c>[pkb-id]</c> y la extensión.</summary>
    public static string NombreArchivo(PKM pk, string id)
    {
        // Sin caracteres de control ni sin asignar (un Pokémon sin mote en blanco trae basura U+FFFF en el nombre): un proveedor de SAF puede rechazarlos o escaparlos.
        var limpio = new string([.. pk.FileNameWithoutExtension.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) is not (UnicodeCategory.Control or UnicodeCategory.OtherNotAssigned or UnicodeCategory.Format or UnicodeCategory.PrivateUse))]);
        var baseNombre = PathUtil.CleanFileName(limpio).Trim();
        if (baseNombre.Length == 0) baseNombre = "Pokemon";
        if (baseNombre.Length > 80) baseNombre = baseNombre[..80].TrimEnd();
        return $"{baseNombre} [pkb-{id}].{pk.Extension}";
    }

    /// <summary>Los bytes del archivo: exactamente lo que escribe «Exportar archivo» y PKHeX de escritorio (<c>.pk*</c> sin cifrar, con la parte de equipo).</summary>
    public static byte[] Bytes(PKM pk)
    {
        var datos = new byte[pk.SIZE_PARTY];
        pk.WriteDecryptedDataParty(datos);
        return datos;
    }

    /// <summary>El mote si lo tiene y se puede leer: sin caracteres de control ni sin asignar (un formato en blanco guarda basura U+FFFF que se pintaba como un título vacío).</summary>
    public static string Mote(PKM pk)
    {
        if (!pk.IsNicknamed) return string.Empty;
        var m = new string([.. pk.Nickname.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) is not (UnicodeCategory.Control or UnicodeCategory.OtherNotAssigned or UnicodeCategory.Format or UnicodeCategory.PrivateUse))]).Trim();
        return m.Any(char.IsLetterOrDigit) ? m : string.Empty;
    }

    /// <summary>La fila del índice de un Pokémon recién leído o guardado.</summary>
    public static EntradaBanco Entrada(PKM pk, string id, string archivo, byte[] bytes, DateTime guardado, EstadoLegalBanco? legalidad = null)
    {
        var (t1, t2) = Tipos(pk);
        return new EntradaBanco(id, archivo, pk.Extension, (int)pk.Context, pk.Species, pk.Form, pk.IsShiny, pk.IsEgg, pk.CurrentLevel, Mote(pk),
            pk.Generation, (int)pk.Version, t1, t2, legalidad ?? Legalidad(pk), Huella(pk), Individuo(pk), bytes.Length, guardado);
    }

    /// <summary>
    /// Lee un Pokémon de un archivo del banco: primero por la extensión (el Core confunde PK5 con BK4 y PA9 con PK9 al adivinar por el tamaño); si no es de un formato descifrado conocido (un <c>.ek*</c> cifrado, por
    /// ejemplo), por el reconocimiento de archivos del Core. Null si los datos no valen.
    /// </summary>
    public static PKM? Leer(byte[] bytes, string extension)
    {
        var ext = extension.TrimStart('.').ToLowerInvariant();
        var pk = PlantillaEquipo.Leer(new MiembroPlantilla(ext, 0, Convert.ToBase64String(bytes)));
        if (pk is not null) return pk;
        try { return FileUtil.TryGetPKM(bytes, out var p, "." + ext) && p is not null && p.Species != 0 ? p : null; }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException or InvalidOperationException) { return null; }
    }
}

public enum Tri3 { DaIgual, Si, No }

public enum OrdenBanco { Reciente, Pokedex, Nombre, Nivel }

/// <summary>Lo que se pide al listar el banco: búsqueda libre y filtros por especie, tipo, juego de origen, variocolor y legalidad (M2). Todo vacío = todo el banco.</summary>
public sealed record FiltroBanco(
    string Texto = "",
    int Especie = 0,
    int Tipo = -1,
    int Juego = 0,
    Tri3 Variocolor = Tri3.DaIgual,
    Tri3 Legal = Tri3.DaIgual,
    bool SoloFavoritos = false,
    string Etiqueta = "",
    OrdenBanco Orden = OrdenBanco.Reciente,
    string? Caja = null)
{
    /// <summary>Valor de <see cref="Caja"/> para «sin caja»; null es «cualquier caja».</summary>
    public const string SinCaja = "";

    public bool HayFiltros => Texto.Length > 0 || Especie != 0 || Tipo >= 0 || Juego != 0 || Variocolor != Tri3.DaIgual || Legal != Tri3.DaIgual || SoloFavoritos || Etiqueta.Length > 0 || Caja is not null;

    /// <summary>Los que cumplen el filtro (sin los de la papelera; ésos se listan aparte), en el orden pedido.</summary>
    public IReadOnlyList<EntradaBanco> Aplicar(IEnumerable<EntradaBanco> entradas, GameStrings t)
    {
        var texto = Texto.Trim();
        var q = entradas.Where(e => !e.EnPapelera);
        if (Especie != 0) q = q.Where(e => e.Especie == Especie);
        if (Tipo >= 0) q = q.Where(e => e.Tipo1 == Tipo || e.Tipo2 == Tipo);
        if (Juego != 0) q = q.Where(e => e.Juego == Juego);
        if (Variocolor != Tri3.DaIgual) q = q.Where(e => e.Variocolor == (Variocolor == Tri3.Si));
        // «Legal» e «ilegal» no incluyen lo que aún no se ha analizado: no se asegura nada que no se sepa.
        if (Legal == Tri3.Si) q = q.Where(e => e.Legalidad == EstadoLegalBanco.Legal);
        else if (Legal == Tri3.No) q = q.Where(e => e.Legalidad == EstadoLegalBanco.Ilegal);
        if (SoloFavoritos) q = q.Where(e => e.Favorito);
        if (Etiqueta.Length > 0) q = q.Where(e => e.EtiquetasOVacio.Contains(Etiqueta, StringComparer.CurrentCultureIgnoreCase));
        if (Caja is not null) q = q.Where(e => Caja.Length == 0 ? string.IsNullOrEmpty(e.Caja) : string.Equals(e.Caja, Caja, StringComparison.CurrentCultureIgnoreCase));
        if (texto.Length > 0)
            q = q.Where(e => Coincide(e.Titulo(t), texto) || Coincide(e.NombreEspecie(t), texto) || Coincide(e.NombreForma(t), texto) || e.EtiquetasOVacio.Any(x => Coincide(x, texto)) || Coincide(e.NombreJuego, texto));
        return Orden switch
        {
            OrdenBanco.Pokedex => [.. q.OrderBy(e => e.Especie).ThenBy(e => e.Forma).ThenByDescending(e => e.Guardado)],
            OrdenBanco.Nombre => [.. q.OrderBy(e => e.Titulo(t), StringComparer.CurrentCultureIgnoreCase).ThenByDescending(e => e.Guardado)],
            OrdenBanco.Nivel => [.. q.OrderByDescending(e => e.Nivel).ThenBy(e => e.Especie)],
            _ => [.. q.OrderByDescending(e => e.Guardado).ThenBy(e => e.Especie)],
        };
    }

    private static bool Coincide(string texto, string buscado) => texto.Contains(buscado, StringComparison.CurrentCultureIgnoreCase);
}

/// <summary>Un grupo de Pokémon repetidos: los idénticos (misma huella) o varias versiones del mismo Pokémon (mismo individuo, distinta huella).</summary>
public sealed record GrupoDuplicados(bool Identicos, IReadOnlyList<EntradaBanco> Entradas);

public static class ModeloDuplicados
{
    /// <summary>
    /// Agrupa los de la papelera fuera. Primero los idénticos (misma huella); después, de lo que queda, las versiones del mismo Pokémon (mismo individuo con huellas distintas: se guardó antes y después de subir de nivel, por
    /// ejemplo). Un grupo siempre tiene al menos dos.
    /// </summary>
    public static IReadOnlyList<GrupoDuplicados> Buscar(IEnumerable<EntradaBanco> entradas)
    {
        var activas = entradas.Where(e => !e.EnPapelera).ToList();
        var grupos = new List<GrupoDuplicados>();
        foreach (var g in activas.GroupBy(e => e.Huella).Where(g => g.Count() > 1))
            grupos.Add(new GrupoDuplicados(true, [.. g.OrderBy(e => e.Guardado)]));
        // Un representante por huella: así «tres copias idénticas» no cuenta además como «versiones» de sí mismas.
        var representantes = activas.GroupBy(e => e.Huella).Select(g => g.OrderBy(e => e.Guardado).First());
        foreach (var g in representantes.GroupBy(e => e.Individuo).Where(g => g.Count() > 1))
            grupos.Add(new GrupoDuplicados(false, [.. g.OrderBy(e => e.Guardado)]));
        return grupos;
    }

    /// <summary>Qué copias sobran de un grupo de idénticos: todas menos la favorita o, si ninguna lo es, la más antigua.</summary>
    public static IReadOnlyList<EntradaBanco> Sobrantes(GrupoDuplicados grupo)
    {
        var conservar = grupo.Entradas.FirstOrDefault(e => e.Favorito) ?? grupo.Entradas.OrderBy(e => e.Guardado).First();
        return [.. grupo.Entradas.Where(e => e.Id != conservar.Id)];
    }
}
