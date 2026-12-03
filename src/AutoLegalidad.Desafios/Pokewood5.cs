// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Buffers.Binary;
using PKHeX.Core;

namespace AutoLegalidad.Desafios;

/// <summary>
/// Pokéwood (Pokéstar Studios) de Negro 2 y Blanco 2: el bloque 71 de la partida (0x25A00, 0x3E4 bytes). Lo que se sabe de cada byte sale del código del juego (Negro 2 español, ARM9 y overlays 23, 62 y 167)
/// y está validado en melonDS con copias autorizadas; el detalle, con las direcciones, está en <c>docs/pokewood-mecanismo.md</c>.
/// <list type="bullet">
/// <item>Siete campos de 40 bits, uno por película, en 0x00, 0x08, 0x10, 0x18, 0x350, 0x358 y 0x360: disponible, estrenada, final feliz, aviso de película nueva ya mostrado, final de culto, rodada alguna vez y final malo.</item>
/// <item>Ficha de cada película en 0x28 + 20·n: recaudación (i32, en millones, entre −9.999 y 9.999), los cuatro Pokémon que actuaron (u16: especie en los 11 bits bajos, forma y sexo en los altos), un u32 sin identificar,
/// «rodada» (+0x10) y los bits de qué Pokémon salieron como estrella (+0x12).</item>
/// <item>Puntos de estrella del cineasta en 0x348 (i16, de 0 a 99; el juego no pasa de 99).</item>
/// </list>
/// Una película «perfecta» es como las 40 de una partida terminada al 100 %: categorías 0-5 puestas, sin final malo. El juego no da las medallas de Pokéwood al cargar la partida (comprobado en melonDS):
/// las da tras cada estreno. Por eso el editor las deja en «lista para recoger» cuando se cumplen sus condiciones, como haría el juego.
/// Las sumas de comprobación del bloque y del pie las recalcula PKHeX al exportar (<c>SAV5.SetChecksums</c>).
/// </summary>
public static class DatosPokewood5
{
    public const int Bloque = 0x25A00;
    public const int Largo = 0x3E4;
    public const int Peliculas = 40;
    public const int RecaudacionMaxima = 9999;
    /// <summary>Recaudación de una película que nunca se ha rodado (la pone así el juego al iniciar el bloque, <c>0x02010FFC</c>).</summary>
    public const int RecaudacionInicial = -9999;
    public const int PuntosMaximos = 99;
    /// <summary>Última especie de la 5.ª generación.</summary>
    public const int EspecieMaxima = 649;
    /// <summary>Recaudación que pide la medalla «Taquillazo» (su pista dice «¡A ver si consigues 1000 millones de $!»; la ficha guarda millones).</summary>
    public const int RecaudacionTaquillazo = 1000;

    public enum Categoria { Disponible = 0, Estrenada = 1, FinalFeliz = 2, Aviso = 3, FinalCulto = 4, Rodada = 5, FinalMalo = 6 }

    private static readonly int[] DesplazamientoCategoria = [0x00, 0x08, 0x10, 0x18, 0x350, 0x358, 0x360];

    /// <summary>Las 13 series del cine (tabla de ov62 <c>0x21E69A4</c>): películas de cada una y su medalla (203-215).</summary>
    public static IReadOnlyList<(string Clave, int[] Peliculas, int Medalla)> Series { get; } =
    [
        ("juncoman", [0], 203),
        ("juncoman_contraataca", [1, 2], 204),
        ("juncobot", [3, 4, 5, 6], 205),
        ("invasores", [7, 8, 9, 10], 206),
        ("amorfus", [11, 12, 13, 14], 207),
        ("cronodisea", [15, 16, 17], 208),
        ("amor", [18, 19, 20], 209),
        ("puerta", [21, 22, 23], 210),
        ("oficinista", [24, 25, 26, 27], 211),
        ("niebla", [28, 29, 30], 212),
        ("recuerdo", [31, 32, 33, 34], 213),
        ("antifantasmas", [35, 36, 37, 38], 214),
        ("retorno", [39], 215),
    ];

    public const int MedallaEstrellaCeluloide = 216;
    public const int MedallaInterpreteSublime = 217;
    public const int MedallaTaquillazo = 218;
    public const int MedallaDebutCulto = 219;
    public const int MedallaCultoConsagrado = 220;

    /// <summary>
    /// Pokémon prestados al jugador en cada película (los primeros de cada archivo de <c>a/2/7/2</c>; la cabecera dice cuántos son del jugador), sin repetir. «Perfecta» los pone en una ficha vacía, porque con la lista
    /// vacía la pantalla del cine enseña «——————boy» y ningún icono. Son los mismos que lista Bulbapedia en cada película. Si la ficha ya tiene Pokémon (los que actuaron de verdad), no se tocan.
    /// </summary>
    private static readonly ushort[][] Reparto =
    [
        [447], [448], [448], [215], [215], [215], [215, 461], [507], [600], [629], [579, 552], [80], [80, 157], [121, 80], [578, 80], [577], [578], [579], [108], [352],
        [97], [582], [583], [584], [88], [88], [580], [299], [561], [561], [561], [602], [585], [615, 592], [547, 614], [288], [288], [289], [289], [448],
    ];

    public static IReadOnlyList<ushort> RepartoPrestado(int pelicula) => Reparto[pelicula];

    private static Span<byte> B(SaveFile sav) => ((SAV5B2W2)sav).Data.Slice(Bloque, Largo);
    private static int Ficha(int pelicula) => 0x28 + (20 * pelicula);

    public static bool Tiene(SaveFile sav, Categoria cat, int pelicula)
    {
        var b = B(sav);
        return ((b[DesplazamientoCategoria[(int)cat] + (pelicula >> 3)] >> (pelicula & 7)) & 1) != 0;
    }

    public static void Poner(SaveFile sav, Categoria cat, int pelicula, bool valor)
    {
        var b = B(sav);
        var o = DesplazamientoCategoria[(int)cat] + (pelicula >> 3);
        var m = (byte)(1 << (pelicula & 7));
        b[o] = valor ? (byte)(b[o] | m) : (byte)(b[o] & ~m);
    }

    public static int Recaudacion(SaveFile sav, int pelicula) => BinaryPrimitives.ReadInt32LittleEndian(B(sav)[Ficha(pelicula)..]);

    public static void PonerRecaudacion(SaveFile sav, int pelicula, long valor)
        => BinaryPrimitives.WriteInt32LittleEndian(B(sav)[Ficha(pelicula)..], (int)Math.Clamp(valor, RecaudacionInicial, RecaudacionMaxima));

    /// <summary>Especie del Pokémon <paramref name="k"/> (0-3) de la ficha; 0 = hueco vacío.</summary>
    public static int Especie(SaveFile sav, int pelicula, int k) => BinaryPrimitives.ReadUInt16LittleEndian(B(sav)[(Ficha(pelicula) + 4 + (2 * k))..]) & 0x7FF;

    /// <summary>Cambia la especie de un hueco de la ficha. Si la especie es otra, la forma y el sexo (bits altos) vuelven a cero; si es la misma, se conservan.</summary>
    public static void PonerEspecie(SaveFile sav, int pelicula, int k, long especie)
    {
        var s = B(sav)[(Ficha(pelicula) + 4 + (2 * k))..];
        var actual = BinaryPrimitives.ReadUInt16LittleEndian(s);
        var nueva = (ushort)Math.Clamp(especie, 0, EspecieMaxima);
        if ((actual & 0x7FF) != nueva)
            BinaryPrimitives.WriteUInt16LittleEndian(s, nueva);
    }

    /// <summary>«Rodada»: el juego pone la categoría 5 y el byte +0x10 de la ficha juntos al terminar un rodaje; aquí se leen de la categoría y se escriben los dos.</summary>
    public static void PonerRodada(SaveFile sav, int pelicula, bool valor)
    {
        Poner(sav, Categoria.Rodada, pelicula, valor);
        B(sav)[Ficha(pelicula) + 0x10] = (byte)(valor ? 1 : 0);
    }

    public static int Puntos(SaveFile sav) => BinaryPrimitives.ReadInt16LittleEndian(B(sav)[0x348..]);
    public static void PonerPuntos(SaveFile sav, long valor) => BinaryPrimitives.WriteInt16LittleEndian(B(sav)[0x348..], (short)Math.Clamp(valor, 0, PuntosMaximos));

    /// <summary>Nivel de estrella (1-5) según los puntos, como la tabla del juego (<c>0x020111EC</c>): menos de 20, 20-39, 40-69, 70-94 y 95-99.</summary>
    public static int Nivel(int puntos) => puntos switch { < 20 => 1, < 40 => 2, < 70 => 3, < 95 => 4, _ => 5 };

    /// <summary>Rellena una ficha vacía con el reparto prestado de la película.</summary>
    public static void RellenarReparto(SaveFile sav, int pelicula)
    {
        if (Especie(sav, pelicula, 0) != 0)
            return;
        var reparto = Reparto[pelicula];
        for (var k = 0; k < 4; k++)
            PonerEspecie(sav, pelicula, k, k < reparto.Length ? reparto[k] : 0);
    }

    private static bool Todas(SaveFile sav, Categoria cat, IEnumerable<int> peliculas) => peliculas.All(n => Tiene(sav, cat, n));
    private static IEnumerable<int> Las40 => Enumerable.Range(0, Peliculas);

    /// <summary>
    /// Las medallas de Pokéwood (203-220) cuyas condiciones cumple ya la partida, con las mismas reglas que aplica el juego tras cada estreno (ov62 <c>0x21E63A8</c>): cada serie con todas sus películas estrenadas,
    /// las 40 estrenadas, las 40 con final feliz, alguna o las 40 con final de culto, y alguna recaudación de 1.000 millones o más (esta la da un guion; la condición sale de su pista).
    /// </summary>
    public static IEnumerable<int> MedallasMerecidas(SaveFile sav)
    {
        foreach (var (_, pelis, medalla) in Series)
        {
            if (Todas(sav, Categoria.Estrenada, pelis))
                yield return medalla;
        }
        if (Todas(sav, Categoria.Estrenada, Las40)) yield return MedallaEstrellaCeluloide;
        if (Todas(sav, Categoria.FinalFeliz, Las40)) yield return MedallaInterpreteSublime;
        if (Las40.Any(n => Recaudacion(sav, n) >= RecaudacionTaquillazo)) yield return MedallaTaquillazo;
        if (Las40.Any(n => Tiene(sav, Categoria.FinalCulto, n))) yield return MedallaDebutCulto;
        if (Todas(sav, Categoria.FinalCulto, Las40)) yield return MedallaCultoConsagrado;
    }

    /// <summary>Deja en «lista para recoger» (como el juego, <c>0x200F98C</c>) las medallas merecidas que aún no estaban ni lista ni obtenida. No quita ninguna. Devuelve cuántas ha cambiado.</summary>
    public static int SincronizarMedallas(SaveFile sav)
    {
        var lista = ((SAV5B2W2)sav).Medals;
        var cambiadas = 0;
        foreach (var id in MedallasMerecidas(sav))
        {
            var m = lista[id];
            if (m.State is MedalState5.ObtainReady or MedalState5.Obtained)
                continue;
            m.State = MedalState5.ObtainReady;
            m.IsUnread = true;
            cambiadas++;
        }
        return cambiadas;
    }
}

/// <summary>
/// Pokéwood en el modelo de instalaciones: una instalación general (puntos de estrella) y una por cada serie del cine, con una película por modo. «Máximo» deja la película perfecta (ver <see cref="DatosPokewood5"/>);
/// no hay jefe. Cada cambio vuelve a mirar las medallas, porque el juego las concede tras cada estreno y no al cargar.
/// </summary>
public sealed class Pokewood5 : InstalacionDesafio
{
    /// <summary>La instalación general primero y después las 13 series, en el orden del cine.</summary>
    public static IReadOnlyList<Pokewood5> Todas { get; } = [new Pokewood5(-1), .. Enumerable.Range(0, DatosPokewood5.Series.Count).Select(i => new Pokewood5(i))];

    private readonly int _serie;

    private Pokewood5(int serie)
        : base(serie < 0 ? "pokewood5" : "pokewood5." + DatosPokewood5.Series[serie].Clave,
            Textos.Doble(serie < 0 ? "inst.5.pokewood" : "pokewood.serie." + DatosPokewood5.Series[serie].Clave), Textos.Doble("juego.pokewood"))
        => _serie = serie;

    public bool EsGeneral => _serie < 0;
    public override bool TieneJefe => false;
    public override bool Aplica(SaveFile sav) => sav is SAV5B2W2;

    private ModoDesafio[]? _modos;

    public override IReadOnlyList<ModoDesafio> Modos(SaveFile sav) => _modos ??= EsGeneral
        ? [new ModoDesafio("general", Textos.Doble("pokewood.modo.general"), NivelDesafio.NoAplica,
            [Campo("puntos", "pokewood.campo.puntos", RolCampo.Otro, DatosPokewood5.PuntosMaximos, s => DatosPokewood5.Puntos(s), Con(DatosPokewood5.PonerPuntos))])]
        : [.. DatosPokewood5.Series[_serie].Peliculas.Select(Pelicula)];

    private static Action<SaveFile, long> Con(Action<SaveFile, long> escribir) => (s, v) =>
    {
        escribir(s, v);
        DatosPokewood5.SincronizarMedallas(s);
    };

    private static ModoDesafio Pelicula(int n)
    {
        CampoDesafio Cat(string clave, DatosPokewood5.Categoria cat, long? max)
            => Campo(clave, "pokewood.campo." + clave, RolCampo.Casilla, max, s => DatosPokewood5.Tiene(s, cat, n) ? 1 : 0, Con((s, v) => DatosPokewood5.Poner(s, cat, n, v != 0)), tope: 1);
        var campos = new List<CampoDesafio>
        {
            Cat("disponible", DatosPokewood5.Categoria.Disponible, 1),
            Cat("estrenada", DatosPokewood5.Categoria.Estrenada, 1),
            Cat("final_feliz", DatosPokewood5.Categoria.FinalFeliz, 1),
            Cat("final_culto", DatosPokewood5.Categoria.FinalCulto, 1),
            // «Máximo» no lo escribe a 1: lo quita (ver EscribirMaximos). Su tope sigue siendo 1 para poder marcarlo a mano.
            Cat("final_malo", DatosPokewood5.Categoria.FinalMalo, null),
            Campo("rodada", "pokewood.campo.rodada", RolCampo.Casilla, 1, s => DatosPokewood5.Tiene(s, DatosPokewood5.Categoria.Rodada, n) ? 1 : 0,
                Con((s, v) => DatosPokewood5.PonerRodada(s, n, v != 0))),
            Campo("recaudacion", "pokewood.campo.recaudacion", RolCampo.Otro, DatosPokewood5.RecaudacionMaxima, s => DatosPokewood5.Recaudacion(s, n),
                Con((s, v) => DatosPokewood5.PonerRecaudacion(s, n, v)), minimo: DatosPokewood5.RecaudacionInicial),
        };
        for (var k = 0; k < 4; k++)
        {
            var h = k;
            campos.Add(Campo("pokemon" + (k + 1), new TextoDoble($"Pokémon {k + 1}", $"Pokémon {k + 1}"), RolCampo.Especie, null,
                s => DatosPokewood5.Especie(s, n, h), (s, v) => DatosPokewood5.PonerEspecie(s, n, h, v), tope: DatosPokewood5.EspecieMaxima));
        }
        return new ModoDesafio("pelicula" + n.ToString("00"), Textos.Doble("pokewood.pelicula." + n.ToString("00")), NivelDesafio.NoAplica, campos);
    }

    /// <summary>Número de película (0-39) de un modo de serie.</summary>
    public static int NumeroPelicula(ModoDesafio modo) => int.Parse(modo.Clave.AsSpan("pelicula".Length));

    protected override void EscribirMaximos(SaveFile sav, ModoDesafio modo)
    {
        base.EscribirMaximos(sav, modo);
        if (!EsGeneral)
            modo.Campo("final_malo").Escribir(sav, 0);
    }

    /// <summary>Tras «Máximo» en una película: aviso de película nueva ya visto (como en la partida al 100 %), reparto prestado si la ficha estaba vacía y medallas.</summary>
    protected override void Coherencia(SaveFile sav, ModoDesafio modo)
    {
        if (!EsGeneral)
        {
            var n = NumeroPelicula(modo);
            DatosPokewood5.Poner(sav, DatosPokewood5.Categoria.Aviso, n, true);
            DatosPokewood5.RellenarReparto(sav, n);
        }
        DatosPokewood5.SincronizarMedallas(sav);
    }
}
