// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>
/// Recuentos de la Pokédex tal como los hace cada juego y «completar la Pokédex» con la rutina de PKHeX de cada generación (la misma que usan los botones «Completar» de los editores de Pokédex de
/// Pokekeep), para que la Pokédex quede coherente: vistos, capturados, idiomas y formas.
/// </summary>
public static class PokedexCien
{
    /// <summary>
    /// Pokédex de Hoenn en orden (número nacional), los 200 que pide la ficha: pokeemerald <c>HasAllHoennMons</c> recorre <c>HOENN_DEX_COUNT - 2</c> («-2 excludes Jirachi and Deoxys») y
    /// convierte con <c>HoennToNationalOrder</c>. Lista sacada de <c>include/constants/pokedex.h</c> (enumeración <c>HOENN_DEX_*</c> cruzada con <c>NATIONAL_DEX_*</c>).
    /// </summary>
    public static IReadOnlyList<ushort> Hoenn200 { get; } =
    [
        252, 253, 254, 255, 256, 257, 258, 259, 260, 261, 262, 263, 264, 265, 266, 267, 268, 269, 270, 271, 272, 273, 274, 275, 276, 277, 278, 279, 280, 281, 282, 283, 284, 285, 286, 287, 288, 289, 63, 64,
        65, 290, 291, 292, 293, 294, 295, 296, 297, 118, 119, 129, 130, 298, 183, 184, 74, 75, 76, 299, 300, 301, 41, 42, 169, 72, 73, 302, 303, 304, 305, 306, 66, 67, 68, 307, 308, 309, 310, 311,
        312, 81, 82, 100, 101, 313, 314, 43, 44, 45, 182, 84, 85, 315, 316, 317, 318, 319, 320, 321, 322, 323, 218, 219, 324, 88, 89, 109, 110, 325, 326, 27, 28, 327, 227, 328, 329, 330, 331, 332,
        333, 334, 335, 336, 337, 338, 339, 340, 341, 342, 343, 344, 345, 346, 347, 348, 174, 39, 40, 349, 350, 351, 120, 121, 352, 353, 354, 355, 356, 357, 358, 359, 37, 38, 172, 25, 26, 54, 55, 360,
        202, 177, 178, 203, 231, 232, 127, 214, 111, 112, 361, 362, 363, 364, 365, 366, 367, 368, 369, 222, 170, 171, 370, 116, 117, 230, 371, 372, 373, 374, 375, 376, 377, 378, 379, 380, 381, 382, 383, 384,
    ];

    /// <summary>pokefirered <c>HasAllKantoMons</c>: los 150 de Kanto, sin Mew.</summary>
    public static IReadOnlyList<ushort> Kanto150 { get; } = Rango(1, 150);

    /// <summary>pokefirered <c>HasAllMons</c>: la Nacional de Gen 3 sin Mew, Lugia, Ho-Oh, Celebi, Jirachi ni Deoxys (380).</summary>
    public static IReadOnlyList<ushort> Nacional3 { get; } = [.. Rango(1, 386).Where(s => s is not (151 or 249 or 250 or 251 or 385 or 386))];

    /// <summary>pokeplatinum <c>Pokedex_NumCaught_National</c> con <c>sExcludedMonsNational</c>: 493 menos Mew, Lugia, Ho-Oh, Celebi, Jirachi, Deoxys, Phione, Manaphy, Darkrai, Shaymin y Arceus (482).</summary>
    public static IReadOnlyList<ushort> Nacional4 { get; } = [.. Rango(1, 493).Where(s => s is not (151 or 249 or 250 or 251 or 385 or 386 or 489 or 490 or 491 or 492 or 493))];

    /// <summary>Gen 5 sin los 13 singulares (la ficha de Negro 2 y Blanco 2 pide 636 = 649 − 13; la de Negro y Blanco, 634 capturados).</summary>
    public static IReadOnlyList<ushort> Nacional5 { get; } = [.. Rango(1, 649).Where(s => s is not (151 or 251 or 385 or 386 or 489 or 490 or 491 or 492 or 493 or 494 or 647 or 648 or 649))];

    public static ushort[] Rango(int desde, int hasta) => [.. Enumerable.Range(desde, hasta - desde + 1).Select(i => (ushort)i)];

    /// <summary>Las especies de la Pokédex del juego de la partida (en Espada y Escudo y en Escarlata y Púrpura, las de sus Pokédex regionales y de las expansiones; antes, todas hasta la última).</summary>
    public static IEnumerable<ushort> DelJuego(SaveFile sav)
    {
        for (ushort s = 1; s <= sav.MaxSpeciesID; s++)
        {
            // Espada y Escudo y Escarlata y Púrpura tienen especies en sus datos que no están en ninguna de sus Pokédex (las que solo llegan por HOME): la Pokédex que se completa es la del juego.
            var dentro = sav.Personal[s] switch
            {
                PersonalInfo8SWSH p8 => p8.IsInDex,
                PersonalInfo9SV p9 => p9.IsInDex && EspecieAdmitidaSV(sav, s),
                _ => sav.Personal.IsSpeciesInGame(s),
            };
            if (dentro)
                yield return s;
        }
    }

    /// <summary>
    /// Escarlata y Púrpura, partida sin bloques de DLC (revisión 0): medido en Eden el 4-dic-2026 con la partida de RoC's PC completada por Pokekeep, el juego la convierte al formato con DLC y de las 648
    /// especies que Pokekeep había marcado solo descarta una, Bulbasaur (n.º 1; las otras 157 del grupo de Arándano y las 93 de Noroteo se conservan). Esa especie no se pide ni se escribe en esa revisión.
    /// Con la revisión 1 o 2 no se ha medido nada parecido (NOT_OBSERVED): se piden todas.
    /// </summary>
    private static bool EspecieAdmitidaSV(SaveFile sav, ushort especie)
        => !(sav is SAV9SV { SaveRevision: 0 } && especie == (ushort)Species.Bulbasaur);

    public static long Capturados(SaveFile sav, IEnumerable<ushort> especies) => especies.Count(sav.GetCaught);

    public static MedidaCien Medir(SaveFile sav, IReadOnlyCollection<ushort> especies, long? meta = null) => new(Capturados(sav, especies), meta ?? especies.Count);

    /// <summary>Si Pokekeep sabe completar la Pokédex de este juego (Leyendas: Arceus va por tareas de investigación: solo en su editor).</summary>
    public static bool SePuedeCompletar(SaveFile sav) => sav is SAV1 or SAV2 or SAV3 or SAV4 or SAV5 or SAV6XY or SAV6AO or SAV7 or SAV7b or SAV8SWSH or SAV8BS or SAV9SV or SAV9ZA;

    /// <summary>Vistos y capturados de todas las especies del juego, con la rutina de PKHeX de cada generación (sin variocolores: eso no lo pide ningún 100 %).</summary>
    public static void Completar(SaveFile sav)
    {
        switch (sav)
        {
            case SAV1 or SAV2 or SAV3:
                for (ushort s = 1; s <= sav.MaxSpeciesID; s++)
                {
                    sav.SetSeen(s, true);
                    sav.SetCaught(s, true);
                }
                break;
            case SAV4 s4:
                var lang = Zukan4.GetGen4LanguageBitIndex(s4.Language);
                for (ushort s = 1; s <= 493; s++)
                    s4.Dex.ModifyAll(s, Zukan4.SetDexArgs.Complete, lang);
                break;
            case SAV5 s5:
                s5.Zukan.SeenAll(false);
                s5.Zukan.CaughtAll((LanguageID)s5.Language, false);
                break;
            case SAV6XY xy:
                xy.Zukan.SeenAll(false);
                xy.Zukan.CaughtAll((LanguageID)xy.Language, false);
                break;
            case SAV6AO ao:
                ao.Zukan.SeenAll(false);
                ao.Zukan.CaughtAll((LanguageID)ao.Language, false);
                break;
            case SAV7 s7: s7.Zukan.CompleteDex(false); break;
            case SAV7b s7b: s7b.Zukan.CompleteDex(false); break;
            case SAV8SWSH swsh: swsh.Zukan.CompleteDex(false); break;
            case SAV8BS bs: bs.Zukan.CompleteDex(false); break;
            case SAV9SV sv:
                // Como CompleteDex de PKHeX, pero solo con las especies que admite la revisión de la partida: las de un DLC que la partida no tiene el juego las descarta al guardar.
                for (ushort s = 1; s <= sv.MaxSpeciesID; s++)
                {
                    if (sv.Personal.IsSpeciesInGame(s) && EspecieAdmitidaSV(sv, s))
                        sv.Zukan.SetDexEntryAll(s, false);
                }
                break;
            case SAV9ZA za: za.Zukan.CompleteDex(false); break;
            default: throw new NotSupportedException($"Pokédex de {sav.GetType().Name}: solo en su editor.");
        }
    }
}
