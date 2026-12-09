// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Text.Json.Serialization;
using AutoLegalidad.Compartido;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Modelo;

namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>La carpeta del usuario elegida para el banco (solo URI y nombre), en la carpeta privada de la app.</summary>
public sealed record UbicacionGuardada(string Uri, string Nombre);

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.Never)]
[JsonSerializable(typeof(UbicacionGuardada))]
internal sealed partial class UbicacionJson : JsonSerializerContext;

/// <summary>Una fila de la comparación: lo de uno y lo del otro, y si difieren.</summary>
public sealed record FilaComparacion(string Grupo, string Etiqueta, string A, string B, bool Difiere)
{
    public string Accesible => Difiere ? TextosBanco.ComparacionDistinta(Etiqueta, A, B) : TextosBanco.ComparacionIgual(Etiqueta, A);
}

public static class ModeloComparacion
{
    private static string Lista(IReadOnlyList<string> l, int i) => i >= 0 && i < l.Count ? l[i] : "#" + i;

    /// <summary>Compara dos Pokémon: datos generales, estadísticas, IV, EV, movimientos y origen. Los nombres son los del Core en el idioma de los datos; ninguna cifra se calcula a mano.</summary>
    public static IReadOnlyList<FilaComparacion> Comparar(PKM a, PKM b, GameStrings t)
    {
        var filas = new List<FilaComparacion>();
        void F(string grupo, string etiqueta, string x, string y) => filas.Add(new FilaComparacion(grupo, etiqueta, x, y, x != y));
        string Esp(PKM p) => p.Species == 0 ? "-" : Lista(t.Species, p.Species) + (p.Form > 0 ? " (" + NombreForma(p, t) + ")" : string.Empty);
        string Hab(PKM p) => p.Format < 3 ? TextosBanco.NoAplica : Lista(t.Ability, p.Ability);
        string Nat(PKM p) => p.Format < 3 ? TextosBanco.NoAplica : Lista(t.Natures, (int)p.Nature);
        string Obj(PKM p) => p.HeldItem == 0 ? TextosBanco.Ninguno : Lista(t.Item, p.HeldItem);

        var G = TextosBanco.GrupoGeneral;
        F(G, TextosBanco.Especie, Esp(a), Esp(b));
        F(G, TextosBanco.Mote, FichaBanco.Mote(a) is { Length: > 0 } ma ? ma : TextosBanco.Ninguno, FichaBanco.Mote(b) is { Length: > 0 } mb ? mb : TextosBanco.Ninguno);
        F(G, TextosBanco.Nivel, a.CurrentLevel.ToString(), b.CurrentLevel.ToString());
        F(G, TextosBanco.Naturaleza, Nat(a), Nat(b));
        F(G, TextosBanco.Habilidad, Hab(a), Hab(b));
        F(G, TextosBanco.Objeto, Obj(a), Obj(b));
        F(G, TextosBanco.Variocolor, a.IsShiny ? TextosBanco.Si : TextosBanco.No, b.IsShiny ? TextosBanco.Si : TextosBanco.No);

        var S = TextosBanco.GrupoEstadisticas;
        (string, int, int)[] stats =
        [
            (TextosBanco.PS, a.Stat_HPMax, b.Stat_HPMax), (TextosBanco.Ataque, a.Stat_ATK, b.Stat_ATK), (TextosBanco.Defensa, a.Stat_DEF, b.Stat_DEF),
            (TextosBanco.AtaqueEspecial, a.Stat_SPA, b.Stat_SPA), (TextosBanco.DefensaEspecial, a.Stat_SPD, b.Stat_SPD), (TextosBanco.Velocidad, a.Stat_SPE, b.Stat_SPE),
        ];
        foreach (var (n, x, y) in stats) F(S, n, x.ToString(), y.ToString());

        var I = TextosBanco.GrupoIv;
        (string, int, int)[] ivs =
        [
            (TextosBanco.PS, a.IV_HP, b.IV_HP), (TextosBanco.Ataque, a.IV_ATK, b.IV_ATK), (TextosBanco.Defensa, a.IV_DEF, b.IV_DEF),
            (TextosBanco.AtaqueEspecial, a.IV_SPA, b.IV_SPA), (TextosBanco.DefensaEspecial, a.IV_SPD, b.IV_SPD), (TextosBanco.Velocidad, a.IV_SPE, b.IV_SPE),
        ];
        foreach (var (n, x, y) in ivs) F(I, n, x.ToString(), y.ToString());

        var E = TextosBanco.GrupoEv;
        (string, int, int)[] evs =
        [
            (TextosBanco.PS, a.EV_HP, b.EV_HP), (TextosBanco.Ataque, a.EV_ATK, b.EV_ATK), (TextosBanco.Defensa, a.EV_DEF, b.EV_DEF),
            (TextosBanco.AtaqueEspecial, a.EV_SPA, b.EV_SPA), (TextosBanco.DefensaEspecial, a.EV_SPD, b.EV_SPD), (TextosBanco.Velocidad, a.EV_SPE, b.EV_SPE),
        ];
        foreach (var (n, x, y) in evs) F(E, n, x.ToString(), y.ToString());

        var M = TextosBanco.GrupoMovimientos;
        for (var i = 0; i < 4; i++)
        {
            string Mov(PKM p) => p.GetMove(i) == 0 ? TextosBanco.Ninguno : Lista(t.Move, p.GetMove(i));
            F(M, TextosBanco.MovimientoNumero(i + 1), Mov(a), Mov(b));
        }

        var O = TextosBanco.GrupoOrigen;
        string Juego(PKM p) => p.Version.IsValidSavedVersion() ? NombresJuego.Oficial(p.Version) : TextosBanco.NoConsta;
        F(O, TextosBanco.JuegoDeOrigen, Juego(a), Juego(b));
        F(O, TextosBanco.GeneracionDeOrigen, a.Generation.ToString(), b.Generation.ToString());
        F(O, TextosBanco.EntrenadorOriginal, a.OriginalTrainerName.Length > 0 ? a.OriginalTrainerName : TextosBanco.NoConsta, b.OriginalTrainerName.Length > 0 ? b.OriginalTrainerName : TextosBanco.NoConsta);
        F(O, TextosBanco.NivelDeEncuentro, a.MetLevel > 0 ? a.MetLevel.ToString() : TextosBanco.NoConsta, b.MetLevel > 0 ? b.MetLevel.ToString() : TextosBanco.NoConsta);
        F(O, TextosBanco.Formato, a.Extension.ToUpperInvariant(), b.Extension.ToUpperInvariant());
        return filas;
    }

    private static string NombreForma(PKM p, GameStrings t)
    {
        try
        {
            var formas = FormConverter.GetFormList(p.Species, t.Types, t.forms, GameInfo.GenderSymbolUnicode, p.Context);
            return p.Form < formas.Length && formas[p.Form].Length > 0 ? formas[p.Form] : TextosBanco.FormaNumero(p.Form);
        }
        catch (Exception ex) when (ex is ArgumentException or IndexOutOfRangeException) { return TextosBanco.FormaNumero(p.Form); }
    }
}

/// <summary>El progreso de una generación: especies de la Pokédex nacional de esa generación y cuántas hay en el banco, normales y variocolor.</summary>
public sealed record FilaProgresoGeneracion(int Generacion, int Total, int Normales, int Variocolor, IReadOnlyList<int> Faltan, IReadOnlyList<int> FaltanVariocolor)
{
    public double FraccionNormales => Total == 0 ? 0 : (double)Normales / Total;
    public double FraccionVariocolor => Total == 0 ? 0 : (double)Variocolor / Total;
}

/// <summary>El progreso del banco frente a la Pokédex nacional (M4): especies y formas, normales y variocolor, y el desglose por generación.</summary>
public sealed record ProgresoBanco(int TotalEspecies, int Especies, int EspeciesVariocolor, int TotalFormas, int Formas, int FormasVariocolor, IReadOnlyList<FilaProgresoGeneracion> Generaciones)
{
    public double FraccionEspecies => TotalEspecies == 0 ? 0 : (double)Especies / TotalEspecies;
    public double FraccionVariocolor => TotalEspecies == 0 ? 0 : (double)EspeciesVariocolor / TotalEspecies;
    public double FraccionFormas => TotalFormas == 0 ? 0 : (double)Formas / TotalFormas;
    public double FraccionFormasVariocolor => TotalFormas == 0 ? 0 : (double)FormasVariocolor / TotalFormas;
}

public static class ModeloProgreso
{
    /// <summary>Primera especie de cada generación en la Pokédex nacional (la 1 empieza en Bulbasaur; Meltan y Melmetal cuentan en la 7.ª, como los de Let's Go).</summary>
    private static readonly int[] InicioGeneracion = [1, 152, 252, 387, 494, 650, 722, 810, 906];

    private static readonly Lazy<(int MaxEspecie, IReadOnlySet<(int Especie, int Forma)> Formas)> Universo = new(Calcular);

    /// <summary>Especies de la Pokédex nacional que conoce el Core más reciente.</summary>
    public static int TotalEspecies => Universo.Value.MaxEspecie;
    /// <summary>Formas que existen fuera del combate (sin Megaevoluciones ni formas solo de batalla), contando cada especie con al menos su forma normal.</summary>
    public static int TotalFormas => Universo.Value.Formas.Count;

    private static (int, IReadOnlySet<(int, int)>) Calcular()
    {
        // Las formas se miran en las tablas de los juegos donde el Core las guarda; la mayor cuenta de formas de cada especie manda. Los índices de forma son los mismos entre juegos para la misma especie.
        var tablas = new IPersonalTable[] { PersonalTable.ZA, PersonalTable.SV, PersonalTable.SWSH, PersonalTable.USUM, PersonalTable.AO, PersonalTable.B2W2, PersonalTable.HGSS };
        var max = tablas.Max(t => (int)t.MaxSpeciesID);   // ZA solo trae las especies de su región; la nacional llega con la mayor de todas
        var formas = new HashSet<(int, int)>();
        for (var s = 1; s <= max; s++)
        {
            var n = 1;
            foreach (var tabla in tablas)
            {
                if (s > tabla.MaxSpeciesID) continue;
                var pi = tabla[(ushort)s];
                if (pi is IPersonalFormInfo fi) n = Math.Max(n, (int)fi.FormCount);
            }
            for (var f = 0; f < n; f++)
                if (f == 0 || !FormInfo.IsBattleOnlyForm((ushort)s, (byte)f, 9)) formas.Add((s, f));
        }
        return (max, formas);
    }

    public static int GeneracionDe(int especie)
    {
        for (var g = InicioGeneracion.Length - 1; g >= 0; g--) if (especie >= InicioGeneracion[g]) return g + 1;
        return 1;
    }

    /// <summary>Calcula el progreso con las entradas del banco (sin las de la papelera). Los huevos no cuentan: todavía no son esa especie.</summary>
    public static ProgresoBanco Calcular(IEnumerable<EntradaBanco> entradas)
    {
        var (max, formasUniverso) = Universo.Value;
        var activas = entradas.Where(e => !e.EnPapelera && !e.Huevo && e.Especie is > 0 && e.Especie <= max).ToList();
        var normales = activas.Select(e => e.Especie).ToHashSet();
        var brillos = activas.Where(e => e.Variocolor).Select(e => e.Especie).ToHashSet();
        var formas = activas.Select(e => (e.Especie, e.Forma)).Where(formasUniverso.Contains).ToHashSet();
        var formasBrillo = activas.Where(e => e.Variocolor).Select(e => (e.Especie, e.Forma)).Where(formasUniverso.Contains).ToHashSet();
        var filas = new List<FilaProgresoGeneracion>();
        for (var g = 0; g < InicioGeneracion.Length; g++)
        {
            var desde = InicioGeneracion[g]; var hasta = g + 1 < InicioGeneracion.Length ? InicioGeneracion[g + 1] - 1 : max;
            hasta = Math.Min(hasta, max);
            var todas = Enumerable.Range(desde, hasta - desde + 1).ToList();
            filas.Add(new FilaProgresoGeneracion(g + 1, todas.Count, todas.Count(normales.Contains), todas.Count(brillos.Contains),
                [.. todas.Where(s => !normales.Contains(s))], [.. todas.Where(s => !brillos.Contains(s))]));
        }
        return new ProgresoBanco(max, normales.Count, brillos.Count, formasUniverso.Count, formas.Count, formasBrillo.Count, filas);
    }
}
