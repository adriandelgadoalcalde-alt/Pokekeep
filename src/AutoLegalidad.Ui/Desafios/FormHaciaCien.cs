// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Desafios;
using AutoLegalidad.Desafios.HaciaCien;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Desafios;

/// <summary>
/// «Hacia el 100 %» en el escritorio (pedido de Adrian el 2-dic-2026, 9 generaciones el 3-dic): los mismos objetivos que la pantalla de Android (<see cref="CatalogoCien"/>), en una lista
/// agrupada en «Estrellas de la ficha» (Gen 3-5) y «Resto del 100 %». Cada fila enseña lo que lleva frente a lo que pide el juego, la regla y dónde se edita a mano; «Cumplir» actúa sobre las
/// filas elegidas y «Cumplir todo» sobre todas. Trabaja sobre una copia y la vuelca con «Guardar», como los demás editores de PKHeX (<see cref="SaveFile.CopyChangesFrom"/>).
/// </summary>
public sealed class FormHaciaCien : AutoLegalidad.Ui.Controls.FormularioPokekeep
{
    private readonly SaveFile _origen;
    private readonly SaveFile _sav;
    private readonly bool _es;
    private readonly IReadOnlyList<ObjetivoCien> _objetivos;
    private readonly ListView _lista;
    private readonly Label _resumen;
    private readonly Label _estado;
    private readonly Button _cumplir;
    private readonly Button _cumplirTodo;

    public static bool Aplica(SaveFile sav) => CatalogoCien.Para(sav).Count > 0;

    public FormHaciaCien(SaveFile origen, bool espanol)
    {
        _origen = origen;
        _sav = origen.Clone();
        _es = espanol;
        _objetivos = CatalogoCien.Para(_sav);
        Name = "FormPokekeepHaciaCien";
        Text = TextosDesafiosUi.HaciaCien(_es);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(700, 460);
        ClientSize = new Size(960, 600);

        _resumen = new Label { Name = "L_Resumen", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 8, 8, 4), MaximumSize = new Size(4000, 0) };
        _lista = new ListView
        {
            Name = "LV_Objetivos",
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            HideSelection = false,
            MultiSelect = true,
            ShowItemToolTips = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
        };
        _lista.Columns.Add(TextosDesafiosUi.CienObjetivo(_es));
        _lista.Columns.Add(TextosDesafiosUi.CienEstado(_es));
        _lista.Columns.Add(TextosDesafiosUi.CienRegla(_es));
        _lista.Columns.Add(TextosDesafiosUi.CienDonde(_es));
        _lista.SelectedIndexChanged += (_, _) => ActualizarBotones();

        _cumplir = new Button { Name = "B_Cumplir", Text = TextosDesafiosUi.CienCumplir(_es), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(90, 0) };
        _cumplirTodo = new Button { Name = "B_CumplirTodo", Text = TextosDesafiosUi.CienCumplirTodo(_es), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(90, 0) };
        _cumplir.Click += (_, _) => Cumplir(_lista.SelectedItems.Cast<ListViewItem>().Select(i => (ObjetivoCien)i.Tag!).ToList());
        _cumplirTodo.Click += (_, _) => Cumplir(_objetivos);

        var guardar = new Button { Name = "B_Save", Text = TextosDesafiosUi.Guardar(_es), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(90, 0) };
        var cancelar = new Button { Name = "B_Cancel", Text = TextosDesafiosUi.Cancelar(_es), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(90, 0), DialogResult = DialogResult.Cancel };
        guardar.Click += (_, _) =>
        {
            _origen.CopyChangesFrom(_sav);
            DialogResult = DialogResult.OK;
            Close();
        };
        cancelar.Click += (_, _) => Close();
        AcceptButton = guardar;
        CancelButton = cancelar;

        _estado = new Label { Name = "L_Estado", Dock = DockStyle.Bottom, AutoSize = false, Height = 26, Padding = new Padding(8, 4, 8, 0), Text = TextosDesafiosUi.CienAyuda(_es) };   // la altura la ajusta la base (FormularioPokekeep) a las líneas que pida el texto
        var acciones = new FlowLayoutPanel { Name = "FLP_CienAcciones", Dock = DockStyle.Left, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        acciones.Controls.AddRange([_cumplir, _cumplirTodo]);
        var cierre = new FlowLayoutPanel { Name = "FLP_CienPie", Dock = DockStyle.Right, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        cierre.Controls.AddRange([cancelar, guardar]);
        var pie = new Panel { Name = "P_CienPie", Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(6) };
        pie.Controls.Add(acciones);
        pie.Controls.Add(cierre);

        Controls.Add(_lista);
        Controls.Add(_resumen);
        Controls.Add(_estado);
        Controls.Add(pie);
        Rellenar();
        Resize += (_, _) => AjustarColumnas();
    }

    public ListView Lista => _lista;

    /// <summary>Elige en la lista el objetivo con esa clave (lo usa «¿Dónde se edita…?» para llevar a la fila que mide lo buscado). Devuelve false si no está.</summary>
    public bool Seleccionar(string clave)
    {
        var item = _lista.Items.Cast<ListViewItem>().FirstOrDefault(i => i.Tag is ObjetivoCien o && o.Clave == clave);
        if (item is null) return false;
        _lista.SelectedItems.Clear();
        item.Selected = true;
        item.Focused = true;
        item.EnsureVisible();
        return true;
    }
    public SaveFile Copia => _sav;

    private void Rellenar()
    {
        _lista.BeginUpdate();
        _lista.Items.Clear();
        _lista.Groups.Clear();
        var estrellas = new ListViewGroup("estrellas", TextosDesafiosUi.CienEstrellas(_es));
        var resto = new ListViewGroup("resto", TextosDesafiosUi.CienResto(_es));
        _lista.Groups.Add(estrellas);
        _lista.Groups.Add(resto);
        foreach (var o in _objetivos)
        {
            var m = o.Medir(_sav);
            var regla = o.Regla.Para(_es);
            var item = new ListViewItem(o.Nombre.Para(_es), o.Nivel == NivelCien.Estrella ? estrellas : resto) { Tag = o, ToolTipText = regla };
            item.SubItems.Add($"{m.Texto} · {(m.Cumplido ? TextosDesafiosUi.CienCumplido(_es) : TextosDesafiosUi.CienFalta(_es))}");
            item.SubItems.Add(regla);
            item.SubItems.Add(o.DondeEditar.Para(_es));
            if (m.Cumplido)
                item.ForeColor = SystemColors.GrayText;
            _lista.Items.Add(item);
        }
        _lista.EndUpdate();
        AjustarColumnas();
        var cumplidos = _objetivos.Count(o => o.Medir(_sav).Cumplido);
        _resumen.Text = TextosDesafiosUi.CienResumen(_es, cumplidos, _objetivos.Count);
        ActualizarBotones();
    }

    /// <summary>Las tres primeras columnas a su contenido; la regla se queda con lo que sobra (con un mínimo), y lo que no quepa se lee en el aviso de la fila.</summary>
    private void AjustarColumnas()
    {
        if (_lista.Columns.Count < 4 || !IsHandleCreated && !_lista.IsHandleCreated)
            return;
        foreach (var i in new[] { 0, 1, 3 })
        {
            _lista.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
            var cabecera = TextRenderer.MeasureText(_lista.Columns[i].Text, _lista.Font).Width + 24;
            _lista.Columns[i].Width = Math.Max(_lista.Columns[i].Width, cabecera);
        }
        var libre = _lista.ClientSize.Width - _lista.Columns[0].Width - _lista.Columns[1].Width - _lista.Columns[3].Width - 4;
        _lista.Columns[2].Width = Math.Max(libre, 220);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AjustarColumnas();
    }

    private void ActualizarBotones()
    {
        var elegidos = _lista.SelectedItems.Cast<ListViewItem>().Select(i => (ObjetivoCien)i.Tag!).ToList();
        _cumplir.Enabled = elegidos.Any(o => o.SePuedeCumplir && !o.Medir(_sav).Cumplido);
        _cumplirTodo.Enabled = _objetivos.Any(o => o.SePuedeCumplir && !o.Medir(_sav).Cumplido);
    }

    /// <summary>Cumple los objetivos dados que se pueden cumplir y aún no lo están, y cuenta el resultado en la línea de estado.</summary>
    public void Cumplir(IReadOnlyList<ObjetivoCien> objetivos)
    {
        var hechos = new List<string>();
        var soloEnSuEditor = 0;
        foreach (var o in objetivos)
        {
            if (o.Medir(_sav).Cumplido)
                continue;
            if (!o.SePuedeCumplir)
            {
                soloEnSuEditor++;
                continue;
            }
            o.Cumplir(_sav);
            hechos.Add(o.Nombre.Para(_es));
        }
        Rellenar();
        _estado.Text = TextosDesafiosUi.CienHecho(_es, hechos, soloEnSuEditor);
    }
}
