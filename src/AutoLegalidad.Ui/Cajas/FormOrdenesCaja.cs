// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Cajas;

/// <summary>
/// I-14 en el escritorio: crear y borrar los órdenes propios de caja (hasta tres criterios seguidos, cada uno con «al revés»). Aplicarlos se hace desde el menú de caja, «Tus órdenes».
/// La lista es la misma de Android (<see cref="OrdenesCajaAlmacen"/>); los criterios son las ordenaciones que esta partida admite, con los nombres del menú de caja de PKHeX.
/// </summary>
public sealed class FormOrdenesCaja : FormularioPokekeep
{
    private readonly OrdenesCajaAlmacen _almacen;
    private readonly Func<BoxManipType, string> _titulo;
    private readonly IReadOnlyList<BoxManipType> _tipos;
    private readonly ListBox _lista = new() { Name = "LB_PokekeepOrdenes", IntegralHeight = false, Dock = DockStyle.Fill };
    private readonly ComboBox[] _combos = new ComboBox[OrdenesCajaAlmacen.MaxCriterios];
    private readonly CheckBox[] _reves = new CheckBox[OrdenesCajaAlmacen.MaxCriterios];
    private readonly Label _estado = new() { Name = "L_PokekeepOrdenesEstado", AutoSize = true, MaximumSize = new Size(520, 0) };
    private readonly Button _guardar = new() { Name = "B_PokekeepOrdenesGuardar", Text = OrdenesCajaTextos.Guardar, AutoSize = true };
    private readonly Button _borrar = new() { Name = "B_PokekeepOrdenesBorrar", Text = OrdenesCajaTextos.Borrar, AutoSize = true };
    private readonly Button _cerrar = new() { Name = "B_PokekeepOrdenesCerrar", Text = OrdenesCajaTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK };

    /// <param name="almacen">La lista del usuario (<see cref="OrdenesCajaEscritorio.Almacen"/>).</param>
    /// <param name="sav">La partida abierta: de ella salen los criterios posibles.</param>
    /// <param name="titulo">El nombre en pantalla de cada ordenación (el texto de su entrada en el menú de caja).</param>
    public FormOrdenesCaja(OrdenesCajaAlmacen almacen, SaveFile sav, Func<BoxManipType, string> titulo)
    {
        _almacen = almacen;
        _titulo = titulo;
        // Un criterio ya elegido no se repite con su pareja «inversa» del menú ni vale el aleatorio: desordenaría lo que deciden los demás.
        _tipos = [.. OrdenCajaPropio.CriteriosPosibles(sav).Select(m => m.Type).Where(t => t != BoxManipType.SortRandom)];

        Name = "PokekeepOrdenesCaja";
        Text = OrdenesCajaTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        AcceptButton = _cerrar;
        CancelButton = _cerrar;

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Padding = new Padding(12) };
        raiz.Controls.Add(new Label { Text = OrdenesCajaTextos.Guardados, AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
        _lista.Height = 110;
        _lista.Width = 520;
        raiz.Controls.Add(_lista);
        raiz.Controls.Add(_borrar);
        raiz.Controls.Add(new Label { Text = OrdenesCajaTextos.Crear, AutoSize = true, Font = new Font(Font, FontStyle.Bold), Margin = new Padding(3, 14, 3, 0) });
        raiz.Controls.Add(new Label { Text = OrdenesCajaTextos.PrimeroManda, AutoSize = true, MaximumSize = new Size(520, 0) });

        var criterios = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 3 };
        for (var i = 0; i < _combos.Length; i++)
        {
            _combos[i] = new ComboBox { Name = $"CB_PokekeepOrdenesCriterio{i + 1}", DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
            _combos[i].Items.Add(OrdenesCajaTextos.Ninguno);
            foreach (var t in _tipos) _combos[i].Items.Add(_titulo(t));
            _combos[i].SelectedIndex = 0;
            _reves[i] = new CheckBox { Name = $"CK_PokekeepOrdenesReves{i + 1}", Text = OrdenesCajaTextos.AlRevesCasilla, AutoSize = true };
            criterios.Controls.Add(new Label { Text = OrdenesCajaTextos.Criterio(i + 1, _combos.Length), AutoSize = true, Anchor = AnchorStyles.Left });
            criterios.Controls.Add(_combos[i]);
            criterios.Controls.Add(_reves[i]);
        }
        raiz.Controls.Add(criterios);
        raiz.Controls.Add(_guardar);
        raiz.Controls.Add(_estado);
        raiz.Controls.Add(_cerrar);
        Controls.Add(raiz);

        _guardar.Click += (_, _) => Guardar();
        _borrar.Click += (_, _) => Borrar();
        Refrescar();
    }

    public ListBox Lista => _lista;
    public ComboBox[] Criterios => _combos;
    public CheckBox[] Reves => _reves;
    public Button BotonGuardar => _guardar;
    public Button BotonBorrar => _borrar;
    public string TextoEstado => _estado.Text;

    private void Refrescar()
    {
        _lista.Items.Clear();
        foreach (var o in _almacen.Lista) _lista.Items.Add(OrdenesCajaEscritorio.Nombre(o.Criterios, _titulo));
        if (_lista.Items.Count == 0) _lista.Items.Add(OrdenesCajaTextos.SinOrdenes);
    }

    /// <summary>Los criterios que se han elegido, sin los huecos «(ninguno)».</summary>
    public IReadOnlyList<CriterioOrden> Elegidos()
    {
        var r = new List<CriterioOrden>();
        for (var i = 0; i < _combos.Length; i++)
            if (_combos[i].SelectedIndex > 0) r.Add(new CriterioOrden(_tipos[_combos[i].SelectedIndex - 1], _reves[i].Checked));
        return r;
    }

    private void Guardar()
    {
        var elegidos = Elegidos();
        var orden = new OrdenGuardado(OrdenesCajaEscritorio.Nombre(elegidos, _titulo), elegidos);
        var r = _almacen.Guardar(orden);
        _estado.Text = r.Correcto ? OrdenesCajaTextos.Guardado(_almacen.Lista[^1].Nombre) : OrdenesCajaTextos.Motivo(r);
        Refrescar();
    }

    private void Borrar()
    {
        if (_lista.SelectedIndex < 0 || _lista.SelectedIndex >= _almacen.Lista.Count) return;
        var nombre = _almacen.Lista[_lista.SelectedIndex].Nombre;
        var r = _almacen.Borrar(nombre);
        _estado.Text = r.Correcto ? OrdenesCajaTextos.Borrado(nombre) : OrdenesCajaTextos.Motivo(r);
        Refrescar();
    }
}
