// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Reglas;
using AutoLegalidad.Contracts;
using AutoLegalidad.Engine.Generation;
using AutoLegalidad.Ui.Operation;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Bulk;

/// <summary>
/// Textos de «Corregir los Pokémon con problemas» en el escritorio (1.3.2), el «Corregir todo» de Integridad en Android. En la 1.3.1/1.3.2 previa era «Corregir el ID de otra edición» y dejaba
/// los variocolor; Adrian (5-dic-2026) pidió corregir todo lo que esté mal salvo los clones, variocolor incluidos.
/// </summary>
public static class OtherCartridgeFixTexts
{
    public static string Title => AppIdioma.T("Corregir los Pokémon con problemas", "Fix Pokémon with problems");
    public static string Menu => Title + "…";
    public static string MenuHelp => AppIdioma.T(
        "Corrige de una vez todo lo que PKHeX marca en la partida salvo los clones: lo ilegal lo legaliza el motor de Pokekeep, y lo que nació en otra edición con el ID de tu partida (PKHeX avisa de «uso compartido del ID de Entrenador en varias versiones») pasa al ID de «tu otro cartucho». Los variocolor siguen siéndolo si su origen lo permite. Se puede deshacer de una vez.",
        "Fixes in one go everything PKHeX flags in the save except clones: the Pokekeep engine legalizes illegal Pokémon, and those born in another edition with your save’s ID (PKHeX warns about a “trainer ID shared across versions”) move to the ID of “your other cartridge”. Shiny Pokémon stay shiny when their origin allows it. It can be undone in one go.");
    public static string NoneFound => AppIdioma.T("No hay nada que corregir: ningún Pokémon es ilegal ni lleva el ID de la partida habiendo nacido en otra edición (los clones no cuentan).", "There is nothing to fix: no Pokémon is illegal or carries this save’s ID after being born in another edition (clones don’t count).");
    public static string Confirm(int count) => AppIdioma.F(
        "{0} Pokémon tienen algún problema que se puede corregir: son ilegales o nacieron en otra edición con el ID de esta partida.\n\nLos ilegales los legaliza el motor de Pokekeep; los de otra edición pasan al ID de «tu otro cartucho» (mismo nombre, sexo e idioma). Los variocolor siguen siéndolo si su origen lo permite. Los clones no se tocan.\n\nSe puede deshacer de una vez. ¿Corregirlos?",
        "{0} Pokémon have a problem that can be fixed: they are illegal or were born in another edition with this save’s ID.\n\nThe Pokekeep engine legalizes the illegal ones; those from another edition move to the ID of “your other cartridge” (same name, gender and language). Shiny Pokémon stay shiny when their origin allows it. Clones are left alone.\n\nIt can be undone in one go. Fix them?", count);
    public static string Searching => AppIdioma.T("Buscando qué hay que corregir…", "Looking for what needs fixing…");
    public static string Summary(int written, int byEngine) => byEngine > 0
        ? AppIdioma.F("Corregidos {0} (de ellos, {1} con el motor de Pokekeep).", "Fixed {0} ({1} of them with the Pokekeep engine).", written, byEngine)
        : AppIdioma.F("Corregidos {0}.", "Fixed {0}.", written);
    public static string IdOnly => AppIdioma.T("ID de su otro cartucho.", "ID of its other cartridge.");
    public static string WithEngine => AppIdioma.T("ID de su otro cartucho; el motor lo rehízo para que siga siendo legal.", "ID of its other cartridge; the engine rebuilt it so it stays legal.");
    public static string Legalized => AppIdioma.T("Era ilegal: lo legalizó el motor de Pokekeep.", "It was illegal: the Pokekeep engine legalized it.");
    public static string ShinyLost => AppIdioma.T("Corregido, pero ya no es variocolor: su origen no lo permite con un ID legal.", "Fixed, but it’s no longer shiny: its origin doesn’t allow it with a legal ID.");
    public static string EngineCouldNot => AppIdioma.T("El motor no encontró cómo dejarlo legal: se queda como estaba.", "The engine found no way to make it legal: it stays as it was.");
}

public sealed partial class BulkCoordinator
{
    /// <summary>
    /// 1.3.2, «Corregir los Pokémon con problemas» en el escritorio (el «Corregir todo» de Integridad en Android), con la regla compartida <see cref="IntegrityRepair"/>: todo lo marcado salvo los
    /// clones. Lo que nació en otra edición con el ID de la partida pasa al ID fijo de «tu otro cartucho» (solo el ID si basta; si no, el motor con el ID nuevo); lo ilegal lo legaliza el motor. Los
    /// variocolor se mandan al motor como variocolor con el ID nuevo, así que lo siguen siendo si su origen lo permite. Todo en UNA transacción (<see cref="BulkTransaction"/>): un único Deshacer,
    /// casilla comprobada contra cómo estaba al empezar.
    /// </summary>
    public async Task<BulkOutcome> RunOtherCartridgeFixAsync(int? workers = null)
    {
        if (_current is not null || _single?.IsBusy == true)
            return Finish(BusyOutcome(BulkKind.Edit), publish: false);
        var run = new RunState();
        _current = run;
        try
        {
            return Finish(await RunOtherCartridgeFixCoreAsync(run, workers).ConfigureAwait(true));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Diagnostico.RegistroOperaciones.Excepcion(OtherCartridgeFixTexts.Title, ex);
            return Finish(Failure(BulkKind.Edit, AppIdioma.T("Error inesperado en Pokekeep", "Unexpected error in Pokekeep"), AppIdioma.F("No se ha modificado nada. {0}: {1}", "Nothing was modified. {0}: {1}", ex.GetType().Name, ex.Message), run));
        }
        finally
        {
            _current = null;
            run.Cts.Dispose();
        }
    }

    /// <summary>Cuántos Pokémon de la partida abierta corregiría (un análisis conjunto: llamarlo fuera del hilo de la pantalla).</summary>
    public int CountOtherCartridgeFix() => IntegrityRepair.Find(_host.Env.SAV).Count;

    private async Task<BulkOutcome> RunOtherCartridgeFixCoreAsync(RunState run, int? workers)
    {
        var env = _host.Env;
        var sav = env.SAV;
        var settings = _settings();
        Report(run, OtherCartridgeFixTexts.Searching, null);
        var casos = await Task.Run(() => IntegrityRepair.Find(sav, cancel: run.Cts.Token), run.Cts.Token).ConfigureAwait(true);
        var title = OtherCartridgeFixTexts.Title;
        if (casos.Count == 0)
            return Outcome(BulkKind.Edit, OutcomeKind.NotApplied, OtherCartridgeFixTexts.NoneFound, null, new BulkReport(title, [], editReport: true), null, run, 0, []);

        var hashes = casos.Select(c => EntityBytes.Sha256(EntityBytes.Export(c.Original, EntityBytes.UsesPartySize(c.Original, c.Slot.Source.Type)))).ToList();
        var writes = new List<BulkWrite>();
        var rows = new Dictionary<int, (BulkStatus Status, string Reason)>();
        for (var i = 0; i < casos.Count; i++)
        {
            if (casos[i].Direct is { } r)
            {
                writes.Add(new BulkWrite { Id = i, Slot = casos[i].Slot.Source, Candidate = r, ExpectedOriginalSha256 = hashes[i] });
                rows[i] = (BulkStatus.Changed, OtherCartridgeFixTexts.IdOnly);
            }
        }

        // Los que con el ID nuevo quedan peor: el motor los rehace partiendo del Pokémon con el ID de su cartucho (como «Legalizar» en Android).
        var conMotor = Enumerable.Range(0, casos.Count).Where(i => casos[i].Direct is null).ToList();
        IReadOnlyList<BulkJobResult> results = [];
        var porMotor = new HashSet<int>();
        if (conMotor.Count > 0)
        {
            var (manifest, problem) = await EnsureManifestAsync(run).ConfigureAwait(true);
            if (run.UserCancelled) return Outcome(BulkKind.Edit, OutcomeKind.Cancelled, Textos.OperacionCancelada, AppIdioma.T("No se ha cambiado nada.", "Nothing was changed."), new BulkReport(title, [], editReport: true), null, run, 0, []);
            if (manifest is null)
                foreach (var i in conMotor) rows[i] = (BulkStatus.EngineError, problem ?? OtherCartridgeFixTexts.EngineCouldNot);
            else
            {
                var jobs = conMotor.Select(i =>
                {
                    var slot = casos[i].Slot.Source;
                    var original = casos[i].Original;
                    var borrador = casos[i].Draft;
                    var partySize = EntityBytes.UsesPartySize(borrador, slot.Type);
                    var target = RequestBuilder.TargetFor(sav, slot.Type);
                    var selection = slot is SlotInfoBox b ? SelectionInfoFactory.Box(b.Box, b.Slot) : new SelectionInfo { Kind = "Party", Slot = slot.Slot };
                    return new BulkJob
                    {
                        Id = i,
                        Label = $"{PokekeepCoordinator.SpeciesName(original.Species, DataLanguage)} · {BulkScope.Describe(slot)}",
                        Attempts = [new BulkAttemptSpec(null, deadline => RequestBuilder.Create(manifest, borrador.Clone(), partySize, target, LegalizeAction.Legalize, deadline, selection,
                            optimizeStats: settings.OptimizeStatsOnLegalize, allowHomeTrackerless: settings.AllowHomeTrackerless, coherentHistory: settings.CoherentHistory))],
                    };
                }).ToList();
                string? stopped;
                (results, stopped) = await RunJobsAsync(run, env, jobs, workers, AppIdioma.T("Corrigiendo", "Fixing"), perCase: TimeSpan.FromSeconds(60)).ConfigureAwait(true);
                if (run.TargetChanged)
                    return Outcome(BulkKind.Edit, OutcomeKind.TargetChanged, AppIdioma.T("Resultado descartado", "Result discarded"), Textos.PartidaCambio, new BulkReport(title, [], editReport: true), null, run, 0, results);
                if (run.UserCancelled)
                    return Outcome(BulkKind.Edit, OutcomeKind.Cancelled, Textos.OperacionCancelada, AppIdioma.T("No se ha aplicado ningún cambio.", "No change was applied."), new BulkReport(title, [], editReport: true), null, run, 0, results);
                foreach (var r in results)
                {
                    var i = r.Job.Id;
                    var original = casos[i].Original;
                    var parsed = r.State == BulkRunState.Done && r.Final is { Status: ResponseStatus.Success or ResponseStatus.SuccessNeedsHome } f ? ParseCandidate(f, sav, original.Species, original.Form, out _) : null;
                    // Solo vale lo que admite Finalize: misma especie, legal y sin volver a provocar el aviso de ID compartido entre versiones.
                    if (parsed is not null && IntegrityRepair.Finalize(sav, original, parsed, casos[i].Slot.Source.Type) is { } final)
                    {
                        parsed = final;
                        writes.Add(new BulkWrite { Id = i, Slot = casos[i].Slot.Source, Candidate = parsed, NeedsHome = r.Final!.Status == ResponseStatus.SuccessNeedsHome, ExpectedOriginalSha256 = hashes[i] });
                        rows[i] = (BulkStatus.Changed, IntegrityRepair.LostShiny(original, parsed) ? OtherCartridgeFixTexts.ShinyLost
                            : casos[i].Kind == RepairKind.OtherEditionId ? OtherCartridgeFixTexts.WithEngine : OtherCartridgeFixTexts.Legalized);
                        porMotor.Add(i);
                    }
                    else rows[i] = (r.State == BulkRunState.Done && r.Final is { Status: ResponseStatus.Timeout } ? BulkStatus.TimedOut : BulkStatus.FailedFinalCheck, OtherCartridgeFixTexts.EngineCouldNot);
                }
            }
        }

        Report(run, Textos.Comprobando, null);
        var validated = await Task.Run(() => BulkTransaction.Validate(sav, writes)).ConfigureAwait(true);
        foreach (var w in validated.Rejected) rows[w.Id] = (BulkStatus.FailedFinalCheck, Textos.ValidacionFallida);
        Report(run, Textos.Aplicando, null);
        var applied = BulkTransaction.Apply(_host, env, validated.Valid);
        foreach (var a in applied.Results.Where(a => !a.Written))
            rows[a.Write.Id] = (a.Status == BulkWriteStatus.SlotChanged ? BulkStatus.SlotChanged : BulkStatus.FailedFinalCheck, a.Detail ?? Textos.ValidacionFallida);
        if (applied.Results.Count > 0 && applied.Results.All(x => x.Status == BulkWriteStatus.TargetChanged))
            return Outcome(BulkKind.Edit, OutcomeKind.TargetChanged, AppIdioma.T("Resultado descartado", "Result discarded"), Textos.PartidaCambio, new BulkReport(title, [], editReport: true), null, run, 0, results);

        var report = new BulkReport(title, [.. Enumerable.Range(0, casos.Count).Select(i => new BulkReportRow
        {
            Number = i + 1,
            Pokemon = PokekeepCoordinator.SpeciesName(casos[i].Original.Species, DataLanguage),
            Status = rows.TryGetValue(i, out var s) ? s.Status : BulkStatus.NotApplicable,
            Slot = BulkScope.Describe(casos[i].Slot.Source),
            Level = casos[i].Original.CurrentLevel,
            Reason = rows.TryGetValue(i, out var s2) ? s2.Reason : null,
        })], editReport: true);
        var written = applied.WrittenCount;
        var engineWritten = applied.Results.Count(x => x.Written && porMotor.Contains(x.Write.Id));
        var headline = OtherCartridgeFixTexts.Summary(written, engineWritten);
        var notFixed = rows.Count(kv => kv.Value.Status != BulkStatus.Changed);
        var detail = notFixed > 0 ? AppIdioma.F("{0} sin corregir: el motivo de cada uno está en el informe.", "{0} not fixed: the reason for each one is in the report.", notFixed) : null;
        return Outcome(BulkKind.Edit, written == 0 ? OutcomeKind.NotApplied : applied.Results.Any(x => x.Written && x.Write.NeedsHome) ? OutcomeKind.AppliedNeedsHome : OutcomeKind.Applied,
            headline, detail, report, applied.Undo, run, written, results);
    }
}
