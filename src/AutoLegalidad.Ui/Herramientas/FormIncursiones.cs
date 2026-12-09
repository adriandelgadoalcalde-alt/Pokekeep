// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// I-08 en el escritorio: «Incursiones variocolor». Al abrirse lee en segundo plano las incursiones activas de la partida de Escarlata o Púrpura (Paldea, Noroteo e Instituto Arándano) y dice cuáles saldrán variocolor
/// y qué Pokémon puede salir en cada una, con la misma lógica que Android (<see cref="BuscadorIncursiones"/>). Solo lee: para cambiar una incursión está el editor de incursiones de la partida.
/// </summary>
public sealed class FormIncursiones : FormularioPokekeep
{
    private readonly SaveFile _sav;
    private readonly GameStrings _textos;
    private readonly Func<SaveFile, GameStrings, CancellationToken, IReadOnlyList<FilaIncursion>> _lector;
    private readonly CancellationTokenSource _cancelar = new();
    private readonly Label _subtitulo = new() { Name = "L_PokekeepIncursionesSubtitulo", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _resumen = new() { Name = "L_PokekeepIncursionesResumen", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly CheckBox _soloVariocolor = new() { Name = "CB_PokekeepIncursionesSoloVariocolor", Text = IncursionesTextos.SoloVariocolor, AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly ListView _lista = new() { Name = "LV_PokekeepIncursiones", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false, ShowItemToolTips = true };
    private readonly Label _detalle = new() { Name = "L_PokekeepIncursionesDetalle", AutoSize = true, Anchor = AnchorStyles.Left };
    private IReadOnlyList<FilaIncursion> _todas = [];
    private IReadOnlyList<FilaIncursion> _visibles = [];

    /// <param name="lector">Quien lee las incursiones (por defecto, <see cref="IncursionesEscritorio.Leer"/>); las pruebas ponen otro.</param>
    public FormIncursiones(SaveFile sav, GameStrings textos, Func<SaveFile, GameStrings, CancellationToken, IReadOnlyList<FilaIncursion>>? lector = null)
    {
        _sav = sav;
        _textos = textos;
        _lector = lector ?? IncursionesEscritorio.Leer;
        Name = "PokekeepIncursiones";
        Text = IncursionesTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(640, 440);
        ClientSize = new Size(820, 560);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var i = 0; i < 2; i++) raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.Controls.Add(_subtitulo, 0, 0);
        raiz.SetColumnSpan(_subtitulo, 2);
        raiz.Controls.Add(_resumen, 0, 1);
        raiz.Controls.Add(_soloVariocolor, 1, 1);
        raiz.Controls.Add(_lista, 0, 2);
        raiz.SetColumnSpan(_lista, 2);
        raiz.Controls.Add(_detalle, 0, 3);
        raiz.SetColumnSpan(_detalle, 2);
        var cerrar = new Button { Name = "B_PokekeepIncursionesCerrar", Text = IncursionesTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Right };
        raiz.Controls.Add(cerrar, 1, 4);
        Controls.Add(raiz);
        CancelButton = cerrar;

        _lista.Columns.Add(IncursionesTextos.ColumnaIncursion, 160);
        _lista.Columns.Add(IncursionesTextos.ColumnaVariocolor, 100);
        _lista.Columns.Add(IncursionesTextos.ColumnaPokemon, 400);
        AyudasFormulario.RepartirColumnas(_lista, 24, 14, 62);
        AyudasFormulario.AjustarAncho(raiz, _subtitulo, _detalle);
        _subtitulo.Text = IncursionesTextos.Subtitulo;
        _resumen.Text = IncursionesTextos.Calculando;
        _soloVariocolor.CheckedChanged += (_, _) => Filtrar();
        _lista.SelectedIndexChanged += (_, _) => MostrarDetalle();
        Shown += (_, _) => _ = LeerEnSegundoPlanoAsync();
        FormClosed += (_, _) => _cancelar.Cancel();
    }

    public ListView Lista => _lista;
    public CheckBox SoloVariocolor => _soloVariocolor;
    public string TextoResumen => _resumen.Text;
    public string TextoDetalle => _detalle.Text;

    private async Task LeerEnSegundoPlanoAsync()
    {
        try
        {
            var filas = await Task.Run(() => _lector(_sav, _textos, _cancelar.Token)).ConfigureAwait(true);
            if (!IsDisposed) Poner(filas);
        }
        catch (OperationCanceledException) { /* se cerró la ventana */ }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or IndexOutOfRangeException)
        {
            if (!IsDisposed) _resumen.Text = ex.Message;
        }
    }

    /// <summary>Pone las incursiones leídas (las llama la lectura; las pruebas, directamente).</summary>
    public void Poner(IReadOnlyList<FilaIncursion> filas)
    {
        _todas = filas;
        Filtrar();
    }

    private void Filtrar()
    {
        _visibles = [.. _todas.Where(f => !_soloVariocolor.Checked || f.Variocolor)];
        _lista.BeginUpdate();
        _lista.Items.Clear();
        foreach (var f in _visibles)
            _lista.Items.Add(new ListViewItem([f.Titulo, f.TextoVariocolor, f.Candidatos.Count > 0 ? string.Join(", ", f.Candidatos) : f.Nota]) { ToolTipText = f.Accesible });
        _lista.EndUpdate();
        _resumen.Text = IncursionesEscritorio.Resumen(_todas) + (_todas.Count > 0 && _visibles.Count == 0 ? " · " + IncursionesTextos.NingunaVariocolor : string.Empty);
        if (_lista.Items.Count > 0) _lista.Items[0].Selected = true; else MostrarDetalle();
    }

    private void MostrarDetalle()
    {
        if (_lista.SelectedIndices.Count == 0) { _detalle.Text = string.Empty; return; }
        var f = _visibles[_lista.SelectedIndices[0]];
        _detalle.Text = f.Detalle + (f.Nota.Length > 0 ? " · " + f.Nota : string.Empty);
    }

    /// <summary>Abre la ventana sobre <paramref name="owner"/>.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        if (sav is null) { MessageBox.Show(owner, IncursionesTextos.SinPartida, IncursionesTextos.Titulo); return; }
        if (!IncursionesEscritorio.Aplica(sav)) { MessageBox.Show(owner, IncursionesTextos.SoloSV, IncursionesTextos.Titulo); return; }
        var f = new FormIncursiones(sav, GameInfo.Strings);
        if (owner is null) f.Show(); else f.Show(owner);   // no modal: la lectura tarda unos segundos
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _cancelar.Dispose();
        base.Dispose(disposing);
    }
}
