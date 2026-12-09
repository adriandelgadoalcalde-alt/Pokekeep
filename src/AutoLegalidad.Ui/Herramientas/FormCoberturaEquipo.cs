// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.ComponentModel;
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// «Cobertura y plantillas del equipo» en el escritorio (X37 en Android, 1.4.0 aquí). A la izquierda, qué equipo mirar: el de la partida o una plantilla guardada. A la derecha, el resultado de
/// <see cref="ModeloCobertura"/> (el mismo cálculo de Android): puntos débiles y tipos sin cubrir, los Pokémon, la defensa por tipo atacante y la cobertura ofensiva. Abajo, guardar el equipo como plantilla,
/// renombrarla o borrarla (<see cref="EquipoEscritorio"/>). No escribe nada en la partida.
/// </summary>
public sealed class FormCoberturaEquipo : FormularioPokekeep
{
    private readonly SaveFile? _sav;
    private readonly GameStrings _textos;
    private readonly string _juego;
    private readonly IAlmacenPlantillas _almacen;
    private readonly ListBox _fuentes = new() { Name = "LB_PokekeepEquipoFuentes", Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TabControl _pestanas = new() { Name = "TC_PokekeepEquipo", Dock = DockStyle.Fill };
    private readonly Label _encabezado = new() { Name = "L_PokekeepEquipoEncabezado", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _puntosDebiles = new() { Name = "L_PokekeepEquipoPuntosDebiles", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _sinCubrir = new() { Name = "L_PokekeepEquipoSinCubrir", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly ListView _miembros = new() { Name = "LV_PokekeepEquipoMiembros", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, ShowItemToolTips = true };
    private readonly ListView _defensa = new() { Name = "LV_PokekeepEquipoDefensa", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, ShowItemToolTips = true };
    private readonly ListView _ofensiva = new() { Name = "LV_PokekeepEquipoOfensiva", Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, ShowItemToolTips = true };
    private readonly TextBox _nombre = new() { Name = "TB_PokekeepEquipoNombre", Dock = DockStyle.Fill };
    private readonly Button _guardar = new() { Name = "B_PokekeepEquipoGuardar", Text = EquipoTextos.GuardarComoPlantilla, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Button _renombrar = new() { Name = "B_PokekeepEquipoRenombrar", Text = EquipoTextos.Renombrar, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Button _borrar = new() { Name = "B_PokekeepEquipoBorrar", Text = EquipoTextos.Borrar, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Button _aplicar = new() { Name = "B_PokekeepEquipoAplicar", Text = EquipoTextos.AplicarALaPartida, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
    private readonly Label _datosFuente = new() { Name = "L_PokekeepEquipoDatosFuente", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _estado = new() { Name = "L_PokekeepEquipoEstado", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _nota = new() { Name = "L_PokekeepEquipoNota", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly List<PlantillaEquipo?> _filas = [];    // 0 = el equipo de la partida (null); el resto, las plantillas
    private IReadOnlyList<PlantillaEquipo> _plantillas = [];

    /// <summary>La pregunta de «¿borrar la plantilla?». Por defecto, un cuadro Sí/No; las pruebas ponen otra respuesta.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<string, bool> Confirmar { get; set; }

    /// <summary>La pregunta de «Aplicar a la partida»: recibe lo que va a pasar con cada Pokémon. Por defecto, un cuadro Sí/No; las pruebas ponen otra respuesta.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<string, bool> ConfirmarAplicar { get; set; }

    /// <summary>Se avisa después de escribir en la partida (para que la ventana principal repinte sus cajas y su equipo).</summary>
    public event EventHandler? PartidaModificada;

    /// <summary>La caja desde la que se buscan casillas libres para el equipo que sale (0 por defecto).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<int> CajaInicial { get; set; } = () => 0;

    /// <param name="sav">La partida abierta, o <see langword="null"/> (se pueden mirar las plantillas sin partida).</param>
    /// <param name="juego">El nombre del juego de la partida, que se guarda con cada plantilla.</param>
    public FormCoberturaEquipo(SaveFile? sav, GameStrings textos, string juego, IAlmacenPlantillas almacen)
    {
        _sav = sav;
        _textos = textos;
        _juego = juego;
        _almacen = almacen;
        ConfirmarAplicar = texto => MessageBox.Show(this, texto, EquipoTextos.AplicarTitulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        Confirmar = texto => MessageBox.Show(this, texto, EquipoTextos.Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        Name = "PokekeepCoberturaEquipo";
        Text = EquipoTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(980, 680);
        ClientSize = new Size(1120, 760);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // El cuerpo (fuentes a la izquierda, pestañas a la derecha) es una tabla aparte: así los verificadores ven la raíz como una sola columna de bloques.
        var cuerpo = new TableLayoutPanel { Name = "TLP_PokekeepEquipoCuerpo", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76));
        cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var subtitulo = new Label { Text = EquipoTextos.Subtitulo, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 3, 8) };
        raiz.Controls.Add(subtitulo, 0, 0);

        var izquierda = new TableLayoutPanel { Name = "TLP_PokekeepEquipoFuentes", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        izquierda.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        izquierda.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        izquierda.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        izquierda.Controls.Add(new Label { Text = EquipoTextos.EtiquetaFuente, AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        izquierda.Controls.Add(_fuentes, 0, 1);
        izquierda.Controls.Add(_datosFuente, 0, 2);
        AyudasFormulario.AjustarAncho(izquierda, _datosFuente);
        cuerpo.Controls.Add(izquierda, 0, 0);

        // Resumen: el encabezado, los puntos débiles, los tipos sin cubrir y los Pokémon.
        var resumen = new TableLayoutPanel { Name = "TLP_PokekeepEquipoResumen", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, Padding = new Padding(6) };
        for (var i = 0; i < 6; i++) resumen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        resumen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        resumen.Controls.Add(_encabezado, 0, 0);
        resumen.Controls.Add(new Label { Text = EquipoTextos.PuntosDebiles, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 10, 3, 4) }, 0, 1);
        resumen.Controls.Add(_puntosDebiles, 0, 2);
        resumen.Controls.Add(new Label { Text = EquipoTextos.TiposSinCubrir, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 10, 3, 4) }, 0, 3);
        resumen.Controls.Add(_sinCubrir, 0, 4);
        resumen.Controls.Add(new Label { Text = EquipoTextos.EtiquetaMiembros, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 10, 3, 4) }, 0, 5);
        resumen.Controls.Add(_miembros, 0, 6);
        _miembros.Columns.Add(EquipoTextos.EtiquetaMiembros, 200);
        _miembros.Columns.Add(EquipoTextos.ColumnaHabilidad, 160);
        _miembros.Columns.Add(EquipoTextos.ColumnaMovimientosPokemon, 340);
        AyudasFormulario.RepartirColumnas(_miembros, 26, 16, 58);
        var paginaResumen = new TabPage(EquipoTextos.Resumen) { Name = "TP_PokekeepEquipoResumen", UseVisualStyleBackColor = true };
        paginaResumen.Controls.Add(resumen);

        var paginaDefensa = new TabPage(EquipoTextos.EtiquetaDefensa) { Name = "TP_PokekeepEquipoDefensa", UseVisualStyleBackColor = true };
        var ayudaDefensa = new Label { Text = EquipoTextos.DefensaAyuda, Dock = DockStyle.Top, AutoSize = false, Height = 38, Padding = new Padding(4) };
        paginaDefensa.Controls.Add(_defensa);
        paginaDefensa.Controls.Add(ayudaDefensa);
        _defensa.Columns.Add(EquipoTextos.ColumnaTipo, 100);
        _defensa.Columns.Add(EquipoTextos.ColumnaDebiles, 80);
        _defensa.Columns.Add(EquipoTextos.ColumnaResisten, 80);
        _defensa.Columns.Add(EquipoTextos.ColumnaInmunes, 80);
        _defensa.Columns.Add(EquipoTextos.ColumnaDetalle, 300);
        AyudasFormulario.RepartirColumnas(_defensa, 14, 11, 11, 11, 53);

        var paginaOfensiva = new TabPage(EquipoTextos.EtiquetaOfensiva) { Name = "TP_PokekeepEquipoOfensiva", UseVisualStyleBackColor = true };
        var ayudaOfensiva = new Label { Text = EquipoTextos.OfensivaAyuda, Dock = DockStyle.Top, AutoSize = false, Height = 26, Padding = new Padding(4) };
        paginaOfensiva.Controls.Add(_ofensiva);
        paginaOfensiva.Controls.Add(ayudaOfensiva);
        _ofensiva.Columns.Add(EquipoTextos.ColumnaTipo, 100);
        _ofensiva.Columns.Add(EquipoTextos.ColumnaEstado, 100);
        _ofensiva.Columns.Add(EquipoTextos.ColumnaMovimientos, 400);
        AyudasFormulario.RepartirColumnas(_ofensiva, 16, 16, 68);

        _pestanas.TabPages.AddRange([paginaResumen, paginaDefensa, paginaOfensiva]);
        cuerpo.Controls.Add(_pestanas, 1, 0);
        raiz.Controls.Add(cuerpo, 0, 1);

        // Plantillas: nombre y acciones.
        var acciones = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        acciones.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        acciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 4; i++) acciones.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        acciones.Controls.Add(new Label { Text = EquipoTextos.NombreMarca, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 3, 3) }, 0, 0);
        acciones.Controls.Add(_nombre, 1, 0);
        acciones.Controls.Add(_guardar, 2, 0);
        acciones.Controls.Add(_renombrar, 3, 0);
        acciones.Controls.Add(_borrar, 4, 0);
        acciones.Controls.Add(_aplicar, 5, 0);
        raiz.Controls.Add(acciones, 0, 2);

        raiz.Controls.Add(_estado, 0, 3);
        var pie = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pie.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pie.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var cerrar = new Button { Name = "B_PokekeepEquipoCerrar", Text = EquipoTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        pie.Controls.Add(_nota, 0, 0);
        pie.Controls.Add(cerrar, 0, 1);
        raiz.Controls.Add(pie, 0, 4);
        Controls.Add(raiz);
        CancelButton = cerrar;

        AyudasFormulario.AjustarAncho(raiz, subtitulo, _estado);
        AyudasFormulario.AjustarAncho(resumen, _encabezado, _puntosDebiles, _sinCubrir);
        pie.SizeChanged += (_, _) => _nota.MaximumSize = new Size(Math.Max(pie.ClientSize.Width - cerrar.Width - 16, 1), 0);   // sin llegar bajo el botón: los verificadores toman un texto que se mete bajo otro control por solape
        _nota.Text = EquipoTextos.NotaAlcance;
        // La línea de estado solo ocupa sitio cuando dice algo (si no, deja un hueco vacío entre los botones y el pie).
        _estado.Visible = false;
        _estado.TextChanged += (_, _) => _estado.Visible = _estado.Text.Length > 0;

        _fuentes.SelectedIndexChanged += (_, _) => { Recalcular(); ActualizarBotones(); };
        _nombre.TextChanged += (_, _) => ActualizarBotones();
        _guardar.Click += (_, _) => GuardarEquipo();
        _renombrar.Click += (_, _) => RenombrarElegida();
        _borrar.Click += (_, _) => BorrarElegida();
        _aplicar.Click += (_, _) => AplicarElegida();
        Refrescar(0);
    }

    public ListBox Fuentes => _fuentes;
    public TabControl Pestanas => _pestanas;
    public ListView Miembros => _miembros;
    public ListView Defensa => _defensa;
    public ListView Ofensiva => _ofensiva;
    public TextBox Nombre => _nombre;
    public Button Guardar => _guardar;
    public Button Renombrar => _renombrar;
    public Button Borrar => _borrar;
    public Button Aplicar => _aplicar;
    public string TextoEstado => _estado.Text;
    public string TextoPuntosDebiles => _puntosDebiles.Text;
    public string TextoSinCubrir => _sinCubrir.Text;

    /// <summary>La cobertura que se está enseñando (null si no hay equipo que mirar).</summary>
    public VistaCobertura? Vista { get; private set; }

    /// <summary>La plantilla elegida, o null si está elegido el equipo de la partida.</summary>
    public PlantillaEquipo? PlantillaElegida => _fuentes.SelectedIndex > 0 && _fuentes.SelectedIndex < _filas.Count ? _filas[_fuentes.SelectedIndex] : null;

    private bool HayEquipoEnLaPartida => _sav is not null && EquipoEscritorio.PokemonDelEquipo(_sav).Count > 0;

    private void Refrescar(int elegir, string? idElegida = null)
    {
        _plantillas = _almacen.Listar(out var danadas);
        _filas.Clear();
        _fuentes.BeginUpdate();
        _fuentes.Items.Clear();
        _fuentes.Items.Add(EquipoTextos.EquipoDeLaPartida);
        _filas.Add(null);
        foreach (var p in _plantillas)
        {
            _fuentes.Items.Add(p.Nombre);
            _filas.Add(p);
        }
        _fuentes.EndUpdate();
        var indice = idElegida is null ? elegir : _filas.FindIndex(p => p?.Id == idElegida);
        _fuentes.SelectedIndex = Math.Clamp(indice, 0, _fuentes.Items.Count - 1);
        if (danadas.Count > 0) _estado.Text = EquipoTextos.PlantillaIlegible(string.Join(", ", danadas));
        Recalcular();
        ActualizarBotones();
    }

    private void PonerDatosFuente()
    {
        _datosFuente.Text = PlantillaElegida is { } p ? EquipoTextos.DatosPlantilla(p.Cantidad, p.Generacion, p.Creada) : _sav is null ? string.Empty : EquipoTextos.DatosFuenteEquipo(_sav.HasParty ? EquipoEscritorio.PokemonDelEquipo(_sav).Count : 0, _juego);
    }

    private void Recalcular()
    {
        PonerDatosFuente();
        Vista = null;
        _miembros.Items.Clear(); _defensa.Items.Clear(); _ofensiva.Items.Clear();
        _puntosDebiles.Text = _sinCubrir.Text = string.Empty;
        string? vacio = null;
        if (PlantillaElegida is { } p)
        {
            Vista = EquipoEscritorio.CalcularPlantilla(p, _textos);
            if (Vista is null) vacio = EquipoTextos.PlantillaIlegible(p.Nombre);
        }
        else if (_sav is null) vacio = EquipoTextos.SinPartida;
        else if (!EquipoEscritorio.TieneEquipo(_sav)) vacio = EquipoTextos.PartidaSinEquipo;
        else if (!HayEquipoEnLaPartida) vacio = EquipoTextos.EquipoVacio;
        else Vista = EquipoEscritorio.CalcularPartida(_sav, _textos);

        if (Vista is null) { _encabezado.Text = vacio ?? string.Empty; return; }
        _encabezado.Text = Vista.Encabezado;
        _puntosDebiles.Text = Vista.NingunPuntoDebil ? EquipoTextos.NingunPuntoDebil : string.Join(Environment.NewLine, Vista.PuntosDebiles);
        _sinCubrir.Text = Vista.SinMovimientosConDano ? EquipoTextos.SinMovimientosConDano : Vista.TiposSinCubrir.Count == 0 ? EquipoTextos.TodoCubierto : string.Join(", ", Vista.TiposSinCubrir);
        foreach (var m in Vista.Miembros)
        {
            _miembros.Items.Add(new ListViewItem([m.Linea, m.Habilidad, m.Movimientos]) { ToolTipText = m.Movimientos });
        }
        foreach (var f in Vista.Defensa)
            _defensa.Items.Add(new ListViewItem([f.Tipo, f.Debiles > 0 ? EquipoTextos.Debiles(f.Debiles) : string.Empty, f.Resisten > 0 ? EquipoTextos.Resisten(f.Resisten) : string.Empty, f.Inmunes > 0 ? EquipoTextos.Inmunes(f.Inmunes) : string.Empty, f.Detalle.Length > 0 ? f.Detalle : string.Empty]) { ToolTipText = f.Detalle, ForeColor = f.PuntoDebil ? Color.Firebrick : SystemColors.WindowText });
        foreach (var f in Vista.Ofensiva)
            _ofensiva.Items.Add(new ListViewItem([f.Tipo, f.Estado, f.Movimientos]) { ToolTipText = f.Movimientos, ForeColor = f.Cubierto ? SystemColors.WindowText : Color.Firebrick });
    }

    private void ActualizarBotones()
    {
        _guardar.Enabled = HayEquipoEnLaPartida;
        _renombrar.Enabled = PlantillaElegida is not null && _nombre.Text.Trim().Length > 0;
        _borrar.Enabled = PlantillaElegida is not null;
        _aplicar.Enabled = PlantillaElegida is not null && _sav is not null;
    }

    private void GuardarEquipo()
    {
        if (_sav is null) { _estado.Text = EquipoTextos.SinPartida; return; }
        var r = EquipoEscritorio.GuardarEquipo(_almacen, _sav, _nombre.Text, _juego);
        _estado.Text = r.Mensaje;
        if (r.Correcto) { Refrescar(0, r.Plantilla!.Id); _nombre.Clear(); _estado.Text = r.Mensaje; }
    }

    private void RenombrarElegida()
    {
        if (PlantillaElegida is not { } p) { _estado.Text = EquipoTextos.SinPlantillaSeleccionada; return; }
        var r = EquipoEscritorio.Renombrar(_almacen, p, _nombre.Text);
        _estado.Text = r.Mensaje;
        if (r.Correcto) { Refrescar(0, p.Id); _estado.Text = r.Mensaje; }
    }

    private void BorrarElegida()
    {
        if (PlantillaElegida is not { } p) { _estado.Text = EquipoTextos.SinPlantillaSeleccionada; return; }
        if (!Confirmar(EquipoTextos.ConfirmarBorrar(p.Nombre))) return;
        var r = EquipoEscritorio.Borrar(_almacen, p);
        Refrescar(0);
        _estado.Text = r.Mensaje;
    }

    private void AplicarElegida()
    {
        if (_sav is null) { _estado.Text = EquipoTextos.AplicarSinPartida; return; }
        if (PlantillaElegida is not { } p) { _estado.Text = EquipoTextos.SinPlantillaSeleccionada; return; }
        var plan = AplicadorPlantillaEscritorio.Planificar(_sav, p, CajaInicial(), _textos, AppIdioma.Actual);
        var resumen = EquipoTextos.ResumenPlan(plan);
        if (plan.Bloqueo is not null) { _estado.Text = plan.Bloqueo; ConfirmarAplicar(resumen); return; }
        if (!plan.Aplicable) { _estado.Text = EquipoTextos.AplicarNadaQueColocar; return; }
        if (!ConfirmarAplicar(resumen)) return;
        // Si desde que se enseñó el plan la partida cambió (otro hueco libre, otro equipo), no se escribe el plan viejo.
        var ahora = AplicadorPlantillaEscritorio.Planificar(_sav, p, CajaInicial(), _textos, AppIdioma.Actual);
        if (AplicadorPlantillaEscritorio.Huella(ahora) != AplicadorPlantillaEscritorio.Huella(plan)) { _estado.Text = EquipoTextos.PartidaCambio; return; }
        var n = AplicadorPlantillaEscritorio.Aplicar(_sav, ahora);
        if (n == 0) { _estado.Text = EquipoTextos.AplicadaFallo; return; }
        Recalcular();
        _estado.Text = EquipoTextos.AplicadaSustituyendo(p.Nombre, n, ahora.AlaCaja) + (ahora.NoColocados > 0 ? EquipoTextos.AplicadaOmitidos(ahora.NoColocados) : string.Empty);
        PartidaModificada?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Abre la ventana sobre <paramref name="owner"/> (con o sin partida: las plantillas se ven igual).</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        var juego = sav is null ? string.Empty : new OrigenTarjetaEscritorio(sav, GameInfo.Strings).JuegoOficial;
        var f = new FormCoberturaEquipo(sav, GameInfo.Strings, juego, EquipoEscritorio.Almacen);
        f.PartidaModificada += (_, _) => HerramientasEscritorio.AlModificarLaPartida?.Invoke();
        if (owner is null) f.Show(); else f.Show(owner);
    }
}
