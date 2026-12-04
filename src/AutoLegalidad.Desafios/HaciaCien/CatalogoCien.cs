// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Numerics;
using PKHeX.Core;
using static System.Buffers.Binary.BinaryPrimitives;

namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>
/// «Hacia el 100 %» (pedido de Adrian el 2-dic-2026; alcance de las 9 generaciones el 3-dic): los objetivos de cada partida en dos niveles.
/// 1) Las estrellas de la ficha de entrenador (Gen 3-5), con la regla que aplica el juego, leída en su código (misión <c>estrellas-tarjeta.md</c>: pret para Gen 3 y 4, desensamblado para Gen 5).
/// 2) El resto del 100 %: Pokédex, medallas e instalaciones de combate al máximo, en todas las generaciones.
/// La lista la pintan Android (editor «Hacia el 100 %» de la Partida) y el escritorio (botón «Hacia el 100 %…» de las herramientas del guardado).
/// </summary>
public static partial class CatalogoCien
{
    private static TextoDoble T(string es, string en) => new(es, en);

    private static readonly TextoDoble EnPokedex = T("Partida › Pokédex", "Save › Pokédex");
    private static readonly TextoDoble EnEventos = T("Partida › Eventos (banderas)", "Save › Events (flags)");
    private static readonly TextoDoble EnEntrenador = T("Partida › Entrenador", "Save › Trainer");
    private static readonly TextoDoble EnVarios = T("Específicos del juego › Varios", "Game-specific › Misc");
    private static readonly TextoDoble EnDesafios = T("Específicos del juego › Desafíos", "Game-specific › Challenges");

    /// <summary>Todos los objetivos de la partida, primero las estrellas de la ficha y después el resto.</summary>
    public static IReadOnlyList<ObjetivoCien> Para(SaveFile sav) => [.. Estrellas(sav), .. Resto(sav)];

    // ------------------------------------------------------------------ Nivel 1: estrellas de la ficha

    public static IEnumerable<ObjetivoCien> Estrellas(SaveFile sav)
    {
        switch (sav)
        {
            case SAV3RS:
                yield return HallGen3(sav, conHora: true);
                yield return Pokedex("estrella.hoenn", NivelCien.Estrella, T("Pokédex de Hoenn completa", "Hoenn Pokédex complete"),
                    T("Los 200 primeros de la Pokédex de Hoenn capturados (sin Jirachi ni Deoxys).", "The first 200 of the Hoenn Pokédex caught (Jirachi and Deoxys excluded)."), PokedexCien.Hoenn200);
                yield return TorreRS();
                yield return Pinturas(T("Los 5 cuadros del museo de Ciudad Calagua (uno por categoría de concurso, con su Pokémon).", "All 5 paintings in the Lilycove Museum (one per contest category, with its Pokémon)."));
                break;
            case SAV3E:
                yield return HallGen3(sav, conHora: false);
                yield return Pokedex("estrella.hoenn", NivelCien.Estrella, T("Pokédex de Hoenn completa", "Hoenn Pokédex complete"),
                    T("Los 200 primeros de la Pokédex de Hoenn capturados (sin Jirachi ni Deoxys).", "The first 200 of the Hoenn Pokédex caught (Jirachi and Deoxys excluded)."), PokedexCien.Hoenn200);
                yield return Pinturas(T("Al menos 5 cuadros en el museo de Ciudad Calagua, con su Pokémon.", "At least 5 paintings in the Lilycove Museum, with their Pokémon."));
                yield return SimbolosFrente();
                break;
            case SAV3FRLG:
                yield return HallGen3(sav, conHora: true);
                yield return Pokedex("estrella.kanto", NivelCien.Estrella, T("Pokédex de Kanto completa", "Kanto Pokédex complete"),
                    T("Los 150 de Kanto capturados (sin Mew).", "All 150 Kanto Pokémon caught (Mew excluded)."), PokedexCien.Kanto150);
                yield return Pokedex("estrella.nacional", NivelCien.Estrella, T("Pokédex Nacional completa", "National Pokédex complete"),
                    T("Los 386 capturados, sin Mew, Lugia, Ho-Oh, Celebi, Jirachi ni Deoxys (380).", "All 386 caught except Mew, Lugia, Ho-Oh, Celebi, Jirachi and Deoxys (380)."), PokedexCien.Nacional3);
                yield return MinijuegosIslaPrima();
                break;
            case SAV4DP or SAV4Pt:
                yield return Bandera("estrella.hall", NivelCien.Estrella, T("Hall de la Fama", "Hall of Fame"), T("Bandera 2404: has entrado en el Hall de la Fama.", "Flag 2404: you entered the Hall of Fame."), 2404);
                yield return Pokedex("estrella.nacional", NivelCien.Estrella, T("Pokédex Nacional completa", "National Pokédex complete"),
                    T("482 capturados: los 493 sin los 11 singulares y legendarios de evento.", "482 caught: the 493 minus the 11 event-only Pokémon."), PokedexCien.Nacional4);
                yield return Torre4(sav is SAV4Pt ? "pt.torre" : "dp.torre");
                yield return ConcursoMaster(estrella: true);
                yield return BanderasSubsuelo();
                break;
            case SAV4HGSS:
                yield return Bandera("estrella.hall", NivelCien.Estrella, T("Hall de la Fama", "Hall of Fame"), T("Bandera 2404: has entrado en el Hall de la Fama.", "Flag 2404: you entered the Hall of Fame."), 2404);
                yield return Pokedex("estrella.nacional", NivelCien.Estrella, T("Pokédex Nacional completa", "National Pokédex complete"),
                    T("482 capturados: los 493 sin los 11 singulares y legendarios de evento.", "482 caught: the 493 minus the 11 event-only Pokémon."), PokedexCien.Nacional4);
                yield return Torre4("hgss.torre");
                yield return new ObjetivoCien("estrella.pokeathlon", NivelCien.Estrella, T("Pokéathlon: las 10 pruebas", "Pokéathlon: all 10 events"),
                    T("Bandera 241 (0xF1): récord en solitario por encima de la marca en las 10 pruebas.", "Flag 241 (0xF1): solo record above the target in all 10 events."), EditorCien.Desafios, T("Específicos del juego › Pokéathlon", "Game-specific › Pokéathlon"),
                    s => new(Flag(s, 0xF1) ? 1 : 0, 1), s => Pokeathlon4Maximo.Instancia.MaximoTodo(s));
                yield return Bandera("estrella.corona", NivelCien.Estrella, T("Corona de la Hoja Brillante", "Shiny Leaf crown"),
                    T("Bandera 388 (0x184): la corona que se recibe con las 5 Hojas Brillantes.", "Flag 388 (0x184): the crown given for the 5 Shiny Leaves."), 388);
                break;
            case SAV5BW:
                yield return Bandera("estrella.hall", NivelCien.Estrella, T("Hall de la Fama", "Hall of Fame"), T("Bandera 2400: has vencido a Ghechis (primera vez que acabas el juego).", "Flag 2400: you defeated Ghetsis (first game clear)."), 2400);
                yield return Pokedex("estrella.nacional", NivelCien.Estrella, T("Pokédex Nacional", "National Pokédex"),
                    T("634 capturados sin contar los 13 singulares.", "634 caught, not counting the 13 Mythical Pokémon."), PokedexCien.Nacional5, 634);
                yield return MetroSuper();
                yield return Musical(NivelCien.Estrella);
                yield return ZonaNexo();
                break;
            case SAV5B2W2:
                yield return Bandera("estrella.hall", NivelCien.Estrella, T("Hall de la Fama", "Hall of Fame"), T("Bandera 2400: has entrado en el Hall de la Fama.", "Flag 2400: you entered the Hall of Fame."), 2400);
                yield return Pokedex("estrella.nacional", NivelCien.Estrella, T("Pokédex Nacional", "National Pokédex"),
                    T("636 capturados: los 649 sin los 13 singulares.", "636 caught: the 649 minus the 13 Mythical Pokémon."), PokedexCien.Nacional5, 636);
                yield return ZonaNexo();
                yield return PwtCampeones();
                yield return Pokewood();
                break;
        }
    }

    // ------------------------------------------------------------------ Nivel 2: el resto del 100 %

    public static IEnumerable<ObjetivoCien> Resto(SaveFile sav)
    {
        // Pokédex: todas las especies del juego (en las de Switch, las de su Pokédex).
        var delJuego = PokedexCien.DelJuego(sav).ToArray();
        if (delJuego.Length > 0 && sav is not SAV8LA)
            yield return Pokedex("resto.pokedex", NivelCien.Resto, T("Pokédex completa", "Complete Pokédex"),
                T("Todas las especies que existen en este juego, vistas y capturadas.", "Every species in this game, seen and caught."), delJuego);
        else if (sav is SAV8LA)
            yield return new ObjetivoCien("resto.pokedex", NivelCien.Resto, T("Pokédex completa", "Complete Pokédex"),
                T("Leyendas: Arceus completa la Pokédex por tareas de investigación: se edita en su editor de Pokédex.", "Legends: Arceus completes the Pokédex through research tasks: edit it in its Pokédex editor."),
                EditorCien.Pokedex, EnPokedex, s => PokedexCien.Medir(s, delJuego), null);

        if (Medallas(sav) is { } m)
            yield return m;

        if (sav is SAV4DP or SAV4Pt)
            yield return ConcursoMaster(estrella: false);
        if (sav is SAV5B2W2)
            yield return Musical(NivelCien.Resto);

        foreach (var o in EventosYMas(sav))
            yield return o;

        foreach (var inst in CatalogoDesafios.Para(sav))
            yield return InstalacionAlMaximo(inst);
    }

    // ------------------------------------------------------------------ Piezas

    private static ObjetivoCien Pokedex(string clave, NivelCien nivel, TextoDoble nombre, TextoDoble regla, IReadOnlyCollection<ushort> especies, long? meta = null)
        => new(clave, nivel, nombre, regla, EditorCien.Pokedex, EnPokedex, s => PokedexCien.Medir(s, especies, meta),
            s => PokedexCien.Completar(s));

    private static IEventFlagArray? Banderas(SaveFile s) => s switch { IEventFlagArray a => a, IEventFlagProvider37 p => p.EventWork, _ => null };
    private static bool Flag(SaveFile s, int n) => Banderas(s)?.GetEventFlag(n) ?? false;
    private static void PonerFlag(SaveFile s, int n) => Banderas(s)?.SetEventFlag(n, true);

    private static ObjetivoCien Bandera(string clave, NivelCien nivel, TextoDoble nombre, TextoDoble regla, int bandera)
        => new(clave, nivel, nombre, regla, EditorCien.Eventos, EnEventos, s => new(Flag(s, bandera) ? 1 : 0, 1), s => PonerFlag(s, bandera));

    private static InstalacionDesafio Inst(SaveFile s, string clave) => CatalogoDesafios.Para(s).First(i => i.Clave == clave);

    /// <summary>
    /// Hall de la Fama de Gen 3. Esmeralda (<c>CountPlayerTrainerStars</c>) mira la estadística 10 (<c>GAME_STAT_ENTERED_HOF</c>); Rubí, Zafiro, Rojo Fuego y Verde Hoja miran la hora del debut,
    /// que es la estadística 1 (<c>GAME_STAT_FIRST_HOF_PLAY_TIME</c>) y solo cuenta si la 10 no es 0. «Cumplir» escribe las dos.
    /// </summary>
    private static ObjetivoCien HallGen3(SaveFile sav, bool conHora)
        => new("estrella.hall", NivelCien.Estrella, T("Hall de la Fama", "Hall of Fame"),
            conHora ? T("Estadísticas 10 (entradas en el Hall) y 1 (hora del debut) distintas de 0.", "Game stats 10 (Hall of Fame entries) and 1 (debut time) not 0.")
                    : T("Estadística 10: entradas en el Hall de la Fama distinta de 0.", "Game stat 10: Hall of Fame entries not 0."),
            EditorCien.Entrenador, T("Partida › Entrenador › Estadísticas", "Save › Trainer › Stats"),
            s =>
            {
                var s3 = (SAV3)s;
                var ok = s3.GetRecord(10) != 0 && (!conHora || s3.GetRecord(1) != 0);
                return new(ok ? 1 : 0, 1);
            },
            s =>
            {
                var s3 = (SAV3)s;
                if (s3.GetRecord(10) == 0)
                    s3.SetRecord(10, 1);
                if (s3.GetRecord(1) == 0)
                {
                    // Formato del juego: horas << 16 | minutos << 8 | segundos (la hora de juego actual; nunca 0).
                    var hora = ((uint)Math.Min(s3.PlayedHours, 999) << 16) | ((uint)s3.PlayedMinutes << 8) | (uint)s3.PlayedSeconds;
                    s3.SetRecord(1, hora == 0 ? 1u : hora);
                }
            });

    /// <summary>Rubí y Zafiro: <c>bestBattleTowerWinStreak &gt; 49</c> (pokeruby <c>trainer_card.c</c>). Lo cumple el «Máximo» de <see cref="Torre3RS"/>, que rehace la mejor racha desde los récords.</summary>
    private static ObjetivoCien TorreRS()
        => new("estrella.torre", NivelCien.Estrella, T("Torre Batalla", "Battle Tower"), T("Mejor racha de la Torre Batalla de 50 o más.", "Best Battle Tower streak of 50 or more."),
            EditorCien.Desafios, T("Específicos del juego › Varios › Desafíos", "Game-specific › Misc › Challenges"),
            s => new(Torre3RS.Instancia.Leer(s, Torre3RS.Instancia.Modo(s, "general")).Valor("mejor_racha") ?? 0, 50),
            s => Torre3RS.Instancia.MaximoTodo(s));

    /// <summary>
    /// Cuadros del museo de Gen 3: el juego cuenta los que tienen Pokémon (<c>contestWinners[8 + i].species != 0</c>), no la casilla «Activar». «Cumplir» rellena los que faltan con el primer Pokémon
    /// del equipo (o Pikachu) y los datos del entrenador, y pone su bandera, como hace el formulario de pinturas.
    /// </summary>
    private static ObjetivoCien Pinturas(TextoDoble regla)
        => new("estrella.pinturas", NivelCien.Estrella, T("Cuadros del museo", "Museum paintings"), regla, EditorCien.Varios, T("Específicos del juego › Varios › Pinturas", "Game-specific › Misc › Paintings"),
            s =>
            {
                var s3 = (SAV3)s; var h = (ISaveBlock3LargeHoenn)s3.LargeBlock;
                return new(Enumerable.Range(0, 5).Count(i => h.GetPainting(i, s3.Japanese).Species != 0), 5);
            },
            s =>
            {
                var s3 = (SAV3)s; var h = (ISaveBlock3LargeHoenn)s3.LargeBlock;
                var especie = s3.PartyCount > 0 && s3.GetPartySlotAtIndex(0) is { Species: > 0 and <= 386, IsEgg: false } pk ? pk.Species : (ushort)Species.Pikachu;
                for (int i = 0; i < 5; i++)
                {
                    var p = h.GetPainting(i, s3.Japanese);
                    if (p.Species == 0)
                    {
                        p.Species = especie;
                        p.SetCaptionRelative(i, 0);
                        p.TID = s3.TID16;
                        p.SID = s3.SID16;
                        p.OT = s3.OT;
                        p.Nickname = SpeciesName.GetSpeciesNameGeneration(especie, s3.Language, 3);
                        h.SetPainting(i, p);
                    }
                    s3.SetEventFlag(Paintings3.GetFlagIndexContestStat(i), true);
                }
            });

    /// <summary>Esmeralda: <c>HasAllFrontierSymbols</c>, los símbolos de plata y de oro de las 7 instalaciones del Frente Batalla.</summary>
    private static ObjetivoCien SimbolosFrente()
        => new("estrella.simbolos", NivelCien.Estrella, T("Símbolos del Frente Batalla", "Battle Frontier symbols"),
            T("Los 14 símbolos: plata y oro de las 7 instalaciones.", "All 14 symbols: silver and gold of the 7 facilities."), EditorCien.Varios, T("Específicos del juego › Varios › Frente Batalla", "Game-specific › Misc › Battle Frontier"),
            s => new(Enum.GetValues<BattleFrontierFacility3>().Sum(f => (Flag(s, BattleFrontier3.GetSymbolSilverFlagIndex(f)) ? 1 : 0) + (Flag(s, BattleFrontier3.GetSymbolGoldFlagIndex(f)) ? 1 : 0)), 14),
            s =>
            {
                foreach (var f in Enum.GetValues<BattleFrontierFacility3>())
                {
                    PonerFlag(s, BattleFrontier3.GetSymbolSilverFlagIndex(f));
                    PonerFlag(s, BattleFrontier3.GetSymbolGoldFlagIndex(f));
                }
            });

    /// <summary>Rojo Fuego y Verde Hoja: al menos 200 bayas en Recogebayas Dodrio y 200 saltos seguidos en Salto Pokémon (los minijuegos de la Isla Prima).</summary>
    private static ObjetivoCien MinijuegosIslaPrima()
        => new("estrella.minijuegos", NivelCien.Estrella, T("Minijuegos de la Isla Prima", "One Island minigames"),
            T("200 o más en Recogebayas Dodrio y 200 o más saltos seguidos en Salto Pokémon.", "200 or more in Dodrio Berry Picking and 200 or more jumps in a row in Pokémon Jump."),
            EditorCien.Varios, T("Específicos del juego › Varios › Minijuegos", "Game-specific › Misc › Minigames"),
            s => { var b = ((SAV3FRLG)s).SmallBlock; return new(Math.Min(b.JoyfulBerriesInRow, b.JoyfulJumpInRow), 200); },
            s =>
            {
                var b = ((SAV3FRLG)s).SmallBlock;
                b.JoyfulBerriesInRow = Math.Max(b.JoyfulBerriesInRow, (ushort)200);
                b.JoyfulJumpInRow = Math.Max(b.JoyfulJumpInRow, (ushort)200);
            });

    /// <summary>Gen 4: racha récord de 100 o más en la Torre Batalla, en cualquier modo (pret: <c>soloStats[0, 2, 4, 6, 8]</c> en Platino y HGSS; estadísticas 0x35-0x3D en Diamante y Perla).</summary>
    private static ObjetivoCien Torre4(string clave)
        => new("estrella.torre", NivelCien.Estrella, T("Torre Batalla", "Battle Tower"), T("Racha récord de 100 o más en algún modo de la Torre Batalla.", "Record streak of 100 or more in any Battle Tower mode."),
            EditorCien.Desafios, T("Específicos del juego › Varios › Desafíos", "Game-specific › Misc › Challenges"),
            s => { var i = Inst(s, clave); return new(i.Modos(s).Max(m => i.Leer(s, m).Record ?? 0), 100); },
            s => Inst(s, clave).MaximoTodo(s));

    /// <summary>Diamante, Perla y Platino: banderas 2408-2412, una por categoría de concurso (rango Master ganado). La estrella pide una; el 100 %, las cinco.</summary>
    private static ObjetivoCien ConcursoMaster(bool estrella)
        => new(estrella ? "estrella.concurso" : "resto.concursos", estrella ? NivelCien.Estrella : NivelCien.Resto,
            estrella ? T("Concurso rango Master", "Master Rank contest") : T("Concursos: rango Master en las 5 categorías", "Contests: Master Rank in all 5 categories"),
            estrella ? T("Banderas 2408-2412: rango Master ganado en alguna categoría.", "Flags 2408-2412: Master Rank won in any category.") : T("Banderas 2408-2412: rango Master ganado en las 5 categorías.", "Flags 2408-2412: Master Rank won in all 5 categories."),
            EditorCien.Eventos, EnEventos,
            s => { var n = Enumerable.Range(2408, 5).Count(f => Flag(s, f)); return estrella ? new(Math.Min(n, 1), 1) : new(n, 5); },
            s => { foreach (var f in Enumerable.Range(2408, 5)) PonerFlag(s, f); });

    /// <summary>Diamante, Perla y Platino: 50 banderas capturadas en el Subsuelo dan la base de platino (rango 4). PKHeX: <c>UG_FlagsCaptured</c> (20 bits que lee el juego).</summary>
    private static ObjetivoCien BanderasSubsuelo()
        => new("estrella.subsuelo", NivelCien.Estrella, T("Base secreta de platino", "Platinum secret base flag"), T("50 banderas capturadas en el Subsuelo.", "50 flags captured in the Underground."),
            EditorCien.Varios, T("Específicos del juego › Subsuelo", "Game-specific › Underground"),
            s => new(((SAV4Sinnoh)s).UG_FlagsCaptured & 0xFFFFF, 50),
            s => { var u = (SAV4Sinnoh)s; if ((u.UG_FlagsCaptured & 0xFFFFF) < 50) u.UG_FlagsCaptured = (u.UG_FlagsCaptured & ~0xFFFFFu) | 50; });

    /// <summary>Negro y Blanco: bloque del Metro + 4, bits 7 y 8 (jefe del tren Súper Individual y Súper Doble vencido). Lo cumple el «Máximo» de <see cref="Metro5"/>.</summary>
    private static ObjetivoCien MetroSuper()
        => new("estrella.metro", NivelCien.Estrella, T("Metro Batalla", "Battle Subway"), T("Jefe vencido en el tren Súper Individual y en el Súper Doble.", "Boss defeated on the Super Single and Super Double trains."),
            EditorCien.Desafios, T("Específicos del juego › Varios › Metro", "Game-specific › Misc › Subway"),
            s => { var v = ReadUInt32LittleEndian(((SAV5)s).BattleSubway.Data[4..]); return new(((v >> 7) & 1) + ((v >> 8) & 1), 2); },
            s => Metro5.Instancia.MaximoTodo(s));

    /// <summary>Negro y Blanco: los 100 accesorios del Musical (el juego cuenta los bits de +0x258 del bloque del Musical y pide exactamente 100).</summary>
    private static ObjetivoCien Musical(NivelCien nivel)
        => new(nivel == NivelCien.Estrella ? "estrella.musical" : "resto.musical", nivel, T("Musical: los 100 accesorios", "Musical: all 100 props"),
            T("Los 100 accesorios del Musical.", "All 100 Musical props."), EditorCien.Varios, T("Específicos del juego › Varios › Musical", "Game-specific › Misc › Musical"),
            s => { var m = ((SAV5)s).Musical; return new(Enumerable.Range(0, 100).Count(m.GetHasProp), 100); },
            s => ((SAV5)s).Musical.UnlockAllMusicalProps());

    /// <summary>Gen 5: nivel 30 o más del Bosque Blanco y de Ciudad Negra (Zona Nexo, +0xC y +0xE).</summary>
    private static ObjetivoCien ZonaNexo()
        => new("estrella.nexo", NivelCien.Estrella, T("Zona Nexo", "Entralink"), T("Bosque Blanco y Ciudad Negra con nivel 30 o más.", "White Forest and Black City at level 30 or more."),
            EditorCien.Varios, T("Específicos del juego › Varios › Zona Nexo", "Game-specific › Misc › Entralink"),
            s => { var e = ((SAV5)s).Entralink; return new(Math.Min(e.WhiteForestLevel, e.BlackCityLevel), 30); },
            s =>
            {
                var e = ((SAV5)s).Entralink;
                e.WhiteForestLevel = Math.Max(e.WhiteForestLevel, (ushort)30);
                e.BlackCityLevel = Math.Max(e.BlackCityLevel, (ushort)30);
            });

    /// <summary>Negro 2 y Blanco 2: alguna victoria en el Torneo de Campeones de la PWT (<c>PWTRecordID.Champion</c>).</summary>
    private static ObjetivoCien PwtCampeones()
        => new("estrella.pwt", NivelCien.Estrella, T("PWT: Torneo de Campeones", "PWT: Champions Tournament"), T("Haber ganado el Torneo de Campeones de la PWT.", "Having won the PWT Champions Tournament."),
            EditorCien.Desafios, EnDesafios,
            s => new(Math.Min(((SAV5B2W2)s).PWT.GetPWTRecord(PWTRecordID.Champion), (ushort)1), 1),
            s => { var i = Pwt5.Instancia; i.Maximo(s, i.Modo(s, "pwt." + PWTRecordID.Champion.ToString().ToLowerInvariant())); });

    /// <summary>Negro 2 y Blanco 2: las 40 películas de Pokéwood estrenadas. Lo cumple el «Máximo» de Pokéwood (el general y el de cada serie, que es el que estrena sus películas).</summary>
    private static ObjetivoCien Pokewood()
        => new("estrella.pokewood", NivelCien.Estrella, T("Pokéwood: las 40 películas", "Pokéstar Studios: all 40 films"), T("Las 40 películas estrenadas.", "All 40 films premiered."),
            EditorCien.Desafios, EnDesafios,
            s => new(Enumerable.Range(0, DatosPokewood5.Peliculas).Count(p => DatosPokewood5.Tiene(s, DatosPokewood5.Categoria.Estrenada, p)), DatosPokewood5.Peliculas),
            s => { foreach (var i in Pokewood5.Todas) i.MaximoTodo(s); });

    /// <summary>Medallas de gimnasio de los juegos que las guardan como bits (Gen 1-6 y Espada y Escudo).</summary>
    private static ObjetivoCien? Medallas(SaveFile sav)
    {
        // Espada y Escudo guardan el NÚMERO de medallas (0 a 8) en un byte (Misc8.Badges, «Data[0x00]»), no una máscara de bits: antes se trataba como máscara y «Cumplir» escribía 255 (4-dic-2026).
        if (sav is SAV8SWSH)
            return new ObjetivoCien("resto.medallas", NivelCien.Resto, T("Medallas de gimnasio", "Gym badges"), T("Las 8 medallas (el juego guarda cuántas tienes, de 0 a 8).", "All 8 badges (the game stores how many you have, from 0 to 8)."),
                EditorCien.Entrenador, EnEntrenador, s => new(Math.Clamp(((SAV8SWSH)s).Badges, 0, 8), 8), s => ((SAV8SWSH)s).Badges = 8);
        (Func<SaveFile, long> leer, Action<SaveFile> poner, int total)? m = sav switch
        {
            SAV1 => (s => ((SAV1)s).Badges, s => ((SAV1)s).Badges = 0xFF, 8),
            SAV2 => (s => ((SAV2)s).Badges, s => ((SAV2)s).Badges = 0xFFFF, 16),
            SAV3 => (s => ((SAV3)s).Badges, s => ((SAV3)s).Badges = 0xFF, 8),
            SAV4HGSS => (s => ((SAV4HGSS)s).Badges | ((long)((SAV4HGSS)s).Badges16 << 8), s => { ((SAV4HGSS)s).Badges = 0xFF; ((SAV4HGSS)s).Badges16 = 0xFF; }, 16),
            SAV4 => (s => ((SAV4)s).Badges, s => ((SAV4)s).Badges = 0xFF, 8),
            SAV5 => (s => ((SAV5)s).Misc.Badges, s => ((SAV5)s).Misc.Badges = 0xFF, 8),
            SAV6 => (s => ((SAV6)s).Badges, s => ((SAV6)s).Badges = 0xFF, 8),
            _ => null,
        };
        if (m is not { } x)
            return null;
        var total = x.total;
        var mascara = (1L << total) - 1;
        return new ObjetivoCien("resto.medallas", NivelCien.Resto, T("Medallas de gimnasio", "Gym badges"), T($"Las {total} medallas.", $"All {total} badges."), EditorCien.Entrenador, EnEntrenador,
            s => new(BitOperations.PopCount((ulong)(x.leer(s) & mascara)), total), x.poner);
    }

    /// <summary>
    /// Una instalación de combate (o el Pokéathlon, o Pokéwood) al máximo: cumplido si su «Máximo» ya no cambiaría nada. Se mide sobre una copia de la partida: cuenta los modos que
    /// quedan igual tras «Máximo», así la regla es la misma que aplica el editor de desafíos (topes del juego, coherencia de récords, banderas).
    /// </summary>
    /// <summary>
    /// Una copia de la partida que deja la original tal cual. <c>SaveFile.Clone()</c> pasa por <c>GetFinalData</c>, y en Gen 3 eso recalcula las sumas y vuelca los sectores
    /// sobre la partida ORIGINAL (<c>SAV3.SetChecksums</c>, <c>WriteSectors</c>): medir dejaba cambiada la partida abierta fuera del historial. Las dos rutinas solo escriben en
    /// <c>Data</c>, así que basta con devolverle sus bytes.
    /// </summary>
    internal static SaveFile CopiaSinTocar(SaveFile s)
    {
        var antes = s.Data.ToArray();
        var copia = s.Clone();
        antes.CopyTo(s.Data);
        return copia;
    }

    public static ObjetivoCien InstalacionAlMaximo(InstalacionDesafio inst)
        => new("resto.desafio." + inst.Clave, NivelCien.Resto, T($"{inst.Nombre.Es} al máximo", $"{inst.Nombre.En} maxed out"),
            T("Rachas, récords y contadores al tope del juego, con lo que el juego recalcula.", "Streaks, records and counters at the game's cap, with what the game recalculates."),
            EditorCien.Desafios, EnDesafios,
            s =>
            {
                var copia = CopiaSinTocar(s);
                inst.MaximoTodo(copia);
                var modos = inst.Modos(s);
                var iguales = modos.Count(m => inst.Leer(s, m).Valores.Select(v => v.Valor).SequenceEqual(inst.Leer(copia, inst.Modo(copia, m.Clave)).Valores.Select(v => v.Valor)));
                return new(iguales, modos.Count);
            },
            s => inst.MaximoTodo(s));
}
