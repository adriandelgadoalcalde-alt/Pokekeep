// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.Ajustes.Pkhex;

public static partial class ConsumidoresPkhex
{
    static partial void DeclararPiloto(Action<string, string> d)
    {
        // Escritura de ranuras: desde PKHeX 26.12.02, StartupUtil.ReloadSettings las junta en SaveFile.DefaultImportFlags (SlotWriteSettings.GetImportFlags), que el Core usa en las escrituras
        // con los ajustes por defecto («Cajas > Cargar cajas» con «Usar los ajustes», volcados de cajas).
        d("SlotWrite.SetUpdateDex", "Core: SaveFile.DefaultImportFlags (Dex) al colocar un Pokémon con los ajustes por defecto (Pokédex de la partida)");
        d("SlotWrite.SetUpdatePKM", "Core: SaveFile.DefaultImportFlags (Adapt) al colocar un Pokémon (manejador y formato adaptados a la partida)");
        d("SlotWrite.SetUpdateRecords", "Core: SaveFile.DefaultImportFlags (Records) al colocar un Pokémon (contadores de huevos y capturas)");
        d("SlotWrite.WriteVerbatim", "Core: SaveFile.DefaultImportFlags = None (escribir literalmente, sin ninguna modificación automática), nuevo en PKHeX 26.12.02");
        d("SlotWrite.SetConditionSlot", "Core: SaveFile.DefaultImportFlags (Condition): acondicionar la ranura (PP al dejarlo en la caja, formas, estadísticas del equipo), nuevo en PKHeX 26.12.02");
        d("SlotWrite.SetRefreshChecksum", "Core: SaveFile.DefaultImportFlags (Checksum): recalcular la suma al escribir, nuevo en PKHeX 26.12.02");
        // Verificar todos los Pokémon (Partida > Integridad): BulkAnalysis recibe Legality.Bulk como en SAVEditor.ClickVerifyStoredEntities.
        d("Legality.Bulk.CheckActiveHandler", "Partida > Integridad > Verificar todos los Pokémon (BulkAnalysisSettings)");
    }
}
