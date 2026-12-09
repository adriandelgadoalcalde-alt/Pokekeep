// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Cajas;

/// <summary>
/// I-04 en el escritorio: «Pokémon por lugar». Al abrirse lee en segundo plano los encuentros del juego de la partida (con aviso de avance); a la izquierda, los lugares (filtrables por su nombre o por el de un
/// Pokémon, sin tildes ni mayúsculas); a la derecha, los Pokémon del lugar elegido con cómo se consiguen y a qué nivel. Solo lee: no toca la partida.
/// </summary>
public sealed class FormPorLugar : FormularioPokekeep
{
    private readonly SaveFile _sav;
    private readonly GameStrings _textos;
    private readonly Func<SaveFile, GameStrings, CancellationToken, Action<int, int>, IReadOnlyList<DatosLugar>> _cargador;
    private readonly CancellationTokenSource _cancelar = new();
    private readonly TextBox _filtro = new() { Name = "TB_PokekeepLugarBuscar", Dock = DockStyle.Fill };
    private readonly ListBox _lugares = new() { Name = "LB_PokekeepLugares", Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly ListView _pokemon = new() { Name = "LV_PokekeepLugarPokemon", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, HideSelection = false, MultiSelect = false };
    private readonly Label _estado = new() { Name = "L_PokekeepLugarEstado", Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
    private IReadOnlyList<DatosLugar> _todos = [];
    private IReadOnlyList<DatosLugar> _visibles = [];

    /// <param name="cargador">Quien lee y agrupa los encuentros (por defecto, <see cref="PorLugarEscritorio.Cargar"/>); las pruebas ponen otro.</param>
    public FormPorLugar(SaveFile sav, GameStrings textos, Func<SaveFile, GameStrings, CancellationToken, Action<int, int>, IReadOnlyList<DatosLugar>>? cargador = null)
    {
        _sav = sav;
        _textos = textos;
        _cargador = cargador ?? ((s, t, c, a) => PorLugarEscritorio.Cargar(s, t, c, a));
        Name = "PokekeepPorLugar";
        Text = PorLugarTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(640, 420);
        ClientSize = new Size(820, 540);

        var cabecera = new Label { Name = "L_PokekeepLugarSubtitulo", Text = PorLugarTextos.Subtitulo(sav.Version.ToString()), Anchor = AnchorStyles.Left, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft };   // E-01: crece con las líneas que pida su texto (su ancho máximo sigue al de la ventana)
        var buscar = new Label { Text = PorLugarTextos.Buscar, AutoSize = true, Anchor = AnchorStyles.Left };
        new ToolTip().SetToolTip(_filtro, PorLugarTextos.BuscarAyuda);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.Controls.Add(cabecera, 0, 0);
        raiz.SetColumnSpan(cabecera, 3);
        raiz.SizeChanged += (_, _) => cabecera.MaximumSize = new Size(Math.Max(raiz.ClientSize.Width - raiz.Padding.Horizontal - 4, 1), 0);
        raiz.Controls.Add(buscar, 0, 1);
        raiz.Controls.Add(_filtro, 1, 1);
        raiz.SetColumnSpan(_filtro, 2);

        var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        contenido.Controls.Add(_lugares, 0, 0);
        contenido.Controls.Add(_pokemon, 1, 0);
        raiz.Controls.Add(contenido, 0, 2);
        raiz.SetColumnSpan(contenido, 3);

        raiz.Controls.Add(_estado, 0, 3);
        raiz.SetColumnSpan(_estado, 2);
        var cerrar = new Button { Name = "B_PokekeepLugarCerrar", Text = PorLugarTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK };
        raiz.Controls.Add(cerrar, 2, 3);
        Controls.Add(raiz);
        CancelButton = cerrar;

        _pokemon.Columns.Add(PorLugarTextos.ColumnaPokemon, LogicalToDeviceUnits(190));
        _pokemon.Columns.Add(PorLugarTextos.ColumnaComo, LogicalToDeviceUnits(170));
        _pokemon.Columns.Add(PorLugarTextos.ColumnaNivel, LogicalToDeviceUnits(80));
        // E-01: las tres columnas reparten el ancho de la lista (con anchos fijos, «Nivel» quedaba cortada en el tamaño mínimo y a 125 y 150 %).
        _pokemon.Resize += (_, _) =>
        {
            var ancho = _pokemon.ClientSize.Width;
            if (ancho < 120 || _pokemon.Columns.Count < 3) return;
            _pokemon.Columns[0].Width = ancho * 36 / 100;
            _pokemon.Columns[1].Width = ancho * 40 / 100;
            _pokemon.Columns[2].Width = ancho - _pokemon.Columns[0].Width - _pokemon.Columns[1].Width - 2;
        };
        _estado.Text = PorLugarTextos.Cargando;

        _filtro.TextChanged += (_, _) => Filtrar();
        _lugares.SelectedIndexChanged += (_, _) => MostrarLugar();
        Shown += (_, _) => _ = CargarEnSegundoPlanoAsync();
        FormClosed += (_, _) => _cancelar.Cancel();
    }

    public ListBox Lugares => _lugares;
    public ListView Pokemon => _pokemon;
    public TextBox Filtro => _filtro;
    public string TextoEstado => _estado.Text;

    private async Task CargarEnSegundoPlanoAsync()
    {
        try
        {
            var lugares = await Task.Run(() => _cargador(_sav, _textos, _cancelar.Token, (n, total) => { if (IsHandleCreated && !IsDisposed) BeginInvoke(() => _estado.Text = PorLugarTextos.CargandoAvance(n, total)); })).ConfigureAwait(true);
            if (!IsDisposed) Poner(lugares);
        }
        catch (OperationCanceledException) { /* se cerró la ventana */ }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or IndexOutOfRangeException)
        {
            if (!IsDisposed) _estado.Text = PorLugarTextos.Error(ex.Message);
        }
    }

    /// <summary>Pone los lugares leídos (los llama la carga; las pruebas, directamente).</summary>
    public void Poner(IReadOnlyList<DatosLugar> lugares)
    {
        _todos = lugares;
        Filtrar();
    }

    private void Filtrar()
    {
        _visibles = [.. _todos.Where(l => PorLugarModelo.Coincide(l, _filtro.Text))];
        _lugares.BeginUpdate();
        _lugares.Items.Clear();
        foreach (var l in _visibles) _lugares.Items.Add($"{l.Nombre}  ({PorLugarTextos.Especies(l.Especies)})");
        _lugares.EndUpdate();
        _estado.Text = _visibles.Count == 0 ? PorLugarTextos.Ninguno : PorLugarTextos.Lugares(_visibles.Count);
        if (_lugares.Items.Count > 0) _lugares.SelectedIndex = 0; else MostrarLugar();
    }

    private void MostrarLugar()
    {
        _pokemon.BeginUpdate();
        _pokemon.Items.Clear();
        if (_lugares.SelectedIndex >= 0 && _lugares.SelectedIndex < _visibles.Count)
            foreach (var p in _visibles[_lugares.SelectedIndex].Pokemon)
                _pokemon.Items.Add(new ListViewItem([p.Nombre, p.Tipo, PorLugarTextos.Niveles(p.NivelMin, p.NivelMax)]));
        _pokemon.EndUpdate();
    }

    /// <summary>Abre la ventana sobre <paramref name="owner"/>.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        if (sav is null) { MessageBox.Show(owner, PorLugarTextos.SinPartida, PorLugarTextos.Titulo); return; }
        var f = new FormPorLugar(sav, GameInfo.Strings);
        if (owner is null) f.Show(); else f.Show(owner);   // no modal: la lectura tarda unos segundos y la partida no se toca
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _cancelar.Dispose();
        base.Dispose(disposing);
    }
}
