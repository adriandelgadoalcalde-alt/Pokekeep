// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Desafios.HaciaCien;
using AutoLegalidad.Ui.Controls;
using AutoLegalidad.Ui.Desafios;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// «¿Dónde se edita…?» en el escritorio (1.3.0 en Android, 1.4.0 aquí): se escribe una cosa del juego («dinero», «medalla», «estrellas», el nombre de un objeto o de un desafío) y la ventana la lleva al formulario donde
/// se cambia, ya abierto. El índice se construye sobre lo que la partida abierta ofrece de verdad (<see cref="DondeSeEditaEscritorio"/>): lo que no aplica a este juego no sale.
/// </summary>
public sealed class FormDondeSeEdita : FormularioPokekeep
{
    private readonly IReadOnlyList<EntradaDonde> _indice;
    private readonly TextBox _buscar = new() { Name = "TB_PokekeepDondeBuscar", Dock = DockStyle.Fill, PlaceholderText = DondeSeEditaTextos.Marcador };
    private readonly ListView _lista = new() { Name = "LV_PokekeepDondeResultados", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false, ShowItemToolTips = true };
    private readonly Button _abrir = new() { Name = "B_PokekeepDondeAbrir", Text = DondeSeEditaTextos.Ir, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Label _estado = new() { Name = "L_PokekeepDondeEstado", AutoSize = true, Anchor = AnchorStyles.Left };
    private IReadOnlyList<EntradaDonde> _visibles = [];

    public FormDondeSeEdita(IReadOnlyList<EntradaDonde> indice)
    {
        _indice = indice;
        Name = "PokekeepDondeSeEdita";
        Text = DondeSeEditaTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(560, 400);
        ClientSize = new Size(700, 480);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var ayuda = new Label { Text = DondeSeEditaTextos.MenuAyuda, AutoSize = true, Anchor = AnchorStyles.Left };
        raiz.Controls.Add(ayuda, 0, 0);
        raiz.SetColumnSpan(ayuda, 3);
        raiz.Controls.Add(new Label { Text = DondeSeEditaTextos.Buscar, AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        raiz.Controls.Add(_buscar, 1, 1);
        raiz.Controls.Add(_abrir, 2, 1);
        raiz.Controls.Add(_lista, 0, 2);
        raiz.SetColumnSpan(_lista, 3);
        raiz.Controls.Add(_estado, 0, 3);
        raiz.SetColumnSpan(_estado, 2);
        var cerrar = new Button { Name = "B_PokekeepDondeCerrar", Text = DondeSeEditaTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.Cancel, Anchor = AnchorStyles.Right };
        raiz.Controls.Add(cerrar, 2, 3);
        Controls.Add(raiz);
        CancelButton = cerrar;
        AcceptButton = _abrir;

        _lista.Columns.Add(DondeSeEditaTextos.ColumnaQue, 260);
        _lista.Columns.Add(DondeSeEditaTextos.ColumnaDonde, 380);
        AyudasFormulario.RepartirColumnas(_lista, 40, 60);
        AyudasFormulario.AjustarAncho(raiz, ayuda);
        _buscar.TextChanged += (_, _) => Filtrar();
        _lista.SelectedIndexChanged += (_, _) => _abrir.Enabled = _lista.SelectedIndices.Count > 0;
        _lista.DoubleClick += (_, _) => Abrir();
        _abrir.Click += (_, _) => Abrir();
        Filtrar();
    }

    public TextBox Buscar => _buscar;
    public ListView Lista => _lista;
    public Button AbrirBoton => _abrir;
    public string TextoEstado => _estado.Text;

    /// <summary>Las entradas que se ven ahora, en el orden de la lista.</summary>
    public IReadOnlyList<EntradaDonde> Visibles => _visibles;

    private void Filtrar()
    {
        _visibles = DondeSeEditaEscritorio.Buscar(_indice, _buscar.Text);
        _lista.BeginUpdate();
        _lista.Items.Clear();
        foreach (var e in _visibles) _lista.Items.Add(new ListViewItem([e.Titulo, e.Detalle]) { ToolTipText = e.Detalle });
        _lista.EndUpdate();
        _estado.Text = _visibles.Count == 0 ? DondeSeEditaTextos.SinResultados : DondeSeEditaTextos.Resultados(_visibles.Count);
        if (_lista.Items.Count > 0) _lista.Items[0].Selected = true;
        _abrir.Enabled = _lista.SelectedIndices.Count > 0;
    }

    /// <summary>Lo que se hace al pulsar «Abrir», doble clic o Intro: cierra esta ventana y abre el destino de la entrada elegida, para que quede encima de la ventana principal. Devuelve la entrada, o null si no hay ninguna.</summary>
    public EntradaDonde? Abrir()
    {
        if (_lista.SelectedIndices.Count == 0) return null;
        var entrada = _visibles[_lista.SelectedIndices[0]];
        Close();
        entrada.Ir();
        return entrada;
    }

    /// <summary>
    /// Abre la ventana sobre <paramref name="owner"/>: el índice se hace con la partida, los botones del editor de la partida, las entradas de los menús de PKHeX y las herramientas de Pokekeep.
    /// </summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav, IEnumerable<Button> botonesEditor, IEnumerable<ToolStripMenuItem> menus)
    {
        if (sav is null) { MessageBox.Show(owner, DondeSeEditaTextos.SinPartida, DondeSeEditaTextos.Titulo); return; }
        var f = new FormDondeSeEdita(Indice(owner, sav, botonesEditor, menus));
        if (owner is null) f.Show(); else f.Show(owner);
    }

    /// <summary>El índice del escritorio: «Hacia el 100 %», los botones del editor, las herramientas de Pokekeep y las entradas de menú de PKHeX.</summary>
    public static IReadOnlyList<EntradaDonde> Indice(IWin32Window? owner, SaveFile sav, IEnumerable<Button> botonesEditor, IEnumerable<ToolStripMenuItem> menus)
    {
        var destinos = HerramientasEscritorio.DeBotones(botonesEditor)
            .Concat(HerramientasEscritorio.Destinos(sav, owner))
            .Concat(HerramientasEscritorio.DeMenus(menus, DondeSeEditaTextos.RutaHerramientas));
        return DondeSeEditaEscritorio.Indice(sav, destinos, (_, objetivo) => AbrirCien(owner, sav, objetivo));
    }

    /// <summary>Abre «Hacia el 100 %» con la fila del objetivo elegida.</summary>
    private static void AbrirCien(IWin32Window? owner, SaveFile sav, ObjetivoCien objetivo)
    {
        if (!FormHaciaCien.Aplica(sav)) return;
        using var f = new FormHaciaCien(sav, !AppIdioma.Ingles);
        f.Shown += (_, _) => f.Seleccionar(objetivo.Clave);
        if (owner is null) f.ShowDialog(); else f.ShowDialog(owner);
    }
}
