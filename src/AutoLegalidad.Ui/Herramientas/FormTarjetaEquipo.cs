// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.ComponentModel;
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// La «Tarjeta del equipo» en el escritorio (1.3.3 en Android, 1.4.0 aquí): una imagen del equipo de la partida (sprite, nombre, nivel, tipos y objeto de cada Pokémon) para compartir. Se ve aquí mismo y se guarda como
/// PNG (1080 píxeles de ancho, como en el móvil) o se copia al portapapeles. Los datos son los de Android (<see cref="TarjetaEquipo"/>) y el dibujo es de GDI+ (<see cref="ImagenTarjetaEquipo"/>). No toca la partida.
/// </summary>
public sealed class FormTarjetaEquipo : FormularioPokekeep
{
    private readonly TarjetaEquipo _tarjeta;
    private readonly PictureBox _imagen = new() { Name = "PB_PokekeepTarjeta", SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill, BackColor = Color.FromArgb(0x1F, 0x1D, 0x18) };
    private readonly Button _guardar = new() { Name = "B_PokekeepTarjetaGuardar", Text = TarjetaTextos.GuardarPng, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Button _copiar = new() { Name = "B_PokekeepTarjetaCopiar", Text = TarjetaTextos.CopiarImagen, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Label _estado = new() { Name = "L_PokekeepTarjetaEstado", AutoSize = true, Anchor = AnchorStyles.Left };
    private Bitmap? _vista;

    /// <summary>Quien pide la ruta de destino (el cuadro de guardar; las pruebas ponen una ruta fija). Recibe el nombre propuesto y el filtro; devuelve null si se cancela.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<string, string, string?> PedirDestino { get; set; }

    public FormTarjetaEquipo(TarjetaEquipo tarjeta)
    {
        _tarjeta = tarjeta;
        PedirDestino = (nombre, filtro) =>
        {
            using var dlg = new SaveFileDialog { FileName = nombre, Filter = filtro, OverwritePrompt = true, Title = TarjetaTextos.VentanaTitulo };
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
        };
        Name = "PokekeepTarjetaEquipo";
        Text = TarjetaTextos.VentanaTitulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(600, 460);
        ClientSize = new Size(640, 700);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.Controls.Add(_imagen, 0, 0);
        raiz.SetColumnSpan(_imagen, 4);
        raiz.Controls.Add(_guardar, 0, 1);
        raiz.Controls.Add(_copiar, 1, 1);
        var cerrar = new Button { Name = "B_PokekeepTarjetaCerrar", Text = TarjetaTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Right };
        raiz.Controls.Add(cerrar, 3, 1);
        raiz.Controls.Add(_estado, 0, 2);
        raiz.SetColumnSpan(_estado, 4);
        Controls.Add(raiz);
        CancelButton = cerrar;
        AyudasFormulario.AjustarAncho(raiz, _estado);

        _vista = ImagenTarjetaEquipo.Imagen(tarjeta);
        _imagen.Image = _vista;
        _guardar.Click += (_, _) => GuardarPng();
        _copiar.Click += (_, _) => Copiar();
    }

    public TarjetaEquipo Tarjeta => _tarjeta;
    public PictureBox Imagen => _imagen;
    public Button Guardar => _guardar;
    public Button CopiarBoton => _copiar;
    public string TextoEstado => _estado.Text;

    /// <summary>Guarda la tarjeta como PNG en el sitio que diga <see cref="PedirDestino"/>. Devuelve la ruta, o null si se canceló o falló (el motivo queda en el aviso).</summary>
    public string? GuardarPng()
    {
        var ruta = PedirDestino(_tarjeta.NombreArchivo(), TarjetaTextos.FiltroPng);
        if (ruta is null) return null;
        try
        {
            File.WriteAllBytes(ruta, ImagenTarjetaEquipo.Png(_tarjeta));
            _estado.Text = TarjetaTextos.Guardada(Path.GetFileName(ruta));
            return ruta;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _estado.Text = TarjetaTextos.NoSeGuarda(ex.Message);
            return null;
        }
    }

    private void Copiar()
    {
        try
        {
            using var bmp = ImagenTarjetaEquipo.Imagen(_tarjeta);
            Clipboard.SetImage(bmp);
            _estado.Text = TarjetaTextos.Copiada;
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException or ThreadStateException)
        {
            _estado.Text = TarjetaTextos.NoSeGuarda(ex.Message);
        }
    }

    /// <summary>Abre la ventana sobre <paramref name="owner"/>.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        if (sav is null) { MessageBox.Show(owner, TarjetaTextos.SinPartida, TarjetaTextos.VentanaTitulo); return; }
        if (TarjetaEquipo.Desde(new OrigenTarjetaEscritorio(sav, GameInfo.Strings)) is not { } tarjeta) { MessageBox.Show(owner, TarjetaTextos.SinEquipo, TarjetaTextos.VentanaTitulo); return; }
        var f = new FormTarjetaEquipo(tarjeta);
        if (owner is null) f.Show(); else f.Show(owner);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _imagen.Image = null; _vista?.Dispose(); _vista = null; }
        base.Dispose(disposing);
    }
}
