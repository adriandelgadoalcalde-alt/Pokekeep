// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>
/// Claves de las misiones de Leyendas Z-A en la tabla de misiones de la partida (<c>KEventWorkQuest</c>, 0xB9B223B9): el FNV-1a de 64 bits del nombre interno de cada variable
/// (<c>SYS_WORK_MAINQUEST_NN_MM</c>) de las 42 misiones principales numeradas. Valor 255 = completada, 0 o ausente = sin hacer. Solo números: ni nombres ni títulos del juego.
/// Origen: la investigación de la web del 100 % (pk100), contrastada con una partida completa y otra a medias (42 principales; las secundarias no se cuentan: ni la partida completa las tiene todas).
/// </summary>
public static class MisionesZA
{
    public const ulong Completada = 255;

    public static readonly ulong[] Principales =
    [
        0x496A81FE151FD180, 0x496A84FE151FD699, 0x73E899F2CBB74A97, 0x73E89AF2CBB74C4A, 0x72AD4DEDA4A9AE22, 0x72AD4CEDA4A9AC6F,
        0x72AD4BEDA4A9AABC, 0x72AD4AEDA4A9A909, 0x72AD49EDA4A9A756, 0x7B0F9627CE58E631, 0x7B0F9327CE58E118, 0x7B0F9427CE58E2CB,
        0x7B0F9927CE58EB4A, 0x7B0F9A27CE58ECFD, 0xA58E0B1C84F0FD4F, 0xA58E0A1C84F0FB9C, 0xA58E0D1C84F100B5, 0xA58E0C1C84F0FF02,
        0xA58E071C84F0F683, 0x798702162386E953, 0x798703162386EB06, 0x798704162386ECB9, 0x798705162386EE6C, 0x798706162386F01F,
        0xCD1D570C13086BF1, 0xCD1D560C13086A3E, 0xCD1D550C1308688B, 0xCD1D540C130866D8, 0xCD1D5B0C130872BD, 0xCD1D5A0C1308710A,
        0xD7331E463E2A104D, 0xD7331B463E2A0B34, 0xD7331C463E2A0CE7, 0xD73319463E2A07CE, 0xD7331A463E2A0981, 0xA979123FDB4E62B8,
        0xA979153FDB4E67D1, 0x30FCADD0C5E77672, 0x30FCACD0C5E774BF, 0x30FCABD0C5E7730C, 0x30FCAAD0C5E77159, 0x30FCA9D0C5E76FA6,
    ];

}
