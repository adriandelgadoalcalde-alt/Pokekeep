// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

public enum DestinoPlantilla { Equipo, Caja, NoSeColoca }

/// <summary>Qué pasará con un Pokémon de la plantilla (o del equipo actual): a dónde va (o por qué no se coloca), ya convertido al formato de la partida y con los avisos de compatibilidad del Core.</summary>
public sealed record ItemPlan(string Nombre, PKM? Pokemon, DestinoPlantilla Destino, ISlotInfo? Casilla, string? Motivo, IReadOnlyList<string> Avisos)
{
    /// <summary>La casilla escrita en palabras («Caja 3, casilla 12», «Equipo, casilla 2»).</summary>
    public string DescripcionCasilla => Casilla is null ? string.Empty : AplicadorPlantillaEscritorio.Describir(Casilla);
}

/// <summary>El plan de aplicar una plantilla: los de la plantilla (al equipo, a una caja o sin colocar), los del equipo actual que pasan a las cajas y, si no se puede, por qué.</summary>
public sealed record PlanAplicacion(PlantillaEquipo Plantilla, IReadOnlyList<ItemPlan> Items, IReadOnlyList<ItemPlan> Desplazados, string? Bloqueo = null, int CasillasLibres = 0)
{
    public int EnEquipo => Items.Count(i => i.Destino == DestinoPlantilla.Equipo);
    public int EnCaja => Items.Count(i => i.Destino == DestinoPlantilla.Caja);
    public int NoColocados => Items.Count(i => i.Destino == DestinoPlantilla.NoSeColoca);
    public int Colocables => EnEquipo + EnCaja;
    public int AlaCaja => Desplazados.Count(i => i.Destino == DestinoPlantilla.Caja);
    public bool Aplicable => Bloqueo is null && Colocables > 0;
}

/// <summary>
/// «Aplicar a la partida» (X37, X44 en Android; 1.4.0 en el escritorio): la plantilla PASA A SER el equipo y los Pokémon que había en el equipo van a las primeras casillas libres de las cajas, y si la plantilla trae más
/// de los que caben, el resto va a las cajas detrás. Es el mismo algoritmo que <c>AplicadorPlantilla</c> de Android, sin su historial: cada Pokémon pasa por la conversión del Core (<c>EntityConverter.ConvertToType</c> y
/// <c>EvaluateCompatibility</c>), el que no existe en el juego o no se convierte se avisa y no se coloca, y si en las cajas no hay sitio para el equipo actual no se escribe NADA a medias. Planificar no escribe;
/// Aplicar escribe el plan que se enseñó. Una prueba compara el resultado byte a byte con el de Android sobre la misma partida.
/// </summary>
public static class AplicadorPlantillaEscritorio
{
    /// <summary>Los ajustes de escritura de un Pokémon: sin adaptarlo ni registrarlo en la Pokédex, pero con suma de control y reglas de la casilla (los mismos de Android, <c>EscrituraCasillas.SinImportar</c>).</summary>
    public static EntityImportSettings SinImportar { get; } = EntityImportSettings.FromFlags(EntityImportFlags.Condition | EntityImportFlags.Checksum);

    public static string Describir(ISlotInfo info) => info switch
    {
        SlotInfoBox b => AppIdioma.F("Caja {0}, casilla {1}", "Box {0}, slot {1}", b.Box + 1, b.Slot + 1),
        SlotInfoParty p => AppIdioma.F("Equipo, casilla {0}", "Party, slot {0}", p.Slot + 1),
        _ => AppIdioma.F("Casilla {0}", "Slot {0}", info.Slot + 1),
    };

    /// <summary>Por qué NO se puede escribir <paramref name="pk"/> en <paramref name="destino"/> (null si se puede): lo que decide <c>CheckDest</c> de PKHeX.</summary>
    public static string? Bloqueo(SaveFile sav, ISlotInfo destino, PKM pk)
    {
        if (!destino.CanWriteTo(sav)) return MessageStrings.MsgSaveSlotLocked;
        return destino.CanWriteTo(sav, pk) switch
        {
            WriteBlockedMessage.InvalidPartyConfiguration => MessageStrings.MsgSaveSlotEmpty,
            WriteBlockedMessage.InvalidDestination => MessageStrings.MsgSaveSlotLocked,
            WriteBlockedMessage.IncompatibleFormat => MessageStrings.MsgSaveSlotBadData,
            _ => null,
        };
    }

    /// <param name="idioma">El idioma de los avisos de compatibilidad del Core («es» o «en»).</param>
    public static PlanAplicacion Planificar(SaveFile sav, PlantillaEquipo plantilla, int cajaInicial, GameStrings textos, string idioma)
    {
        var tieneEquipo = sav.HasParty && sav.State.Exportable;
        var capacidadEquipo = tieneEquipo ? 6 : 0;

        var miembros = new List<(string Nombre, PKM? Pk, string? Motivo, IReadOnlyList<string> Avisos, bool Equipo)>();
        var equipoNuevo = 0; var soloHuevos = true;
        foreach (var miembro in plantilla.Miembros)
        {
            var origen = PlantillaEquipo.Leer(miembro);
            if (origen is null) { miembros.Add(("#", null, EquipoTextos.PlantillaDanadaMotivo, [], false)); continue; }
            var nombre = origen.Species < textos.Species.Count ? textos.Species[origen.Species] : "#" + origen.Species;
            var pk = Convertir(sav, origen, out var motivo);
            if (pk is null) { miembros.Add((nombre, null, motivo, [], false)); continue; }
            var avisos = sav.EvaluateCompatibility(pk, idioma);
            var alEquipo = equipoNuevo < capacidadEquipo && BloqueoEquipo(sav, pk) is null;
            if (alEquipo) { equipoNuevo++; if (!pk.IsEgg) soloHuevos = false; }
            miembros.Add((nombre, pk, null, avisos, alEquipo));
        }

        var actuales = new List<(string Nombre, PKM Pk)>();
        if (equipoNuevo > 0)
            for (var i = 0; i < Math.Min(6, sav.PartyCount); i++)
            {
                var pk = sav.GetPartySlotAtIndex(i);
                if (pk.Species == 0) continue;
                actuales.Add((pk.Species < textos.Species.Count ? textos.Species[pk.Species] : "#" + pk.Species, pk.Clone()));
            }

        var reservadas = new HashSet<(int Caja, int Casilla)>();
        var desplazados = new List<ItemPlan>();
        var faltaSitio = false;
        foreach (var (nombre, pk) in actuales)
        {
            var libre = PrimeraLibre(sav, pk, cajaInicial, reservadas);
            if (libre is null) { faltaSitio = true; desplazados.Add(new ItemPlan(nombre, pk, DestinoPlantilla.NoSeColoca, null, EquipoTextos.AplicarSinSitio, [])); continue; }
            if (libre is SlotInfoBox b) reservadas.Add((b.Box, b.Slot));
            desplazados.Add(new ItemPlan(nombre, pk, DestinoPlantilla.Caja, libre, null, []));
        }
        var items = new List<ItemPlan>();
        var k = 0;
        foreach (var (nombre, pk, motivo, avisos, alEquipo) in miembros)
        {
            if (pk is null) { items.Add(new ItemPlan(nombre, null, DestinoPlantilla.NoSeColoca, null, motivo, avisos)); continue; }
            if (alEquipo) { items.Add(new ItemPlan(nombre, pk, DestinoPlantilla.Equipo, new SlotInfoParty(k++), null, avisos)); continue; }
            var libre = PrimeraLibre(sav, pk, cajaInicial, reservadas);
            if (libre is null) { items.Add(new ItemPlan(nombre, pk, DestinoPlantilla.NoSeColoca, null, EquipoTextos.AplicarSinSitio, avisos)); continue; }
            if (libre is SlotInfoBox b) reservadas.Add((b.Box, b.Slot));
            items.Add(new ItemPlan(nombre, pk, DestinoPlantilla.Caja, libre, null, avisos));
        }

        var libres = LibresEnCajas(sav);
        string? bloqueo = null;
        if (faltaSitio) bloqueo = EquipoTextos.AplicarSinSitioEnCajas(actuales.Count, libres);
        else if (equipoNuevo > 0 && soloHuevos) bloqueo = EquipoTextos.AplicarSoloHuevos;
        return new PlanAplicacion(plantilla, items, desplazados, bloqueo, libres);
    }

    private static string? BloqueoEquipo(SaveFile sav, PKM pk)
        => !new SlotInfoParty(0).CanWriteTo(sav) ? MessageStrings.MsgSaveSlotLocked : pk.Species == 0 ? MessageStrings.MsgSaveSlotEmpty : null;

    private static int LibresEnCajas(SaveFile sav)
    {
        if (!sav.HasBox || sav.BoxCount == 0) return 0;
        var n = 0;
        for (var b = 0; b < sav.BoxCount; b++)
            for (var s = 0; s < sav.BoxSlotCount; s++)
            {
                var info = new SlotInfoBox(b, s, sav);
                if (info.CanWriteTo(sav) && info.Read(sav).Species == 0) n++;
            }
        return n;
    }

    private static PKM? Convertir(SaveFile sav, PKM origen, out string? motivo)
    {
        motivo = null;
        if (origen.Species > sav.MaxSpeciesID) { motivo = EquipoTextos.NoExisteEnElJuego; return null; }
        var destino = sav.PKMType;
        var pk = EntityConverter.ConvertToType(origen, destino, out var resultado);
        if (pk is null) { motivo = EquipoTextos.NoSePuedeConvertir(resultado.GetDisplayString(origen, destino)); return null; }
        if (sav is ILangDeviantSave il && !EntityConverter.IsCompatibleGB(origen, il.Japanese, pk.Japanese)) { motivo = EquipoTextos.NoSePuedeConvertir(EntityConverterResult.IncompatibleLanguageGB.GetIncompatibleGBMessage(pk, il.Japanese)); return null; }
        if (!sav.Personal.IsPresentInGame(pk.Species, pk.Form)) { motivo = EquipoTextos.NoExisteEnElJuego; return null; }
        return pk;
    }

    private static ISlotInfo? PrimeraLibre(SaveFile sav, PKM pk, int cajaInicial, HashSet<(int Caja, int Casilla)> reservadas)
    {
        if (!sav.HasBox || sav.BoxCount == 0) return null;
        for (var b = 0; b < sav.BoxCount; b++)
        {
            var caja = (cajaInicial + b) % sav.BoxCount;
            for (var s = 0; s < sav.BoxSlotCount; s++)
            {
                if (reservadas.Contains((caja, s))) continue;
                var info = new SlotInfoBox(caja, s, sav);
                if (info.CanWriteTo(sav) && info.Read(sav).Species == 0 && Bloqueo(sav, info, pk) is null) return info;
            }
        }
        return null;
    }

    /// <summary>
    /// Escribe el plan en la partida. Devuelve cuántos Pokémon de la plantilla se escribieron (0 si el plan no es aplicable: nada a medias). Primero salen a las cajas el equipo actual y lo que la plantilla no mete en el
    /// equipo; luego se vacía el equipo y se escribe el nuevo en orden.
    /// </summary>
    public static int Aplicar(SaveFile sav, PlanAplicacion plan)
    {
        if (!plan.Aplicable) return 0;
        var alEquipo = plan.Items.Where(i => i.Destino == DestinoPlantilla.Equipo && i.Pokemon is not null).ToList();
        var desplazados = plan.Desplazados.Where(i => i.Destino == DestinoPlantilla.Caja && i.Pokemon is not null && i.Casilla is not null).ToList();
        var aCajas = plan.Items.Where(i => i.Destino == DestinoPlantilla.Caja && i.Pokemon is not null && i.Casilla is not null).ToList();
        var n = 0;
        foreach (var i in desplazados) i.Casilla!.WriteTo(sav, i.Pokemon!.Clone(), SinImportar);
        foreach (var i in aCajas) if (i.Casilla!.WriteTo(sav, i.Pokemon!, default)) n++;
        if (alEquipo.Count == 0) return n;
        for (var p = Math.Min(6, sav.PartyCount) - 1; p >= 0; p--) new SlotInfoParty(p).WriteTo(sav, sav.BlankPKM, EntityImportSettings.Verbatim);
        for (var p = 0; p < alEquipo.Count; p++)
            if (new SlotInfoParty(p).WriteTo(sav, alEquipo[p].Pokemon!, default)) n++;
        return n;
    }

    /// <summary>La huella del plan (para comprobar que la partida no cambió entre que se enseñó y se confirmó): destino, casilla, especie y PID de cada Pokémon más el bloqueo.</summary>
    public static string Huella(PlanAplicacion plan) => string.Join("|", plan.Items.Concat(plan.Desplazados).Select(i => $"{i.Destino}:{(i.Casilla is { } c ? Describir(c) : "-")}:{i.Pokemon?.Species}:{i.Pokemon?.PID}")) + $"|{plan.Bloqueo}";
}
