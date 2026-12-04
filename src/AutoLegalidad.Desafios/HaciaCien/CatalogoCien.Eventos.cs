// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>
/// «Hacia el 100 %» en Gen 1-2 y 6-9 (3-dic-2026, «todo ha de ser también para generación 9 con sus respectivos eventos»): Hall de la Fama y campeones, sellos, títulos, diplomas,
/// amuletos y los eventos de Escarlata/Púrpura (con sus DLC) y Leyendas Z-A. Fuente: el inventario <c>Pokekeep-trabajo\misiones\inventario-100-gen1-2-6-9.md</c>; solo entra lo que
/// PKHeX lee (archivo y línea) o nombra en sus listas de banderas. En las partidas de Switch, cada grupo de banderas cuenta solo los bloques que existen en esa partida: una partida
/// sin DLC no enseña los objetivos del DLC, y «Cumplir» nunca crea un bloque.
/// </summary>
public static partial class CatalogoCien
{
    private static readonly TextoDoble EnMochila = T("Mochila › Objetos clave", "Bag › Key items");
    private static readonly TextoDoble EnElJuego = T("En el juego", "In the game");

    private static IEnumerable<ObjetivoCien> EventosYMas(SaveFile sav)
    {
        switch (sav)
        {
            case SAV1:
                yield return new ObjetivoCien("resto.hall", NivelCien.Resto, T("Hall de la Fama", "Hall of Fame"),
                    T("Al menos una entrada en el Hall de la Fama (el contador que guarda la partida).", "At least one Hall of Fame entry (the counter the save keeps)."),
                    EditorCien.Varios, EnVarios, s => new(Math.Min((int)((SAV1)s).HallOfFameCount, 1), 1),
                    s => { var g = (SAV1)s; if (g.HallOfFameCount == 0) g.HallOfFameCount = 1; });
                break;
            case SAV2:
                yield return Bandera("resto.altomando", NivelCien.Resto, T("Alto Mando vencido", "Elite Four defeated"),
                    T("La bandera 68 del juego («Beat Elite Four»).", "The game's flag 68 (\"Beat Elite Four\")."), 68);
                yield return Bandera("resto.rojo", NivelCien.Resto, T("Rojo vencido en el Monte Plateado", "Red defeated on Mt. Silver"),
                    T("La bandera 1890 del juego («Red disappeared on Mt. Silver»).", "The game's flag 1890 (\"Red disappeared on Mt. Silver\")."), 1890);
                break;
            case SAV6XY:
                yield return Bandera("resto.hall", NivelCien.Resto, T("Hall de la Fama", "Hall of Fame"), T("La bandera 2640 del juego.", "The game's flag 2640."), 2640);
                yield return GrupoBanderas("resto.estatuillas", T("Estatuillas de la Mansión Batalla", "Battle Maison statuettes"),
                    T("Las cinco estatuillas de la Mansión Batalla (banderas 381-385).", "The five Battle Maison statuettes (flags 381-385)."), [381, 382, 383, 384, 385]);
                break;
            case SAV6AO:
                yield return Bandera("resto.hall", NivelCien.Resto, T("Hall de la Fama", "Hall of Fame"), T("La bandera 2720 del juego.", "The game's flag 2720."), 2720);
                yield return Bandera("resto.delta", NivelCien.Resto, T("Episodio Delta", "Delta Episode"), T("La bandera 2729 del juego.", "The game's flag 2729."), 2729);
                yield return GrupoBanderas("resto.estatuillas", T("Estatuillas de la Mansión Batalla", "Battle Maison statuettes"),
                    T("Las cinco estatuillas de la Mansión Batalla (banderas 380-384).", "The five Battle Maison statuettes (flags 380-384)."), [380, 381, 382, 383, 384]);
                break;
            case SAV7SM or SAV7USUM:
                var campeon = sav is SAV7USUM ? 4060 : 3100;
                yield return Bandera("resto.campeon", NivelCien.Resto, T("Campeón de Alola", "Alola Champion"),
                    T($"La bandera {campeon} del juego.", $"The game's flag {campeon}."), campeon);
                yield return new ObjetivoCien("resto.sellos", NivelCien.Resto, T("Sellos del pasaporte", "Passport stamps"),
                    T("Los 15 sellos de la ficha de entrenador.", "The 15 trainer passport stamps."), EditorCien.Entrenador, EnEntrenador,
                    s => new(System.Numerics.BitOperations.PopCount(((SAV7)s).Misc.Stamps & 0x7FFFu), 15),
                    s => ((SAV7)s).Misc.Stamps |= 0x7FFF);
                break;
            case SAV7b:
                yield return new ObjetivoCien("resto.medallas", NivelCien.Resto, T("Medallas de gimnasio", "Gym badges"), T("Las 8 medallas.", "All 8 badges."),
                    EditorCien.Entrenador, EnEntrenador,
                    s => new(Enumerable.Range(12, 8).Count(i => ((SAV7b)s).Blocks.EventWork.GetFlag(EventVarType.System, i)), 8),
                    s => { for (int i = 12; i < 20; i++) ((SAV7b)s).Blocks.EventWork.SetFlag(EventVarType.System, i, true); });
                yield return new ObjetivoCien("resto.historia", NivelCien.Resto, T("Historia completada", "Story completed"),
                    T("La bandera de sistema 0 del juego (FSYS_GAME_CLEAR).", "The game's system flag 0 (FSYS_GAME_CLEAR)."), EditorCien.Eventos, EnEventos,
                    s => new(((SAV7b)s).Blocks.EventWork.GetFlag(EventVarType.System, 0) ? 1 : 0, 1),
                    s => ((SAV7b)s).Blocks.EventWork.SetFlag(EventVarType.System, 0, true));
                yield return new ObjetivoCien("resto.titulos", NivelCien.Resto, T("Títulos de Entrenador Maestro", "Master Trainer titles"),
                    T("Los 156 títulos de Entrenador Maestro.", "All 156 Master Trainer titles."), EditorCien.Entrenador, EnEntrenador,
                    s => new(Enumerable.Range(0, EventWork7b.MaxTitleFlag).Count(((SAV7b)s).Blocks.EventWork.GetTitleFlag), EventWork7b.MaxTitleFlag),
                    s => ((SAV7b)s).Blocks.EventWork.UnlockAllTitleFlags());
                break;
            case SAV8SWSH sw:
                yield return new ObjetivoCien("resto.hall", NivelCien.Resto, T("Campeón (Hall de la Fama)", "Champion (Hall of Fame)"),
                    T("La fecha de entrada en el Hall de la Fama que guarda la partida.", "The Hall of Fame entry date the save keeps."), EditorCien.Entrenador, EnEntrenador,
                    s => new(((SAV8SWSH)s).Blocks.FameTime.TimeStamp != 0 ? 1 : 0, 1),
                    s => { var f = ((SAV8SWSH)s).Blocks.FameTime; if (f.TimeStamp == 0) f.Date = DateTime.UtcNow.Date; });
                yield return Diplomas8(sw.SaveRevision);
                break;
            case SAV8BS:
                yield return new ObjetivoCien("resto.medallas", NivelCien.Resto, T("Medallas de gimnasio", "Gym badges"), T("Las 8 medallas.", "All 8 badges."),
                    EditorCien.Entrenador, EnEntrenador, s => new(((SAV8BS)s).MyStatus.BadgeCount, 8), s => ((SAV8BS)s).MyStatus.BadgeCount = 8);
                yield return FlagWork8b("resto.diploma", T("Diploma de la Pokédex de Sinnoh", "Sinnoh Pokédex diploma"), T("La bandera 230 del juego.", "The game's flag 230."), 230);
                yield return FlagWork8b("resto.astorre", T("As de la Torre Batalla", "Battle Tower Ace"), T("La bandera 1426 del juego.", "The game's flag 1426."), 1426);
                break;
            case SAV8LA:
                if (GrupoBloques(sav, "resto.nobles", T("Nobles y Arceus", "Nobles and Arceus"),
                        T("Los cinco nobles calmados y Arceus vencido.", "The five nobles calmed and Arceus defeated."),
                        ["FSYS_NS_01_CLEARED", "FSYS_NS_02_CLEARED", "FSYS_NS_03_CLEARED", "FSYS_NS_04_CLEARED", "FSYS_NS_05_CLEARED", "FSYS_SCENARIO_CLEARED_URA"]) is { } nobles)
                    yield return nobles;
                break;
            case SAV9SV:
                foreach (var o in EventosSV(sav))
                    yield return o;
                break;
            case SAV9ZA:
                yield return MisionesPrincipalesZA();
                break;
        }

        foreach (var o in Ampliacion(sav))
            yield return o;

        if (Amuletos(sav) is { } amuletos)
            yield return amuletos;
    }

    private static IEnumerable<ObjetivoCien> EventosSV(SaveFile sav)
    {
        var grupos = new (string Clave, TextoDoble Nombre, TextoDoble Regla, string[] Bloques, Action<SaveFile>? Cumplir)[]
        {
            ("resto.historia", T("Historias completadas", "Stories completed"), T("Paldea, La máscara turquesa, El disco índigo y su episodio final.", "Paldea, The Teal Mask, The Indigo Disk and its final episode."),
                ["FSYS_SCENARIO_GAME_CLEAR", "FSYS_SCENARIO_GAME_CLEAR_SU1", "FSYS_SCENARIO_GAME_CLEAR_SU2", "FSYS_SCENARIO_LAST_EPISODE_CLEAR"], null),
            ("resto.diplomas", T("Diplomas de la Pokédex", "Pokédex diplomas"), T("Los diplomas de Paldea, Noroteo y Arándano, disponibles y recogidos.", "The Paldea, Kitakami and Blueberry diplomas, unlocked and claimed."),
                ["FSYS_POKEDEX_SYOUJOU_ENABLE", "FSYS_POKEDEX_SYOUJOU_EVENT", "FSYS_DLC1_POKEDEX_SYOUJOU_ENABLE", "FSYS_DLC1_POKEDEX_SYOUJOU_EVENT", "FSYS_DLC2_POKEDEX_SYOUJOU_ENABLE", "FSYS_DLC2_POKEDEX_SYOUJOU_EVENT"], null),
            ("resto.cintamaster", T("Cinta de Rango Máster", "Master Rank Ribbon"), T("La cinta que se recibe al llegar al Rango Máster.", "The ribbon received on reaching Master Rank."),
                ["FSYS_GET_RIBBON_MASTERRANK"], null),
            ("resto.representantes", T("Representantes de la Liga", "League representatives"), T("Los 19 representantes de la Liga vencidos.", "All 19 League representatives defeated."),
                [.. new[] { 1, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15, 16, 17, 18, 19, 20, 21, 22 }.Select(i => $"FSYS_MISTER_TRAINER_AREA_{i:00}")], null),
            ("resto.teraincursiones", T("Teraincursiones de 3 a 6 estrellas", "3- to 6-star Tera Raids"), T("Las dificultades de 3 a 6 estrellas desbloqueadas.", "Difficulties 3 to 6 stars unlocked."),
                ["FSYS_RAID_DIFFICTLTY3_RELEASE", "FSYS_RAID_DIFFICTLTY4_RELEASE", "FSYS_RAID_DIFFICTLTY5_RELEASE", "FSYS_RAID_DIFFICTLTY6_RELEASE"], null),
            ("resto.esqui", T("Pistas del gimnasio de Hielo", "Ice Gym courses"), T("Las tres pistas del gimnasio de Hielo superadas.", "The three Ice Gym courses cleared."),
                ["FEVT_SUB_GYM_KOORI_NORMAL_CLER", "FEVT_SUB_GYM_KOORI_HARD_CLER", "FEVT_SUB_GYM_KOORI_VERY_HARD_CLER"], null),
            ("resto.ogros", T("Fiesta de los ogros", "Ogre Oustin'"), T("El minijuego de los ogros superado en normal y en difícil.", "Ogre Oustin' cleared on normal and hard."),
                ["OniballoonSave_isCleardNormal", "OniballoonSave_isCleardHard"], null),
            ("resto.vuelo", T("Pruebas de vuelo de Arándano", "Blueberry flying trials"), T("Las cuatro pruebas de vuelo del club de Acero.", "The four Steel club flying trials."),
                ["FEVT_SDC02_HAGANE_CLEAR_ELEMENTARY", "FEVT_SDC02_HAGANE_CLEAR_INTERMEDIANTE", "FEVT_SDC02_HAGANE_CLEAR_ADVANCED", "FEVT_SDC02_HAGANE_CLEAR_SUPERLATIVE"], null),
            ("resto.entrenadores", T("Entrenadores del club", "Club coaches"), T("Los 15 entrenadores del Club de la Academia Arándano.", "The 15 Blueberry Academy club coaches."),
                ["FSYS_CLUB_HUD_COACH_BOTAN", "FSYS_CLUB_HUD_COACH_CHAMP_HAGANE", "FSYS_CLUB_HUD_COACH_CHAMP_JIMEN", "FSYS_CLUB_HUD_COACH_CHAMP_TOP", "FSYS_CLUB_HUD_COACH_FRIEND",
                 "FSYS_CLUB_HUD_COACH_RIVAL", "FSYS_CLUB_HUD_COACH_TEACHER_ART", "FSYS_CLUB_HUD_COACH_TEACHER_ATHLETIC", "FSYS_CLUB_HUD_COACH_TEACHER_BIOLOGY", "FSYS_CLUB_HUD_COACH_TEACHER_HEAD",
                 "FSYS_CLUB_HUD_COACH_TEACHER_HEALTH", "FSYS_CLUB_HUD_COACH_TEACHER_HISTORY", "FSYS_CLUB_HUD_COACH_TEACHER_HOME", "FSYS_CLUB_HUD_COACH_TEACHER_LANGUAGE", "FSYS_CLUB_HUD_COACH_TEACHER_MATH"], null),
            ("resto.estacas", T("Estacas de los santuarios", "Shrine stakes"), T("Las 32 estacas arrancadas y los cuatro sellos levantados.", "All 32 stakes pulled and the four seals lifted."),
                [.. Enumerable.Range(14, 4).SelectMany(i => Enumerable.Range(1, 8).Select(f => $"FEVT_SUB_{i:000}_KUI_{f:00}_RELEASE"))], s => ((SAV9SV)s).CollectAllStakes()),
            ("resto.recetasmt", T("Recetas de MT", "TM recipes"), T("Todas las recetas de MT de la máquina.", "Every TM recipe in the machine."),
                [.. Enumerable.Range(1, 229).Select(i => $"FSYS_UI_WAZA_MACHINE_RELEASE_{i:000}")], null),
        };
        foreach (var g in grupos)
        {
            if (GrupoBloques(sav, g.Clave, g.Nombre, g.Regla, g.Bloques, g.Cumplir) is { } o)
                yield return o;
        }
    }

    /// <summary>
    /// Un grupo de banderas booleanas de una partida de Switch, por nombre (la clave es el FNV-1a del nombre, como las guarda el juego). Solo cuenta los bloques que existen y son
    /// booleanos; si no hay ninguno, el objetivo no se ofrece. «Cumplir» pasa a verdadero los que lo son, o aplica la acción del juego que lo hace con lo que recalcula.
    /// </summary>
    private static ObjetivoCien? GrupoBloques(SaveFile sav, string clave, TextoDoble nombre, TextoDoble regla, string[] bloques, Action<SaveFile>? cumplir = null)
    {
        var claves = bloques.Select(n => (uint)FnvHash.HashFnv1a_64(n)).ToArray();
        if (BloquesBool(sav, claves).Count == 0)
            return null;
        return new ObjetivoCien(clave, NivelCien.Resto, nombre, regla, EditorCien.Eventos, EnEventos,
            s => { var b = BloquesBool(s, claves); return new(b.Count(x => x.Type == SCTypeCode.Bool2), b.Count); },
            s =>
            {
                if (cumplir is not null)
                    cumplir(s);
                foreach (var b in BloquesBool(s, claves))
                    b.ChangeBooleanType(SCTypeCode.Bool2);
            });
    }

    private static List<SCBlock> BloquesBool(SaveFile sav, uint[] claves)
    {
        var lista = new List<SCBlock>();
        if (sav is not ISCBlockArray a)
            return lista;
        foreach (var k in claves)
        {
            if (SCBlockAccessor.TryGetBlock(a.AllBlocks, k, out var b) && b.Type is SCTypeCode.Bool1 or SCTypeCode.Bool2)
                lista.Add(b);
        }
        return lista;
    }

    private static ObjetivoCien GrupoBanderas(string clave, TextoDoble nombre, TextoDoble regla, int[] banderas)
        => new(clave, NivelCien.Resto, nombre, regla, EditorCien.Eventos, EnEventos, s => new(banderas.Count(b => Flag(s, b)), banderas.Length),
            s => { foreach (var b in banderas) PonerFlag(s, b); });

    private static ObjetivoCien FlagWork8b(string clave, TextoDoble nombre, TextoDoble regla, int bandera)
        => new(clave, NivelCien.Resto, nombre, regla, EditorCien.Eventos, EnEventos, s => new(((SAV8BS)s).FlagWork.GetFlag(bandera) ? 1 : 0, 1),
            s => ((SAV8BS)s).FlagWork.SetFlag(bandera, true));

    /// <summary>Espada y Escudo: los diplomas de la ficha (Galar y, con su DLC, Isla de la Armadura y Nieves de la Corona).</summary>
    private static ObjetivoCien Diplomas8(int revision)
    {
        var total = revision >= 2 ? 3 : revision >= 1 ? 2 : 1;
        return new ObjetivoCien("resto.diplomas", NivelCien.Resto, T("Diplomas de la Pokédex", "Pokédex diplomas"),
            T("Los diplomas de la ficha de entrenador: Galar y los de cada DLC que tenga la partida.", "The trainer card diplomas: Galar and those of each DLC in the save."),
            EditorCien.Entrenador, EnEntrenador,
            s =>
            {
                var c = ((SAV8SWSH)s).Blocks.TrainerCard;
                bool[] d = [c.PokeDexComplete, c.ArmorDexComplete, c.CrownDexComplete];
                return new(d.Take(total).Count(x => x), total);
            },
            s =>
            {
                var c = ((SAV8SWSH)s).Blocks.TrainerCard;
                c.PokeDexComplete = true;
                if (total >= 2) c.ArmorDexComplete = true;
                if (total >= 3) c.CrownDexComplete = true;
            });
    }

    /// <summary>
    /// Leyendas Z-A: las 42 misiones principales en la tabla de misiones (valor 255 = completada). Solo se miden: marcar una misión no da lo que el juego entrega al completarla
    /// (Pokémon, objetos, zonas abiertas) y el juego no lo recalcula, así que no hay «Cumplir».
    /// </summary>
    private static ObjetivoCien MisionesPrincipalesZA()
        => new("resto.misiones", NivelCien.Resto, T("Misiones principales", "Main missions"),
            T("Las 42 misiones principales completadas. Se completan jugando: marcarlas no daría lo que entrega cada misión.", "All 42 main missions completed. They are completed by playing: marking them would not give what each mission hands out."),
            EditorCien.Ninguno, EnElJuego,
            s =>
            {
                var q = ((SAV9ZA)s).Blocks.Quest;
                return new(MisionesZA.Principales.Count(h => q.TryGetValue(h, out var v) && v == MisionesZA.Completada), MisionesZA.Principales.Length);
            },
            null);

    /// <summary>Amuleto Iris (632) y, donde existe, Amuleto Oval (631), en los juegos que los tienen de verdad (X e Y no, aunque estén en su lista de objetos clave; Escarlata y Púrpura tampoco tienen el Oval: está en su lista «Event»).</summary>
    private static ObjetivoCien? Amuletos(SaveFile sav)
    {
        ushort[]? ids = sav switch
        {
            SAV5B2W2 or SAV6AO or SAV7SM or SAV7USUM or SAV8SWSH or SAV8BS => [632, 631],
            // Escarlata y Púrpura no tienen Amuleto Oval: el 631 solo está en la lista «Event» de ItemStorage9SV (4-dic-2026, medido en Eden: la bolsa no lo enseña).
            SAV7b or SAV8LA or SAV9SV or SAV9ZA => [632],
            _ => null,
        };
        if (ids is null)
            return null;
        var nombre = ids.Length == 2 ? T("Amuletos Iris y Oval", "Shiny and Oval Charms") : T("Amuleto Iris", "Shiny Charm");
        return new ObjetivoCien("resto.amuletos", NivelCien.Resto, nombre,
            ids.Length == 2 ? T("Los amuletos que el juego da al completar la Pokédex (y, el Oval, por su combate).", "The charms the game gives for completing the Pokédex (and the Oval for its battle).")
                : T("El Amuleto Iris que el juego da al completar la Pokédex.", "The Shiny Charm the game gives for completing the Pokédex."),
            EditorCien.Mochila, EnMochila,
            s =>
            {
                var bag = s.Inventory;
                return new(ids.Count(id => bag.Pouches.Any(p => p.HasItem(id))), ids.Length);
            },
            s =>
            {
                var bag = s.Inventory;
                foreach (var id in ids)
                {
                    if (bag.Pouches.Any(p => p.HasItem(id)))
                        continue;
                    var bolsillo = bag.Pouches.FirstOrDefault(p => p.Type == InventoryType.KeyItems && p.CanContain(id)) ?? bag.Pouches.FirstOrDefault(p => p.CanContain(id));
                    bolsillo?.GiveItem(bag, id, 1);
                }
                bag.CopyTo(s);
            });
    }
}
