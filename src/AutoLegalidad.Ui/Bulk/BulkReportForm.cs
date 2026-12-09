// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Ui.Controls;
using System.Text;
using AutoLegalidad.Contracts;

namespace AutoLegalidad.Ui.Bulk;

/// <summary>
/// Informe final de una operación masiva (diseño §1.11 y §2.3): ventana NO modal, una fila por Pokémon con su estado, filtro por estado, «Copiar» y «Guardar informe…» (TXT o CSV donde elija el
/// usuario: nada se sube a ningún sitio, regla 15; y nunca lleva bytes de la partida, regla 13). En la edición masiva, una columna por operación (✔ cambiado · = ya óptimo · — no aplicable · ✖ fallo)
/// con el motivo al pasar el ratón y en «Ver detalle» (los cambios antes/después).
/// </summary>
public sealed class BulkReportForm : AutoLegalidad.Ui.Controls.FormularioPokekeep
{
    private static string AllStates => AppIdioma.T("Todos los estados", "All statuses");
    private static readonly string[] OperationOrder = [.. AdjustOperationNames.Order];

    private readonly Label _title = new() { Name = "L_PokekeepInformeTitulo", Dock = DockStyle.Top, Height = 28, Font = new Font(SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont, FontStyle.Bold), Padding = new Padding(8, 6, 8, 0) };
    private readonly Label _totals = new() { Name = "L_PokekeepInformeTotales", Dock = DockStyle.Top, Height = 40, Padding = new Padding(8, 0, 8, 0), AutoEllipsis = true };
    private readonly ComboBox _filter = new() { Name = "CB_PokekeepInformeFiltro", DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
    private readonly ListView _list = new() { Name = "LV_PokekeepInforme", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, HideSelection = false, MultiSelect = false, ShowItemToolTips = true };
    private readonly TextBox _detail = new() { Name = "TB_PokekeepInformeDetalle", Dock = DockStyle.Bottom, Height = 56, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly AccessibleButton _copy = new() { Name = "B_PokekeepInformeCopiar", Text = AppIdioma.T("Copiar", "Copy"), AutoSize = true, MinimumSize = new Size(90, 28) };
    private readonly AccessibleButton _save = new() { Name = "B_PokekeepInformeGuardar", Text = AppIdioma.T("Guardar informe…", "Save report…"), AutoSize = true, MinimumSize = new Size(130, 28) };
    private readonly AccessibleButton _close = new() { Name = "B_PokekeepInformeCerrar", Text = Textos.Cerrar, AutoSize = true, MinimumSize = new Size(90, 28) };
    private BulkReport _report = new(AppIdioma.T("Informe", "Report"), [], false);

    public BulkReportForm()
    {
        Name = "PokekeepBulkReportForm";
        Text = AppIdioma.T("Informe de Pokekeep", "Pokekeep report");
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimumSize = new Size(820, 480);
        Size = new Size(1360, 640);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowOnly, Height = 38, Padding = new Padding(8, 4, 8, 0) };
        top.Controls.Add(new Label { Text = AppIdioma.T("Filtrar por estado:", "Filter by status:"), AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
        top.Controls.Add(_filter);
        top.Controls.Add(_copy);
        top.Controls.Add(_save);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowOnly, Height = 40, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 0) };
        bottom.Controls.Add(_close);
        var detailTitle = new Label { Text = AppIdioma.T("Ver detalle (selecciona una fila)", "Details (select a row)"), Dock = DockStyle.Bottom, Height = 22, Padding = new Padding(8, 4, 0, 0) };
        Controls.Add(_list);
        Controls.Add(detailTitle);
        Controls.Add(_detail);
        Controls.Add(bottom);
        Controls.Add(top);
        Controls.Add(_totals);
        Controls.Add(_title);
        // WinForms acopla del fondo al frente: la lista (Fill) tiene que ir AL FRENTE para repartirse lo que dejan los demás. Hasta la 1.3.2 se traían al frente el detalle y su título, la lista
        // se acoplaba antes que ellos y los dos quedaban encima de sus últimas filas (78 px tapados; lo vio verificarGeometria de KeepQA al probar «Corregir el ID de otra edición»).
        _list.BringToFront();

        _filter.SelectedIndexChanged += (_, _) => Fill();
        _list.SelectedIndexChanged += (_, _) => ShowDetail();
        _copy.Click += (_, _) => CopyReport();
        _save.Click += (_, _) => SaveReport();
        _close.Click += (_, _) => Close();
        Resize += (_, _) => FitColumns();
    }

    public ListView List => _list;

    private bool HasOperationColumns => _report.IsEdit && _report.Rows.Any(r => r.Operations.Count > 0);
    public ComboBox Filter => _filter;
    public string DetailText => _detail.Text;
    public string TotalsText => _totals.Text;
    public Button CopyButton => _copy;
    public Button SaveButton => _save;
    public BulkReport Report => _report;

    public void Present(BulkReport report, Form? owner)
    {
        LoadReport(report);
        if (!Visible)
        {
            if (owner is not null) Show(owner); else Show();
        }
        else
            Activate();
    }

    /// <summary>Rellena el informe sin mostrar la ventana (las capturas sin pantalla y las pruebas la usan).</summary>
    public void LoadReport(BulkReport report)
    {
        _report = report;
        _title.Text = report.Title;
        _totals.Text = string.Join("  ·  ", report.Totals.OrderBy(kv => (int)kv.Key).Select(kv => $"{BulkStatusText.Label(kv.Key)}: {kv.Value}"));
        BuildColumns();
        _filter.Items.Clear();
        _filter.Items.Add(AllStates);
        foreach (var s in report.Totals.Keys.OrderBy(k => (int)k)) _filter.Items.Add($"{BulkStatusText.Label(s)} ({report.Totals[s]})");
        _filter.SelectedIndex = 0;
        Fill();
    }

    private void BuildColumns()
    {
        _list.Columns.Clear();
        _list.Columns.Add(AppIdioma.T("N.º", "No."), 48);
        _list.Columns.Add("Pokémon", 130);
        _list.Columns.Add(AppIdioma.T("Forma", "Form"), 130);
        _list.Columns.Add(AppIdioma.T("Estado", "Status"), 200);
        _list.Columns.Add(_report.IsEdit ? AppIdioma.T("Caja y casilla", "Box and slot") : AppIdioma.T("Casilla", "Slot"), 120);
        if (!_report.IsEdit) _list.Columns.Add(AppIdioma.T("Origen", "Origin"), 160);
        _list.Columns.Add(AppIdioma.T("Nv.", "Lv."), 44);
        _list.Columns.Add(_report.StatWord, 150);
        _list.Columns.Add(AppIdioma.T("Idioma", "Language"), 110);
        // Sin operaciones en ninguna fila (p. ej. «Corregir el ID de otra edición…») las columnas de operaciones salen vacías y empujan «Motivo» fuera de la vista (1.3.2).
        if (HasOperationColumns)
            foreach (var op in OperationOrder.Where(o => o != AdjustOperationNames.Legalize || _report.Rows.Any(r => r.Operations.Any(x => x.Operation == o))))
                _list.Columns.Add(BulkStatusText.Name(op), 66);
        _list.Columns.Add(AppIdioma.T("Motivo", "Reason"), 420);
    }

    private IEnumerable<BulkReportRow> Filtered()
    {
        if (_filter.SelectedIndex <= 0) return _report.Rows;
        var label = (string)_filter.SelectedItem!;
        var status = _report.Totals.Keys.FirstOrDefault(s => label.StartsWith(BulkStatusText.Label(s) + " (", StringComparison.Ordinal));
        return _report.Rows.Where(r => r.Status == status);
    }

    private void Fill()
    {
        _list.BeginUpdate();
        _list.Items.Clear();
        var opColumns = HasOperationColumns ? _list.Columns.Cast<ColumnHeader>().Select(c => c.Text).ToList() : [];
        foreach (var r in Filtered())
        {
            var cells = new List<string> { r.Number.ToString(), r.Pokemon, r.Form ?? string.Empty, BulkStatusText.Label(r.Status), r.Slot ?? string.Empty };
            if (!_report.IsEdit) cells.Add(r.Origin ?? string.Empty);
            cells.Add(r.Level?.ToString() ?? string.Empty);
            cells.Add(r.Ivs ?? string.Empty);
            cells.Add(r.Language ?? string.Empty);
            if (HasOperationColumns)
                foreach (var op in OperationOrder.Where(o => opColumns.Contains(BulkStatusText.Name(o))))
                    cells.Add(r.Operations.FirstOrDefault(x => x.Operation == op) is { } o ? BulkStatusText.Symbol(o.Status) : string.Empty);
            cells.Add(r.Reason ?? string.Empty);
            var item = new ListViewItem([.. cells]) { Tag = r, ToolTipText = ToolTip(r) };
            if (r.Status is BulkStatus.CannotGenerate or BulkStatus.TimedOut or BulkStatus.EngineError or BulkStatus.FailedFinalCheck or BulkStatus.NoRoom or BulkStatus.SlotTaken or BulkStatus.SlotChanged)
                item.ForeColor = Color.FromArgb(0x8B, 0x1A, 0x1A);
            else if (r.Status is BulkStatus.NeedsHome or BulkStatus.OnlyWithHome)
                item.ForeColor = Color.FromArgb(0x7A, 0x4A, 0x00);
            _list.Items.Add(item);
        }
        _list.EndUpdate();
        FitColumns();
        _detail.Text = string.Empty;
    }

    private static string ToolTip(BulkReportRow r)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{r.Pokemon}: {BulkStatusText.Label(r.Status)}");
        if (r.Reason is { Length: > 0 }) sb.AppendLine(r.Reason);
        foreach (var o in r.Operations)
            sb.AppendLine($"{BulkStatusText.Name(o.Operation)} {BulkStatusText.Symbol(o.Status)} {o.Message}{(o.Reason is { Length: > 0 } why ? $" ({why})" : string.Empty)}");
        return sb.ToString().TrimEnd();
    }

    private void ShowDetail()
    {
        if (_list.SelectedItems.Count == 0 || _list.SelectedItems[0].Tag is not BulkReportRow r) { _detail.Text = string.Empty; return; }
        var sb = new StringBuilder();
        sb.AppendLine(ToolTip(r));
        if (r.Details.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(AppIdioma.T("Cambios (antes → después):", "Changes (before → after):"));
            foreach (var d in r.Details) sb.AppendLine("  " + d);
        }
        _detail.Text = sb.ToString().TrimEnd().Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", Environment.NewLine, StringComparison.Ordinal);
    }

    private void FitColumns()
    {
        if (_list.Columns.Count == 0) return;
        var last = _list.Columns.Count - 1;
        var used = 0;
        for (var i = 0; i < last; i++) used += _list.Columns[i].Width;
        _list.Columns[last].Width = Math.Max(260, _list.ClientSize.Width - used - SystemInformation.VerticalScrollBarWidth);
    }

    private void CopyReport()
    {
        try { Clipboard.SetText(_report.ToTextConCabecera(AcercaDe.AcercaDeModelo.VersionEnsamblado())); }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException or System.Threading.ThreadStateException) { /* el portapapeles puede estar ocupado: no es grave */ }
    }

    private void SaveReport()
    {
        using var dialog = new SaveFileDialog { Title = AppIdioma.T("Guardar informe", "Save report"), Filter = AppIdioma.T("Texto (*.txt)|*.txt|Hoja de cálculo (*.csv)|*.csv", "Text (*.txt)|*.txt|Spreadsheet (*.csv)|*.csv"), FileName = AppIdioma.T("informe-pokekeep", "pokekeep-report"), OverwritePrompt = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        var csv = dialog.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
        File.WriteAllText(dialog.FileName, csv ? _report.ToCsv() : _report.ToText(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}
