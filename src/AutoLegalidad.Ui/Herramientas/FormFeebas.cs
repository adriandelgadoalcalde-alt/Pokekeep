// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// I-21 en el escritorio: «Localizador de Feebas». Dice en qué casillas de la Ruta 119 (Rubí, Zafiro, Esmeralda) o del Monte Corona B1F (Diamante, Perla, Platino) se pesca Feebas con la semilla de la partida
/// (<see cref="FeebasEscritorio"/>, que usa el mismo <see cref="LocalizadorFeebas"/> que Android) y las marca en un mapa de la zona. En Sinnoh la semilla cambia cada día: dos botones enseñan los días siguientes.
/// Solo lee la partida.
/// </summary>
public sealed class FormFeebas : FormularioPokekeep
{
    private readonly FeebasEscritorio _modelo;
    private readonly Label _subtitulo = new() { Name = "L_PokekeepFeebasSubtitulo", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _resumen = new() { Name = "L_PokekeepFeebasResumen", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _dia = new() { Name = "L_PokekeepFeebasDia", AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleCenter };
    private readonly Label _notas = new() { Name = "L_PokekeepFeebasNotas", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly MapaCasillasControl _mapa = new() { Dock = DockStyle.Top };
    private readonly ListView _lista = new() { Name = "LV_PokekeepFeebasCasillas", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false, ShowItemToolTips = true };
    private readonly Button _anterior = new() { Name = "B_PokekeepFeebasAnterior", Text = FeebasTextos.DiaAnterior, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Button _siguiente = new() { Name = "B_PokekeepFeebasSiguiente", Text = FeebasTextos.DiaSiguiente, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };

    public FormFeebas(SaveFile sav)
    {
        _modelo = new FeebasEscritorio(sav);
        Name = "PokekeepFeebas";
        Text = FeebasTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(640, 460);
        ClientSize = new Size(800, 560);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.Controls.Add(_subtitulo, 0, 0);
        raiz.SetColumnSpan(_subtitulo, 2);
        raiz.Controls.Add(_resumen, 0, 1);
        raiz.SetColumnSpan(_resumen, 2);

        // Izquierda: el mapa, que crece hacia abajo (con barra de desplazamiento si no cabe).
        var panelMapa = new Panel { Name = "P_PokekeepFeebasMapaPanel", Dock = DockStyle.Fill, AutoScroll = true, BackColor = _mapa.BackColor };
        panelMapa.Controls.Add(_mapa);
        raiz.Controls.Add(panelMapa, 0, 2);

        // Derecha: los días (solo en Sinnoh) y la lista de casillas.
        var derecha = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        derecha.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        derecha.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var dias = new TableLayoutPanel { Name = "TLP_PokekeepFeebasDias", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Visible = _modelo.EsCorona };
        dias.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        dias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        dias.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        dias.Controls.Add(_dia, 0, 0);
        dias.SetColumnSpan(_dia, 3);
        dias.Controls.Add(_anterior, 0, 1);
        dias.Controls.Add(_siguiente, 2, 1);
        AyudasFormulario.AjustarAncho(dias, _dia);
        derecha.Controls.Add(dias, 0, 0);
        derecha.Controls.Add(_lista, 0, 1);
        raiz.Controls.Add(derecha, 1, 2);

        _lista.Columns.Add(FeebasTextos.ColumnaCasilla, 100);
        _lista.Columns.Add(FeebasTextos.ColumnaPosicion, 200);
        AyudasFormulario.RepartirColumnas(_lista, 28, 72);

        var pie = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pie.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var cerrar = new Button { Name = "B_PokekeepFeebasCerrar", Text = FeebasTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        pie.Controls.Add(_notas, 0, 0);
        pie.Controls.Add(cerrar, 1, 0);
        raiz.Controls.Add(pie, 0, 3);
        raiz.SetColumnSpan(pie, 2);
        Controls.Add(raiz);
        CancelButton = cerrar;

        AyudasFormulario.AjustarAncho(raiz, _subtitulo, _resumen);
        pie.SizeChanged += (_, _) => _notas.MaximumSize = new Size(Math.Max(pie.ClientSize.Width - cerrar.Width - 16, 1), 0);
        _anterior.Click += (_, _) => { _modelo.IrAlDia(_modelo.Dias - 1); Poner(); };
        _siguiente.Click += (_, _) => { _modelo.IrAlDia(_modelo.Dias + 1); Poner(); };
        Poner();
    }

    public FeebasEscritorio Modelo => _modelo;
    public MapaCasillasControl Mapa => _mapa;
    public ListView Lista => _lista;
    public Button DiaAnterior => _anterior;
    public Button DiaSiguiente => _siguiente;
    public string TextoResumen => _resumen.Text;
    public string TextoDia => _dia.Text;

    private void Poner()
    {
        _subtitulo.Text = _modelo.Subtitulo;
        _resumen.Text = _modelo.Resumen;
        _dia.Text = _modelo.TextoDia;
        _anterior.Enabled = _modelo.Dias > 0;
        _mapa.Puntos = _modelo.Puntos;
        _lista.BeginUpdate();
        _lista.Items.Clear();
        foreach (var f in _modelo.Filas)
            _lista.Items.Add(new ListViewItem([f.Titulo + (f.Dudosa ? " *" : string.Empty), f.Detalle]) { ToolTipText = f.Accesible });
        _lista.EndUpdate();
        _notas.Text = FeebasTextos.Mitad + " " + FeebasTextos.Norte + " " + FeebasTextos.Validez(_modelo.Zona) + (_modelo.Filas.Any(f => f.Dudosa) ? " * " + FeebasTextos.Dudosa : string.Empty);
    }

    /// <summary>Abre la ventana sobre <paramref name="owner"/>.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        if (sav is null) { MessageBox.Show(owner, FeebasTextos.SinPartida, FeebasTextos.Titulo); return; }
        if (!FeebasEscritorio.Aplica(sav)) { MessageBox.Show(owner, FeebasTextos.SoloJuegos, FeebasTextos.Titulo); return; }
        var f = new FormFeebas(sav);
        if (owner is null) f.Show(); else f.Show(owner);
    }
}
