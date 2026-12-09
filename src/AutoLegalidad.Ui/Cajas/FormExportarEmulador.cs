// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Cajas;

/// <summary>
/// I-19 en el escritorio: «Exportar para otro emulador». Se elige el formato (.sav sin cabecera ni pie, o .srm de RetroArch), después dónde guardarlo. Nunca toca la partida abierta.
/// La escritura y la comprobación están en <see cref="ExportarEmulador"/>.
/// </summary>
public sealed class FormExportarEmulador : FormularioPokekeep
{
    private readonly SaveFile _sav;
    private readonly RadioButton _sav_ = new() { Name = "RB_PokekeepExportarSav", Text = ExportarEmuladorTextos.Sav, AutoSize = true, Checked = true };
    private readonly RadioButton _srm = new() { Name = "RB_PokekeepExportarSrm", Text = ExportarEmuladorTextos.Srm, AutoSize = true };
    private readonly Label _estado = new() { Name = "L_PokekeepExportarEstado", AutoSize = true, MaximumSize = new Size(480, 0) };
    private readonly Button _exportar = new() { Name = "B_PokekeepExportarExportar", Text = ExportarEmuladorTextos.Exportar, AutoSize = true };
    private readonly Button _cancelar = new() { Name = "B_PokekeepExportarCancelar", Text = ExportarEmuladorTextos.Cancelar, AutoSize = true, DialogResult = DialogResult.Cancel };

    /// <summary>Quien pide la ruta de destino (el cuadro de guardar; las pruebas ponen una ruta fija). Recibe el nombre propuesto y el filtro; devuelve null si se cancela.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Func<string, string, string?> PedirDestino { get; set; }

    public FormExportarEmulador(SaveFile sav)
    {
        _sav = sav;
        PedirDestino = (nombre, filtro) =>
        {
            using var dlg = new SaveFileDialog { FileName = nombre, Filter = filtro, OverwritePrompt = true, Title = ExportarEmuladorTextos.Titulo };
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
        };
        Name = "PokekeepExportarEmulador";
        Text = ExportarEmuladorTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        AcceptButton = _exportar;
        CancelButton = _cancelar;

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Padding = new Padding(12) };
        raiz.Controls.Add(new Label { Text = ExportarEmuladorTextos.Introduccion, AutoSize = true, MaximumSize = new Size(480, 0) });
        raiz.Controls.Add(_sav_);
        raiz.Controls.Add(new Label { Text = ExportarEmuladorTextos.SavAyuda, AutoSize = true, MaximumSize = new Size(460, 0), Margin = new Padding(22, 0, 3, 3) });
        raiz.Controls.Add(_srm);
        raiz.Controls.Add(new Label { Text = ExportarEmuladorTextos.SrmAyuda, AutoSize = true, MaximumSize = new Size(460, 0), Margin = new Padding(22, 0, 3, 3) });
        var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        botones.Controls.Add(_cancelar);
        botones.Controls.Add(_exportar);
        raiz.Controls.Add(_estado);
        raiz.Controls.Add(botones);
        Controls.Add(raiz);

        _estado.Visible = false;   // el aviso solo ocupa sitio cuando hay algo que decir
        _estado.TextChanged += (_, _) => _estado.Visible = _estado.Text.Length > 0;
        _exportar.Click += (_, _) => Exportar();
    }

    public RadioButton OpcionSav => _sav_;
    public RadioButton OpcionSrm => _srm;
    public Button BotonExportar => _exportar;
    public string TextoEstado => _estado.Text;
    public ResultadoExportarEmulador? Ultimo { get; private set; }

    private void Exportar()
    {
        var formato = _srm.Checked ? FormatoExportacion.RetroArch : FormatoExportacion.SavLimpio;
        var destino = PedirDestino(ExportarEmulador.NombrePropuesto(_sav, formato), formato == FormatoExportacion.RetroArch ? ExportarEmuladorTextos.FiltroSrm : ExportarEmuladorTextos.FiltroSav);
        if (destino is null) return;
        Ultimo = ExportarEmulador.Exportar(_sav, formato, destino);
        _estado.Text = Ultimo.Mensaje;
    }

    /// <summary>Abre el formulario sobre <paramref name="owner"/>; con una partida a la que no aplica, solo el aviso.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        if (sav is null) { MessageBox.Show(owner, ExportarEmuladorTextos.SinPartida, ExportarEmuladorTextos.Titulo); return; }
        if (!ExportarEmulador.Aplica(sav)) { MessageBox.Show(owner, ExportarEmuladorTextos.NoAplica, ExportarEmuladorTextos.Titulo); return; }
        using var f = new FormExportarEmulador(sav);
        if (owner is null) f.ShowDialog(); else f.ShowDialog(owner);
    }
}
