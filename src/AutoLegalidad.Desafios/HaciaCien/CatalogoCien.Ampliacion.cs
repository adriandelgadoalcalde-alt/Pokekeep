// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>
/// Ampliación de «Hacia el 100 %» (tramo A de la 1.3.0, 4-dic-2026, «todas las cosas que pueden llegar a darte una estrella o te lleve a todas las estrellas»): lo que el juego da por completar
/// una actividad y la partida guarda en un dato que PKHeX nombra o que el repo ya contrastó con partidas reales. El inventario con archivo y línea de cada fila está en <c>docs/hacia-cien-inventario.md</c>.
/// Criterio de «Cumplir» (el de las misiones de Z-A): solo si marcarlo deja la partida igual que la deja el juego; si el juego entrega algo más (un Pokémon, un objeto, una recompensa) o el dato se deriva de
/// otro (un rango que sale de los puntos), el objetivo solo se mide y la regla lo dice.
/// </summary>
public static partial class CatalogoCien
{
    private static IEnumerable<ObjetivoCien> Ampliacion(SaveFile sav)
    {
        switch (sav)
        {
            case SAV4Pt:
                // pokeplatinum: FLAG_RECEIVED_LOCAL_DEX_DIPLOMA (0xAB) y FLAG_RECEIVED_NATIONAL_DEX_DIPLOMA (0xAC), contrastadas por la investigación de la web con la partida de Adrian.
                yield return DiplomasPorBandera("Sinnoh y Nacional", "Sinnoh and National", [171, 172], "Platino: banderas 171 (Sinnoh) y 172 (Nacional)", "Platinum: flags 171 (Sinnoh) and 172 (National)");
                break;
            case SAV4HGSS:
                // pokeheartgold: FLAG_SAW_JOHTO_DEX_CERTIFICATE (0x143) y FLAG_SAW_NATIONAL_DEX_CERTIFICATE (0x144).
                yield return DiplomasPorBandera("Johto y Nacional", "Johto and National", [323, 324], "HeartGold y SoulSilver: banderas 323 (Johto) y 324 (Nacional)", "HeartGold and SoulSilver: flags 323 (Johto) and 324 (National)");
                break;
            case SAV5B2W2:
                // FE_AWARD_LOCAL / FE_AWARD_NATIONAL de Negro 2 y Blanco 2 (0xDD y 0xDE).
                yield return DiplomasPorBandera("Teselia y Nacional", "Unova and National", [221, 222], "Negro 2 y Blanco 2: banderas 221 (Teselia) y 222 (Nacional)", "Black 2 and White 2: flags 221 (Unova) and 222 (National)");
                break;
            case SAV5BW:
                // FE_AWARD_LOCAL / FE_AWARD_NATIONAL de Negro y Blanco (0x11F y 0x120).
                yield return DiplomasPorBandera("Teselia y Nacional", "Unova and National", [287, 288], "Negro y Blanco: banderas 287 (Teselia) y 288 (Nacional)", "Black and White: flags 287 (Unova) and 288 (National)");
                break;
            case SAV6XY:
                // SYS_FLAG_C05R0302_AWARD_01-05 (0xA7A-0xA7E): Kalos Centro, Costa, Montaña, Kalos completa y Nacional.
                yield return DiplomasPorBandera("Kalos (Centro, Costa, Montaña y completa) y Nacional", "Kalos (Central, Coastal, Mountain and full) and National", [2682, 2683, 2684, 2685, 2686],
                    "X e Y: banderas 2682 a 2686", "X and Y: flags 2682 to 2686");
                yield return CastilloBatalla();
                break;
            case SAV6AO:
                // SYS_FLAG_ZUKAN_AWARD_CHI / _ZEN (0xBC6 y 0xBC7).
                yield return DiplomasPorBandera("Hoenn y Nacional", "Hoenn and National", [3014, 3015], "Rubí Omega y Zafiro Alfa: banderas 3014 (Hoenn) y 3015 (Nacional)", "Omega Ruby and Alpha Sapphire: flags 3014 (Hoenn) and 3015 (National)");
                break;
            case SAV8SWSH:
                foreach (var o in AmpliacionEspadaEscudo(sav))
                    yield return o;
                break;
            case SAV8LA:
                foreach (var o in AmpliacionArceus(sav))
                    yield return o;
                break;
            case SAV9SV:
                foreach (var o in AmpliacionEscarlataPurpura(sav))
                    yield return o;
                break;
        }
    }

    // ------------------------------------------------------------------ Ayudas de bloques y banderas

    private static uint Clave(string nombre) => (uint)FnvHash.HashFnv1a_64(nombre);

    private static SCBlock? BloqueDe(SaveFile s, uint clave)
        => s is ISCBlockArray a && SCBlockAccessor.TryGetBlock(a.AllBlocks, clave, out var b) ? b : null;

    /// <summary>Valor numérico de un bloque de Switch (0 si no existe o es booleano).</summary>
    private static long Numero(SaveFile s, uint clave)
        => BloqueDe(s, clave) is { } b && !b.Type.IsBoolean() ? Convert.ToInt64(b.GetValue()) : 0;

    private static bool Verdadero(SaveFile s, uint clave) => BloqueDe(s, clave) is { Type: SCTypeCode.Bool2 };

    /// <summary>Escribe un número con el tipo exacto del bloque (el Core no convierte).</summary>
    private static void PonerNumero(SaveFile s, uint clave, long valor)
    {
        if (BloqueDe(s, clave) is not { } b)
            return;
        object v = b.Type switch
        {
            SCTypeCode.Byte => (byte)valor,
            SCTypeCode.UInt16 => (ushort)valor,
            SCTypeCode.UInt32 => (uint)valor,
            SCTypeCode.UInt64 => (ulong)valor,
            SCTypeCode.SByte => (sbyte)valor,
            SCTypeCode.Int16 => (short)valor,
            SCTypeCode.Int32 => (int)valor,
            SCTypeCode.Int64 => valor,
            _ => throw new InvalidOperationException($"El bloque {clave:X8} no es numérico ({b.Type})."),
        };
        b.SetValue(v);
    }

    /// <summary>Un grupo de banderas de Switch que solo se mide: el juego las pone al completar la actividad y marcarlas no entregaría lo que entrega ella.</summary>
    private static ObjetivoCien? GrupoSoloMedir(SaveFile sav, string clave, TextoDoble nombre, TextoDoble regla, string[] bloques)
    {
        var claves = bloques.Select(Clave).ToArray();
        if (BloquesBool(sav, claves).Count == 0)
            return null;
        return new ObjetivoCien(clave, NivelCien.Resto, nombre, regla, EditorCien.Ninguno, EnElJuego,
            s => { var b = BloquesBool(s, claves); return new(b.Count(x => x.Type == SCTypeCode.Bool2), b.Count); }, null);
    }

    /// <summary>Un contador de Switch que solo se mide (sin «Cumplir»): <paramref name="meta"/> es lo que pide el juego.</summary>
    private static ObjetivoCien? ContadorSoloMedir(SaveFile sav, string clave, TextoDoble nombre, TextoDoble regla, uint bloque, long meta, long? valorCumplido = null)
    {
        if (BloqueDe(sav, bloque) is not { } b || b.Type.IsBoolean())
            return null;
        return new ObjetivoCien(clave, NivelCien.Resto, nombre, regla, EditorCien.Ninguno, EnElJuego,
            s => new(valorCumplido is { } v ? (Numero(s, bloque) == v ? meta : 0) : Math.Min(Numero(s, bloque), meta), meta), null);
    }

    /// <summary>
    /// Diplomas del director del juego, medidos por su bandera de entrega (el juego la pone al hablar con él, con la Pokédex pedida hecha). Sin «Cumplir»: marcarla sin la Pokédex dejaría
    /// una partida que dice haber recibido un diploma que no se ganó; se completa la Pokédex (su objetivo tiene «Cumplir») y se habla con el director.
    /// </summary>
    private static ObjetivoCien DiplomasPorBandera(string cuales, string whichEn, int[] banderas, string dondeEs, string dondeEn)
        => new("resto.diplomas", NivelCien.Resto, T($"Diplomas del director del juego: {cuales}", $"Game director diplomas: {whichEn}"),
            T($"El diploma se recibe hablando con el director del juego cuando la Pokédex pedida está completa; la partida guarda una bandera por diploma ({dondeEs}). Se completa la Pokédex y se habla con él.",
              $"The diploma is received by talking to the game director once the required Pokédex is complete; the save keeps one flag per diploma ({dondeEn}). Complete the Pokédex and talk to him."),
            EditorCien.Ninguno, EnElJuego, s => new(banderas.Count(b => Flag(s, b)), banderas.Length), null);

    /// <summary>Castillo Batalla de X e Y: el rango va de Barón (0) a Gran Duque (5). «Cumplir» deja rango y puntos como los deja el juego (<c>SetChateauByRank</c>: 1.000 puntos).</summary>
    private static ObjetivoCien CastilloBatalla()
        => new("resto.castillo", NivelCien.Resto, T("Castillo Batalla: Gran Duque", "Battle Chateau: Grand Duke"),
            T("Rango del Castillo Batalla al máximo, Gran Duque (rango 5 de 0 a 5, con los 1.000 puntos que el juego pide para él).", "Battle Chateau rank at the top, Grand Duke (rank 5 of 0 to 5, with the 1,000 points the game requires for it)."),
            EditorCien.Entrenador, EnEntrenador,
            s => new(((SAV6XY)s).SUBE.ChateauRank, 5),
            s => ((SAV6XY)s).SUBE.SetChateauByRank(5));

    // ------------------------------------------------------------------ Espada y Escudo

    private static readonly (int Zona, int Maximo)[] ZonasDiglett =
    [
        (201, 16), (202, 18), (203, 6), (204, 7), (205, 5), (206, 6), (207, 5), (208, 5), (209, 13), (210, 1), (211, 8), (221, 9), (222, 5), (223, 3), (224, 1), (231, 9),
    ];

    /// <summary>Los 150 Diglett de Alola de la Isla de la Armadura: una bandera por zona, una por cabeza (<c>_0</c>…<c>_N</c>) y la del trío de Diglett (<c>UnlockAllDiglett</c> de PKHeX).</summary>
    private static string[] BanderasDiglett()
        => [.. ZonasDiglett.SelectMany(z => (string[])[$"z_wr{z.Zona:0000}_F_DHIGUDA", .. Enumerable.Range(0, z.Maximo + 1).Select(i => $"z_wr{z.Zona:0000}_F_DHIGUDA_{i}")]), "z_wr0223_F_TRIO"];

    private static IEnumerable<ObjetivoCien> AmpliacionEspadaEscudo(SaveFile sav)
    {
        yield return EstrellasLiga();
        yield return CurriDex();

        // Diglett de Alola (Isla de la Armadura). «Cumplir» hace lo del botón de PKHeX: deja los 150 encontrados y pendientes de contárselos al hombre de los Diglett, que es quien da los premios.
        var diglett = BanderasDiglett().Select(Clave).ToArray();
        if (BloquesBool(sav, diglett).Count == diglett.Length)
            yield return new ObjetivoCien("resto.diglett", NivelCien.Resto, T("Diglett de Alola de la Isla de la Armadura", "Alolan Diglett of the Isle of Armor"),
                T("Los 150 Diglett de Alola encontrados (150 banderas de la partida). «Cumplir» hace lo que el botón de PKHeX: los deja encontrados y sin contar al hombre de los Diglett, que es quien entrega los premios.",
                  "All 150 Alolan Diglett found (150 save flags). \"Complete\" does what PKHeX's button does: it leaves them found and not yet reported to the Diglett man, who hands out the rewards."),
                EditorCien.Entrenador, EnEntrenador,
                s => { var b = BloquesBool(s, diglett); return new(b.Count(x => x.Type == SCTypeCode.Bool2), diglett.Length); },
                s => ((SAV8SWSH)s).UnlockAllDiglett());

        if (ContadorSoloMedir(sav, "resto.espadas", T("Espadas de la Justicia", "Swords of Justice"),
                T("La misión de Sonia en las Nieves de la Corona terminada (valor 8: Keldeo capturado y entregado). Se completa jugando: Keldeo es un Pokémon que hay que capturar y marcarla no lo entregaría.",
                  "Sonia's Crown Tundra quest finished (value 8: Keldeo caught and reported). It is completed by playing: Keldeo has to be caught and marking it would not hand him over."),
                0xCB135C68, 1, valorCumplido: 8) is { } espadas)
            yield return espadas;

        if (ContadorSoloMedir(sav, "resto.dojo", T("Vatios donados al Dojo Maestro", "Watts donated to the Master Dojo"),
                T("Progreso de las donaciones de vatios de 0 a 15; el 15 es completado. Se completa donando: cada donación abre algo en el Dojo y marcarlo no lo abriría.",
                  "Watt donation progress from 0 to 15; 15 is completed. It is completed by donating: each donation opens something in the Dojo and marking it would not open it."),
                0x0CBEB855, 15) is { } dojo)
            yield return dojo;

        if (ContadorSoloMedir(sav, "resto.sparring", T("Combates restringidos: los 18 tipos", "Restricted Sparring: all 18 types"),
                T("Tipos superados en los combates restringidos del Dojo, de 18. Cada tipo guarda además su racha y su equipo, que no se pueden inventar: se superan jugando.",
                  "Types cleared in the Dojo's Restricted Sparring, out of 18. Each type also stores its streak and team, which cannot be made up: they are cleared by playing."),
                0xBB1DE8EF, 18) is { } sparring)
            yield return sparring;
    }

    /// <summary>
    /// Las estrellas del anverso de la tarjeta de la Liga (hasta 5 con el juego base, 6 con la Isla de la Armadura y 7 con las Nieves de la Corona). Medido en Eden (4-dic-2026, bytes de <c>TrainerCard8</c>):
    /// las de base son <c>Data[0x177] + 1</c> (0 = inscrito, 1 = 3 medallas, 2 = 4, 3 = 7, 4 = campeón); con 5 el juego da la tarjeta por rota y pone una de fábrica, así que nunca se escribe más de 4.
    /// Las de los DLC son <c>0x1B6</c> (Isla de la Armadura) y <c>0x1B7</c> (Nieves de la Corona); <c>0x1B0</c> y <c>0x1B3</c> son el «7» grande y <c>0x174</c>-<c>0x176</c> el diseño del fondo (no se tocan).
    /// La tarjeta es una foto: no sigue a las medallas en vivo, solo se actualiza al reimprimirla en la máquina del Centro Pokémon. «Cumplir» sube el byte de base al valor de la historia sin bajarlo nunca
    /// (4 solo con 8 medallas y <c>FSYS_GAME_CLEAR</c>) y marca los DLC solo si su historia (<c>FSYS_R1_GAME_CLEAR</c> / <c>FSYS_R2_GAME_CLEAR</c>) está hecha.
    /// </summary>
    private static ObjetivoCien EstrellasLiga()
        => new("estrella.liga", NivelCien.Estrella, T("Estrellas de la tarjeta de la Liga", "League Card stars"),
            T("Las estrellas de la tarjeta de la Liga tal como está impresa (hasta 7: 5 de la historia y una por cada expansión). La tarjeta es una foto: no cambia al jugar, solo se actualiza al reimprimirla en la máquina del Centro Pokémon. «Cumplir» sube las estrellas hasta lo que ya has hecho en la historia, nunca más.",
              "The stars on the League Card as printed (up to 7: 5 from the story and one per expansion). The card is a snapshot: it does not change as you play, it only updates when you print it again at the machine in the Pokémon Center. \"Complete\" raises the stars up to what you have already done in the story, never beyond."),
            EditorCien.Ninguno, EnElJuego,
            s =>
            {
                var sw = (SAV8SWSH)s;
                var datos = sw.Blocks.TrainerCard.Data;
                var baseTarjeta = Math.Min((int)datos[EstrellasBase], 4) + 1;
                var dlc = (sw.SaveRevision >= 1 && datos[EstrellaIsla] == 1 ? 1 : 0) + (sw.SaveRevision >= 2 && datos[EstrellaCorona] == 1 ? 1 : 0);
                return new(baseTarjeta + dlc, 5 + sw.SaveRevision);
            },
            s =>
            {
                var sw = (SAV8SWSH)s;
                var datos = sw.Blocks.TrainerCard.Data;
                var medallas = sw.Badges;
                var historia = Verdadero(s, Clave("FSYS_GAME_CLEAR")) && medallas >= 8 ? 4 : medallas >= 7 ? 3 : medallas >= 4 ? 2 : medallas >= 3 ? 1 : 0;
                if (datos[EstrellasBase] < historia)
                    datos[EstrellasBase] = (byte)historia;
                if (sw.SaveRevision >= 1 && Verdadero(s, Clave("FSYS_R1_GAME_CLEAR")))
                    datos[EstrellaIsla] = 1;
                if (sw.SaveRevision >= 2 && Verdadero(s, Clave("FSYS_R2_GAME_CLEAR")))
                    datos[EstrellaCorona] = 1;
            });

    private const int EstrellasBase = 0x177;
    private const int EstrellaIsla = 0x1B6, EstrellaCorona = 0x1B7;

    /// <summary>La CurriDex del reverso de la tarjeta: 151 entradas (Serebii; la última da los utensilios dorados). Solo se mide la cifra impresa en la tarjeta, que es una foto: el bloque real de la CurriDex no tiene estructura en PKHeX.</summary>
    private static ObjetivoCien CurriDex()
        => new("resto.curridex", NivelCien.Resto, T("CurriDex de la tarjeta", "Card CurryDex"),
            T("Las 151 entradas de la CurriDex, según la cifra del reverso de la tarjeta de la Liga (foto de la última impresión: se actualiza al volver a imprimirla). Se completa cocinando; el dato real de la CurriDex no se puede leer.",
              "All 151 CurryDex entries, according to the figure on the back of the League Card (a snapshot of the last printing: it updates when you print it again). It is completed by cooking; the real CurryDex data cannot be read."),
            EditorCien.Ninguno, EnElJuego, s => new(Math.Min((int)((SAV8SWSH)s).Blocks.TrainerCard.CurryTypesOwned, 151), 151), null);

    // ------------------------------------------------------------------ Leyendas Arceus

    private static IEnumerable<ObjetivoCien> AmpliacionArceus(SaveFile sav)
    {
        // KExpeditionTeamRank (0-10): el rango sale de los puntos de investigación de la Pokédex, así que subirlo a mano lo dejaría incoherente con ellos.
        if (ContadorSoloMedir(sav, "resto.rango", T("Rango de la Brigada Galaxia", "Galaxy Expedition Team rank"),
                T("Rango de la Brigada Galaxia de 0 a 10. Sube con los puntos de investigación de la Pokédex y se recalcula al guardar el juego: se alcanza completando tareas de investigación.",
                  "Galaxy Expedition Team rank from 0 to 10. It rises with the Pokédex research points and is recalculated when the game saves: it is reached by completing research tasks."),
                0x50FE632A, 10) is { } rango)
            yield return rango;

        // FEVE_EV110100_END: la Pokédex completada (habilita la Flauta Azur). Es el efecto de las tareas, no su causa.
        if (GrupoSoloMedir(sav, "resto.pokedexcompleta", T("Pokédex de Hisui completada", "Hisui Pokédex completed"),
                T("La marca que pone el juego al completar la Pokédex de Hisui (habilita la Flauta Azur). Se completa con las tareas de investigación.", "The mark the game sets on completing the Hisui Pokédex (it enables the Azure Flute). It is completed through research tasks."),
                ["FEVE_EV110100_END"]) is { } completa)
            yield return completa;

        if (GrupoSoloMedir(sav, "resto.pokedexperfecta", T("Pokédex de Hisui perfecta", "Hisui Pokédex perfect"),
                T("La marca de «Pokédex perfecta» (todas las tareas de todas las especies al máximo). Se obtiene al llevar cada especie a perfecta.", "The \"perfect Pokédex\" mark (every task of every species at its maximum). It is earned by bringing each species to perfect."),
                ["FSYS_POKEDEX_COMPLETE_WITHOUT_EXCEPTION"]) is { } perfecta)
            yield return perfecta;

        // Batalla eterna de la ensoñación: la marca de la ficha del guardado sale con una racha de 50 (KRecordEternalBattleReverie y KCompletedEternalBattleReverie).
        const uint racha = 0xEB550C12, marca = 0xD6BD5654;
        if (BloqueDe(sav, racha) is { } r && !r.Type.IsBoolean() && BloqueDe(sav, marca) is not null)
            yield return new ObjetivoCien("resto.reverie", NivelCien.Resto, T("Batalla eterna de la ensoñación: racha de 50", "Eternal Battle Reverie: 50 streak"),
                T("Mejor racha de 50 o más en la Batalla eterna de la ensoñación, con la marca que el juego enseña en la ficha del guardado.", "Best streak of 50 or more in the Eternal Battle Reverie, with the mark the game shows on the save card."),
                EditorCien.Ninguno, EnElJuego,
                s => { var n = Numero(s, racha); return new(n >= 50 && Verdadero(s, marca) ? 50 : Math.Min(n, 49), 50); },
                s =>
                {
                    if (Numero(s, racha) < 50)
                        PonerNumero(s, racha, 50);
                    BloqueDe(s, marca)!.ChangeBooleanType(SCTypeCode.Bool2);
                });
    }

    // ------------------------------------------------------------------ Escarlata y Púrpura

    private static IEnumerable<ObjetivoCien> AmpliacionEscarlataPurpura(SaveFile sav)
    {
        // Recetas de bocadillos especiales: las dos listas de Mamá y las cinco de la Hierba Mística (FEVT_MOTHER_*_RECIPE_ADD_END y FEVT_SUB_047_RACIPE_*_RELEASE). Son banderas de «receta añadida».
        var bocadillos = new[]
        {
            "FEVT_MOTHER_NORMAL_RECIPE_ADD_END", "FEVT_MOTHER_MASTER_RECIPE_ADD_END", "FEVT_SUB_047_RACIPE_AMA_RELEASE", "FEVT_SUB_047_RACIPE_KARA_RELEASE",
            "FEVT_SUB_047_RACIPE_NIGA_RELEASE", "FEVT_SUB_047_RACIPE_SIO_RELEASE", "FEVT_SUB_047_RACIPE_SPA_RELEASE",
        };
        if (GrupoBloques(sav, "resto.bocadillos", T("Recetas de bocadillos especiales", "Special sandwich recipes"),
                T("Las recetas añadidas de Mamá (normal y maestra) y las cinco de la Hierba Mística. Son las banderas de «receta añadida»; los bocadillos se siguen haciendo en el picnic.",
                  "The recipes added by Mama (normal and master) and the five Herba Mystica ones. These are the \"recipe added\" flags; the sandwiches are still made at the picnic."),
                bocadillos) is { } b)
            yield return b;

        // Sala del Club de la Academia Arándano: encuentros, estilos de sala y estilos de lanzamiento de bola. «Cumplir» usa también la rutina de PKHeX que compra el tablero de apoyo.
        var sala = new[]
        {
            "FSYS_CLUB_ROOM_BALL_THROW_FORM_01", "FSYS_CLUB_ROOM_BALL_THROW_FORM_02", "FSYS_CLUB_ROOM_BALL_THROW_FORM_03",
            "FSYS_CLUB_ROOM_ENCOUNT_RELEASE_00", "FSYS_CLUB_ROOM_ENCOUNT_RELEASE_01", "FSYS_CLUB_ROOM_ENCOUNT_RELEASE_02", "FSYS_CLUB_ROOM_ENCOUNT_RELEASE_03",
            "FSYS_CLUB_ROOM_ROOM_STYLE_01", "FSYS_CLUB_ROOM_ROOM_STYLE_02", "FSYS_CLUB_ROOM_ROOM_STYLE_03",
        };
        if (GrupoBloques(sav, "resto.sala", T("Sala del Club: estilos y encuentros", "Club Room: styles and encounters"),
                T("Los tres estilos de lanzamiento de bola, los tres de sala y los cuatro encuentros de la Sala del Club de la Academia Arándano, con el tablero de apoyo comprado.",
                  "The three ball-throw styles, the three room styles and the four encounters of the Blueberry Academy Club Room, with the support board purchased."),
                sala, s => { if (BloqueDe(s, 0x08290F0F) is { Raw.Length: > 0 }) ((SAV9SV)s).UnlockAllThrowStyles(); }) is { } c)
            yield return c;

        // Efectos de cámara del disco índigo (FSYS_DLC2_PHOTO_DECO_00..11_RELEASE): los doce.
        if (GrupoBloques(sav, "resto.camaras", T("Efectos de cámara del disco índigo", "Indigo Disk camera effects"),
                T("Los doce efectos de decoración de las fotos desbloqueados.", "All twelve photo decoration effects unlocked."),
                [.. Enumerable.Range(0, 12).Select(i => $"FSYS_DLC2_PHOTO_DECO_{i:00}_RELEASE")]) is { } f)
            yield return f;

        // Leyendas del Camino de Arándano (Snacksworth): estado 2 = capturado. Hay que capturarlas, así que solo se mide.
        var estados = Enumerable.Range(13, 25).Select(i => Clave($"WEVT_S2_SUB_{i:000}_STATE")).ToArray();
        if (estados.Count(k => BloqueDe(sav, k) is { } x && !x.Type.IsBoolean()) == estados.Length)
            yield return new ObjetivoCien("resto.leyendascamino", NivelCien.Resto, T("Leyendas del Camino capturadas", "Snacksworth legendaries caught"),
                T("Las 25 legendarias que aparecen por el Camino de Snacksworth, capturadas (estado 2 de cada una). Se capturan jugando: marcarlas no daría el Pokémon.", "The 25 legendary Pokémon that show up on Snacksworth's road, caught (state 2 of each). They are caught by playing: marking them would not give the Pokémon."),
                EditorCien.Ninguno, EnElJuego, s => new(estados.Count(k => Numero(s, k) == 2), estados.Length), null);
    }
}
