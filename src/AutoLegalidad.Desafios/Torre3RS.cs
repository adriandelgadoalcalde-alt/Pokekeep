// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using static System.Buffers.Binary.BinaryPrimitives;

namespace AutoLegalidad.Desafios;

/// <summary>
/// Torre Batalla de Rubí y Zafiro (3-dic-2026). Ni PKHeX ni Pokekeep la editaban, y una de las cuatro estrellas de la ficha de entrenador de Rubí y Zafiro es una racha récord de más de 49 victorias.
///
/// FUENTES (pret/pokeruby):
/// <list type="bullet">
/// <item>Estructura: <c>struct BattleTowerData</c> en <c>SaveBlock2 + 0xA8</c> (<c>include/global.h</c>): récords por nivel <c>recordWinStreaks[2]</c> en <c>0x560</c>, victorias totales en
/// <c>0x570</c> y mejor racha en <c>0x572</c> (desplazamientos desde el inicio de SaveBlock2). Índice 0 = Nv. 50, 1 = Nv. 100 (<c>battleTowerLevelType</c>).</item>
/// <item>Estrella: <c>trainer_card.c</c> cuenta una si <c>bestBattleTowerWinStreak &gt; 49</c>.</item>
/// <item>Coherencia: al guardar en la Torre, <c>SaveCurrentWinStreak</c> (<c>src/battle_tower.c</c>) sube el récord del nivel si la racha lo supera, rehace la mejor racha como el mayor de los dos récords
/// (con tope 9999) y la copia en la estadística de juego <c>GAME_STAT_BATTLE_TOWER_BEST_STREAK</c> (32, <c>include/constants/game_stat.h</c>). Por eso «Máximo» sube los récords y no solo la mejor
/// racha: con solo la mejor racha, el juego la volvería a bajar la próxima vez.</item>
/// <item>Topes: récords y mejor racha 9999 (<c>GetCurrentBattleTowerWinStreak</c> y <c>SaveCurrentWinStreak</c>); victorias totales 9999 (la suma de una victoria no pasa de ahí).</item>
/// <item>La racha actual no se guarda tal cual: sale de los contadores de reto y combate (<c>(reto − 1)·7 − 1 + combate</c>) y de un estado del reto (<c>var_4AE</c>). No se toca: cambiarla a medio
/// reto no está comprobado y la estrella no la mira.</item>
/// <item>No hay jefe: en la Torre de Rubí y Zafiro los rivales salen de una tabla por reto, sin cerebro de la frontera.</item>
/// </list>
/// </summary>
public sealed class Torre3RS : InstalacionDesafio
{
    public const int Tope = 9999;
    /// <summary><c>GAME_STAT_BATTLE_TOWER_BEST_STREAK</c>.</summary>
    public const int EstadisticaMejorRacha = 32;

    private const int RecordPorNivel = 0x560;
    private const int VictoriasTotales = 0x570;
    private const int MejorRacha = 0x572;

    private ModoDesafio[]? _modos;

    private Torre3RS() : base("torre3rs", Textos.Doble("inst.3.torre_rs"), Textos.Doble("juego.rs")) { }

    public static Torre3RS Instancia { get; } = new();

    public override bool Aplica(SaveFile sav) => sav is SAV3RS;

    public override bool TieneJefe => false;

    private static Span<byte> B2(SaveFile s) => ((SAV3RS)s).SmallBlock.Data;

    private static long Leer16(SaveFile s, int ofs) => ReadUInt16LittleEndian(B2(s)[ofs..]);

    private static void Escribir16(SaveFile s, int ofs, long v) => WriteUInt16LittleEndian(B2(s)[ofs..], (ushort)Math.Clamp(v, 0, Tope));

    public override IReadOnlyList<ModoDesafio> Modos(SaveFile sav) => _modos ??=
    [
        new ModoDesafio("nv50", Textos.Doble("nivel.nv50"), NivelDesafio.Nv50,
        [
            Campo("record", "campo.record_racha", RolCampo.Record, Tope, s => Leer16(s, RecordPorNivel), (s, v) => Escribir16(s, RecordPorNivel, v)),
        ]),
        new ModoDesafio("nv100", Textos.Doble("nivel.nv100"), NivelDesafio.Abierto,
        [
            Campo("record", "campo.record_racha", RolCampo.Record, Tope, s => Leer16(s, RecordPorNivel + 2), (s, v) => Escribir16(s, RecordPorNivel + 2, v)),
        ]),
        new ModoDesafio("general", Textos.Doble("modo.general"), NivelDesafio.NoAplica,
        [
            // La mejor racha la deriva el juego de los dos récords: «Máximo» no la escribe directamente (la deja la coherencia), pero se puede editar y su tope es el del juego.
            Campo("mejor_racha", "campo.mejor_racha_ficha", RolCampo.Record, null, s => Leer16(s, MejorRacha), (s, v) => EscribirMejorRacha(s, v), Tope),
            Campo("victorias", "campo.victorias", RolCampo.Otro, Tope, s => Leer16(s, VictoriasTotales), (s, v) => Escribir16(s, VictoriasTotales, v)),
        ]),
    ];

    /// <summary>La mejor racha y su estadística de juego van juntas, como en <c>SaveCurrentWinStreak</c>.</summary>
    private static void EscribirMejorRacha(SaveFile s, long v)
    {
        var valor = Math.Clamp(v, 0, Tope);
        Escribir16(s, MejorRacha, valor);
        ((SAV3)s).SetRecord(EstadisticaMejorRacha, (uint)valor);
    }

    protected override void Coherencia(SaveFile sav, ModoDesafio modo)
    {
        // Lo que hace el juego al guardar en la Torre: mejor racha = el mayor de los dos récords. Y nunca hay menos victorias totales que la mejor racha.
        var mejor = Math.Max(Leer16(sav, RecordPorNivel), Leer16(sav, RecordPorNivel + 2));
        EscribirMejorRacha(sav, mejor);
        if (Leer16(sav, VictoriasTotales) < mejor)
            Escribir16(sav, VictoriasTotales, mejor);
    }

    internal override PlanJefe Planificar(SaveFile sav, ModoDesafio modo, JefeDesafio jefe) => PlanJefe.No("motivo.rs_sin_jefe");
}
