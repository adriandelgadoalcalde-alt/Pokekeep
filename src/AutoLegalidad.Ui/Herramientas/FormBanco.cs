// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.ComponentModel;
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>
/// El banco propio de Pokémon en el escritorio (X38 en Android, 1.4.0 aquí): una lista con búsqueda y filtros (etiqueta, caja del banco, favoritos, legalidad, orden), la papelera, los duplicados, las cajas con nombre
/// (I-06) y, con una partida abierta, «Guardar copia / Mover al banco» y «Sacar a la partida». La lógica es la de Android (<see cref="BancoPokemon"/>) sobre una carpeta (<see cref="BancoEscritorio"/>); aquí solo están la pantalla
/// y sus textos. Lo que se escribe en la partida lo decide el plan de <see cref="BancoEscritorio.Planificar"/>, que se enseña antes (<see cref="FormSacarBanco"/>).
/// </summary>
public sealed class FormBanco : FormularioPokekeep
{
    private readonly SaveFile? _sav;
    private readonly GameStrings _textos;
    private readonly BancoPokemon _banco;
    private readonly string _carpeta;
    private bool _cargando;

    private readonly Label _ubicacion = new() { Name = "L_PokekeepBancoUbicacion", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 3, 8) };
    private readonly TextBox _buscar = new() { Name = "TB_PokekeepBancoBuscar", Width = 200 };
    private readonly ComboBox _etiqueta = new() { Name = "CB_PokekeepBancoEtiqueta", DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox _caja = new() { Name = "CB_PokekeepBancoCaja", DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox _legal = new() { Name = "CB_PokekeepBancoLegal", DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox _orden = new() { Name = "CB_PokekeepBancoOrden", DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly CheckBox _favoritos = new() { Name = "CK_PokekeepBancoFavoritos", Text = BancoTextos.SoloFavoritos, AutoSize = true };
    private readonly CheckBox _papelera = new() { Name = "CK_PokekeepBancoPapelera", Text = BancoTextos.VerPapelera, AutoSize = true };
    private readonly ListView _lista = new() { Name = "LV_PokekeepBanco", View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = true, Dock = DockStyle.Fill, ShowItemToolTips = true };
    private readonly Label _resumen = new() { Name = "L_PokekeepBancoResumen", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _estado = new() { Name = "L_PokekeepBancoEstado", AutoSize = true, Anchor = AnchorStyles.Left };

    private readonly Button _favorito = Boton("B_PokekeepBancoFavorito", BancoTextos.Favoritos);
    private readonly Button _etiquetar = Boton("B_PokekeepBancoEtiquetar", BancoTextos.Etiquetar);
    private readonly Button _meterEnCaja = Boton("B_PokekeepBancoMeterEnCaja", BancoTextos.MeterEnCaja);
    private readonly Button _sacarDeCaja = Boton("B_PokekeepBancoSacarDeCaja", BancoTextos.SacarDeCaja);
    private readonly Button _alaPapelera = Boton("B_PokekeepBancoPapelera", BancoTextos.AlaPapelera);
    private readonly Button _restaurar = Boton("B_PokekeepBancoRestaurar", BancoTextos.Restaurar);
    private readonly Button _duplicados = Boton("B_PokekeepBancoDuplicados", BancoTextos.Duplicados);
    private readonly Button _nuevaCaja = Boton("B_PokekeepBancoNuevaCaja", BancoTextos.NuevaCaja);
    private readonly Button _renombrarCaja = Boton("B_PokekeepBancoRenombrarCaja", BancoTextos.RenombrarCaja);
    private readonly Button _borrarCaja = Boton("B_PokekeepBancoBorrarCaja", BancoTextos.BorrarCaja);
    private readonly Button _vaciarPapelera = Boton("B_PokekeepBancoVaciarPapelera", BancoTextos.VaciarPapelera);
    private readonly ComboBox _origen = new() { Name = "CB_PokekeepBancoOrigen", DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly Button _guardarCopia = Boton("B_PokekeepBancoGuardarCopia", BancoTextos.GuardarCopia);
    private readonly Button _mover = Boton("B_PokekeepBancoMover", BancoTextos.MoverAlBanco);
    private readonly Button _sacar = Boton("B_PokekeepBancoSacar", BancoTextos.Sacar);
    private readonly Button _anadirArchivos = Boton("B_PokekeepBancoAnadirArchivos", BancoTextos.AnadirArchivos);
    private readonly Button _abrirCarpeta = Boton("B_PokekeepBancoAbrirCarpeta", BancoTextos.MenuCarpeta);
    private readonly Button _cerrar = new() { Name = "B_PokekeepBancoCerrar", Text = BancoTextos.Cerrar, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, DialogResult = DialogResult.OK };

    private readonly List<(OrigenGuardadoBanco Origen, int Caja)> _origenes = [];
    private readonly List<string?> _cajasFiltro = [];   // null = todas, "" = sin caja, resto = nombre
    private IReadOnlyList<string> _etiquetasFiltro = [];
    private readonly ToolTip _ayuda = new() { AutoPopDelay = 20000 };

    private static Button Boton(string nombre, string texto) => new() { Name = nombre, Text = texto, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };

    // ---- Lo que las pruebas pueden sustituir (por defecto, cuadros de diálogo reales) ----
    /// <summary>Una pregunta de Sí/No. Por defecto, un cuadro; las pruebas ponen otra respuesta.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<string, bool> Confirmar { get; set; }

    /// <summary>Pide un texto (título, etiqueta, valor inicial); null si se cancela.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<string, string, string, string?> PedirTexto { get; set; }

    /// <summary>Pide las etiquetas a añadir y a quitar a partir de las que lleva lo elegido; null si se cancela.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<IReadOnlyList<string>, (IReadOnlyList<string> Anadir, IReadOnlyList<string> Quitar)?> PedirEtiquetas { get; set; }

    /// <summary>Elige los archivos a añadir.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<IReadOnlyList<string>> ElegirArchivos { get; set; }

    /// <summary>Enseña el plan de sacar a la partida y devuelve si el usuario lo acepta.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<PlanSacarBanco, bool> AceptarPlanSacar { get; set; }

    /// <summary>Enseña los duplicados; devuelve los identificadores de las copias a mandar a la papelera (vacío si no se manda ninguna).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Func<IReadOnlyList<GrupoDuplicados>, IReadOnlyList<string>> MostrarDuplicados { get; set; }

    /// <summary>Se avisa después de escribir en la partida (para que la ventana principal repinte sus cajas y su equipo).</summary>
    public event EventHandler? PartidaModificada;

    /// <param name="sav">La partida abierta, o <see langword="null"/> (el banco se puede gestionar sin partida; guardar y sacar necesitan una).</param>
    public FormBanco(SaveFile? sav, GameStrings textos, BancoPokemon banco, string? carpeta = null)
    {
        BancoEscritorio.Preparar();
        _sav = sav;
        _textos = textos;
        _banco = banco;
        _carpeta = carpeta ?? (banco.Deposito as DepositoBancoCarpeta)?.Ruta ?? string.Empty;
        Confirmar = texto => MessageBox.Show(this, texto, BancoTextos.Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        PedirTexto = (titulo, etiqueta, inicial) =>
        {
            using var f = new FormTextoBanco(titulo, etiqueta, inicial);
            return f.ShowDialog(this) == DialogResult.OK ? f.Valor : null;
        };
        PedirEtiquetas = enUso =>
        {
            using var f = new FormEtiquetasBanco(enUso);
            return f.ShowDialog(this) == DialogResult.OK ? (f.EtiquetasAnadir, f.EtiquetasQuitar) : null;
        };
        ElegirArchivos = () =>
        {
            using var d = new OpenFileDialog { Multiselect = true, Filter = BancoTextos.FiltroArchivos, Title = BancoTextos.AnadirArchivos };
            return d.ShowDialog(this) == DialogResult.OK ? d.FileNames : [];
        };
        AceptarPlanSacar = plan =>
        {
            using var f = new FormSacarBanco(plan);
            return f.ShowDialog(this) == DialogResult.OK;
        };
        MostrarDuplicados = grupos =>
        {
            using var f = new FormDuplicadosBanco(grupos, Titulo);
            return f.ShowDialog(this) == DialogResult.OK ? f.Sobrantes : [];
        };

        Name = "PokekeepBanco";
        Text = BancoTextos.Titulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(1000, 700);
        ClientSize = new Size(1120, 760);
        AcceptButton = null;
        CancelButton = _cerrar;

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(10) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 8; i++) raiz.RowStyles.Add(i == 2 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));

        _ubicacion.Text = (_carpeta.Length > 0 ? BancoTextos.Ubicacion(_carpeta) + "\n" : string.Empty) + BancoTextos.AvisoCopiable;
        raiz.Controls.Add(_ubicacion, 0, 0);

        var filtros = new FlowLayoutPanel { Name = "FLP_PokekeepBancoFiltros", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, WrapContents = true };
        filtros.Controls.Add(Etiquetado(BancoTextos.Buscar, _buscar));
        filtros.Controls.Add(_etiqueta);
        filtros.Controls.Add(_caja);
        filtros.Controls.Add(_legal);
        filtros.Controls.Add(Etiquetado(BancoTextos.Orden, _orden));
        filtros.Controls.Add(_favoritos);
        filtros.Controls.Add(_papelera);
        raiz.Controls.Add(filtros, 0, 1);

        _lista.Columns.Add(BancoTextos.ColFavorito, 50);
        _lista.Columns.Add(BancoTextos.ColPokemon, 220);
        _lista.Columns.Add(BancoTextos.ColNivel, 50);
        _lista.Columns.Add(BancoTextos.ColJuego, 170);
        _lista.Columns.Add(BancoTextos.ColLegal, 100);
        _lista.Columns.Add(BancoTextos.ColEtiquetas, 170);
        _lista.Columns.Add(BancoTextos.ColCaja, 130);
        _lista.Columns.Add(BancoTextos.ColGuardado, 130);
        AyudasFormulario.RepartirColumnas(_lista, 5, 21, 5, 17, 10, 17, 13, 12);
        raiz.Controls.Add(_lista, 0, 2);

        var bloqueTextos = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        bloqueTextos.Controls.Add(_resumen, 0, 0);
        bloqueTextos.Controls.Add(_estado, 0, 1);
        raiz.Controls.Add(bloqueTextos, 0, 3);

        raiz.Controls.Add(Grupo("GB_PokekeepBancoElegido", BancoTextos.GrupoElegido, _favorito, _etiquetar, _meterEnCaja, _sacarDeCaja, _alaPapelera, _restaurar, _duplicados), 0, 4);
        raiz.Controls.Add(Grupo("GB_PokekeepBancoCajas", BancoTextos.GrupoCajas, _nuevaCaja, _renombrarCaja, _borrarCaja, _vaciarPapelera), 0, 5);
        raiz.Controls.Add(Grupo("GB_PokekeepBancoPartida", BancoTextos.DeLaPartida, _origen, _guardarCopia, _mover, _sacar), 0, 6);
        var pie = new FlowLayoutPanel { Name = "FLP_PokekeepBancoPie", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = true };
        pie.Controls.Add(_cerrar);
        pie.Controls.Add(_abrirCarpeta);
        pie.Controls.Add(_anadirArchivos);
        raiz.Controls.Add(pie, 0, 7);
        Controls.Add(raiz);
        AyudasFormulario.AjustarAncho(raiz, _ubicacion, _resumen, _estado);

        _ayuda.SetToolTip(_favorito, BancoTextos.FavoritosAyuda);
        _ayuda.SetToolTip(_etiquetar, BancoTextos.EtiquetarAyuda);
        _ayuda.SetToolTip(_alaPapelera, BancoTextos.AlaPapeleraAyuda);
        _ayuda.SetToolTip(_duplicados, BancoTextos.DuplicadosAyuda);
        _ayuda.SetToolTip(_meterEnCaja, BancoTextos.MeterEnCajaAyuda);
        _ayuda.SetToolTip(_borrarCaja, BancoTextos.BorrarCajaAyuda);
        _ayuda.SetToolTip(_guardarCopia, BancoTextos.GuardarCopiaAyuda);
        _ayuda.SetToolTip(_mover, BancoTextos.MoverAlBancoAyuda);
        _ayuda.SetToolTip(_sacar, BancoTextos.SacarAyuda);
        _ayuda.SetToolTip(_anadirArchivos, BancoTextos.AnadirArchivosAyuda);
        _ayuda.SetToolTip(_abrirCarpeta, BancoTextos.MenuCarpetaAyuda);

        _orden.Items.AddRange([BancoTextos.OrdenReciente, BancoTextos.OrdenPokedex, BancoTextos.OrdenNombre, BancoTextos.OrdenNivel]);
        _orden.SelectedIndex = 0;
        _legal.Items.AddRange([BancoTextos.LegalCualquiera, BancoTextos.LegalSi, BancoTextos.LegalNo]);
        _legal.SelectedIndex = 0;
        PrepararOrigenes();

        _buscar.TextChanged += (_, _) => Refrescar();
        foreach (var c in new[] { _etiqueta, _caja, _legal, _orden }) c.SelectedIndexChanged += (_, _) => Refrescar();
        _favoritos.CheckedChanged += (_, _) => Refrescar();
        _papelera.CheckedChanged += (_, _) => Refrescar();
        _lista.SelectedIndexChanged += (_, _) => ActualizarBotones();
        _origen.SelectedIndexChanged += (_, _) => ActualizarBotones();
        _favorito.Click += (_, _) => AlternarFavorito();
        _etiquetar.Click += (_, _) => Etiquetar();
        _meterEnCaja.Click += (_, _) => MeterEnCaja();
        _sacarDeCaja.Click += (_, _) => SacarDeCaja();
        _alaPapelera.Click += (_, _) => AlaPapelera();
        _restaurar.Click += (_, _) => Restaurar();
        _duplicados.Click += (_, _) => BuscarDuplicados();
        _nuevaCaja.Click += (_, _) => NuevaCaja();
        _renombrarCaja.Click += (_, _) => RenombrarCaja();
        _borrarCaja.Click += (_, _) => BorrarCaja();
        _vaciarPapelera.Click += (_, _) => VaciarPapelera();
        _guardarCopia.Click += (_, _) => GuardarDeLaPartida(mover: false);
        _mover.Click += (_, _) => GuardarDeLaPartida(mover: true);
        _sacar.Click += (_, _) => SacarElegidos();
        _anadirArchivos.Click += (_, _) => AnadirArchivos();
        _abrirCarpeta.Click += (_, _) => AbrirCarpeta();
        Refrescar();
    }

    private static Control Etiquetado(string texto, Control control)
    {
        var p = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        p.Controls.Add(new Label { Text = texto, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 3, 0) });
        p.Controls.Add(control);
        return p;
    }

    private static GroupBox Grupo(string nombre, string titulo, params Control[] controles)
    {
        var g = new GroupBox { Name = nombre, Text = titulo, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, Padding = new Padding(6, 4, 6, 6) };
        var flujo = new FlowLayoutPanel { Name = nombre.Replace("GB_", "FLP_", StringComparison.Ordinal), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, WrapContents = true };
        flujo.Controls.AddRange(controles);
        g.Controls.Add(flujo);
        return g;
    }

    // ---- Lo que las pruebas miran ----
    public ListView Lista => _lista;
    public TextBox Buscar => _buscar;
    public ComboBox Etiqueta => _etiqueta;
    public ComboBox Caja => _caja;
    public ComboBox Legalidad => _legal;
    public ComboBox Orden => _orden;
    public CheckBox SoloFavoritos => _favoritos;
    public CheckBox VerPapelera => _papelera;
    public ComboBox Origen => _origen;
    public Button BotonFavorito => _favorito;
    public Button BotonEtiquetar => _etiquetar;
    public Button BotonMeterEnCaja => _meterEnCaja;
    public Button BotonSacarDeCaja => _sacarDeCaja;
    public Button BotonPapelera => _alaPapelera;
    public Button BotonRestaurar => _restaurar;
    public Button BotonDuplicados => _duplicados;
    public Button BotonNuevaCaja => _nuevaCaja;
    public Button BotonRenombrarCaja => _renombrarCaja;
    public Button BotonBorrarCaja => _borrarCaja;
    public Button BotonVaciarPapelera => _vaciarPapelera;
    public Button BotonGuardarCopia => _guardarCopia;
    public Button BotonMover => _mover;
    public Button BotonSacar => _sacar;
    public Button BotonAnadirArchivos => _anadirArchivos;
    public Button BotonAbrirCarpeta => _abrirCarpeta;
    public string TextoEstado => _estado.Text;
    public string TextoResumen => _resumen.Text;
    public BancoPokemon Banco => _banco;

    /// <summary>Los Pokémon del banco que están elegidos en la lista.</summary>
    public IReadOnlyList<EntradaBanco> Elegidas => [.. _lista.SelectedItems.Cast<ListViewItem>().Select(i => (EntradaBanco)i.Tag!)];

    /// <summary>Elige en la lista los Pokémon con esos identificadores (los que se vean con los filtros de ahora).</summary>
    public void Elegir(IEnumerable<string> ids)
    {
        var set = ids.ToHashSet(StringComparer.Ordinal);
        foreach (ListViewItem i in _lista.Items) i.Selected = set.Contains(((EntradaBanco)i.Tag!).Id);
    }

    /// <summary>El nombre que se enseña de un Pokémon del banco: su mote con la especie entre paréntesis, o la especie con su forma.</summary>
    public string Titulo(EntradaBanco e)
    {
        var especie = e.NombreEspecie(_textos);
        var forma = e.NombreForma(_textos);
        var nombre = forma.Length > 0 ? $"{especie} ({forma})" : especie;
        if (e.Apodo.Length > 0) nombre = $"{e.Apodo} ({nombre})";
        if (e.Huevo) nombre += " · " + BancoTextos.Huevo;
        if (e.Variocolor) nombre += " · " + BancoTextos.Variocolor;
        return nombre;
    }

    // ---------------------------------------------------------------------------------------------------------------- pantalla
    private void PrepararOrigenes()
    {
        _origenes.Clear();
        _origen.Items.Clear();
        if (_sav is not null)
        {
            if (_sav.HasParty) { _origenes.Add((OrigenGuardadoBanco.Equipo, 0)); _origen.Items.Add(BancoTextos.OrigenEquipo); }
            if (_sav.HasBox)
            {
                for (var b = 0; b < _sav.BoxCount; b++) { _origenes.Add((OrigenGuardadoBanco.Caja, b)); _origen.Items.Add(BancoTextos.OrigenCaja(b + 1)); }
                _origenes.Add((OrigenGuardadoBanco.TodasLasCajas, 0)); _origen.Items.Add(BancoTextos.OrigenTodas);
            }
        }
        if (_origen.Items.Count > 0) _origen.SelectedIndex = 0;
    }

    /// <summary>Vuelve a rellenar los filtros desde el banco y la lista desde los filtros, conservando lo que se pueda de la elección.</summary>
    public void Refrescar()
    {
        if (_cargando) return;
        _cargando = true;
        try
        {
            // Etiquetas y cajas que existen ahora (conservando lo elegido en el filtro).
            var etiqueta = _etiqueta.SelectedIndex > 0 && _etiqueta.SelectedIndex - 1 < _etiquetasFiltro.Count ? _etiquetasFiltro[_etiqueta.SelectedIndex - 1] : null;
            var caja = _caja.SelectedIndex >= 0 && _caja.SelectedIndex < _cajasFiltro.Count ? _cajasFiltro[_caja.SelectedIndex] : null;
            _etiquetasFiltro = [.. _banco.Etiquetas().Select(e => e.Etiqueta)];
            _etiqueta.Items.Clear();
            _etiqueta.Items.Add(BancoTextos.EtiquetaTodas);
            foreach (var t in _etiquetasFiltro) _etiqueta.Items.Add(t);
            var ie = etiqueta is null ? -1 : _etiquetasFiltro.ToList().FindIndex(t => string.Equals(t, etiqueta, StringComparison.CurrentCultureIgnoreCase));
            _etiqueta.SelectedIndex = ie + 1;

            _cajasFiltro.Clear();
            _caja.Items.Clear();
            _cajasFiltro.Add(null); _caja.Items.Add(BancoTextos.CajaTodas);
            _cajasFiltro.Add(FiltroBanco.SinCaja); _caja.Items.Add($"{BancoTextos.CajaSin} ({_banco.CantidadSinCaja})");
            foreach (var (nombre, cantidad) in _banco.Cajas()) { _cajasFiltro.Add(nombre); _caja.Items.Add($"{nombre} ({cantidad})"); }
            var ic = caja is null ? 0 : _cajasFiltro.FindIndex(c => c is not null && string.Equals(c, caja, StringComparison.CurrentCultureIgnoreCase));
            _caja.SelectedIndex = ic < 0 ? 0 : ic;

            // La lista, con los filtros.
            var elegidas = _lista.SelectedItems.Cast<ListViewItem>().Select(i => ((EntradaBanco)i.Tag!).Id).ToHashSet(StringComparer.Ordinal);
            IReadOnlyList<EntradaBanco> filas = _papelera.Checked ? [.. _banco.EnLaPapelera] : Filtro().Aplicar(_banco.Entradas, _textos);
            _lista.BeginUpdate();
            _lista.Items.Clear();
            foreach (var e in filas)
            {
                var legal = e.Legalidad switch { EstadoLegalBanco.Legal => BancoTextos.Legal, EstadoLegalBanco.Ilegal => BancoTextos.Ilegal, _ => BancoTextos.SinAnalizar };
                var fila = new ListViewItem([e.Favorito ? BancoTextos.Favorito : string.Empty, Titulo(e), e.Nivel.ToString(), e.NombreJuego, legal, string.Join(", ", e.EtiquetasOVacio), e.Caja ?? string.Empty, e.Guardado.ToString("g")])
                { Tag = e, Selected = elegidas.Contains(e.Id) };
                _lista.Items.Add(fila);
            }
            _lista.EndUpdate();
            _resumen.Text = filas.Count == 0
                ? (_banco.Entradas.Count == 0 ? BancoTextos.Vacio : _papelera.Checked ? BancoTextos.PapeleraVacia : BancoTextos.SinCoincidencias)
                : BancoTextos.Resumen(_banco.CantidadActivas, _banco.CantidadPapelera, filas.Count);
            if (filas.Count == 0 && _banco.Entradas.Count > 0) _resumen.Text += "\n" + BancoTextos.Resumen(_banco.CantidadActivas, _banco.CantidadPapelera, 0);
        }
        finally { _cargando = false; }
        ActualizarBotones();
    }

    private FiltroBanco Filtro() => new(
        Texto: _buscar.Text,
        Legal: _legal.SelectedIndex switch { 1 => Tri3.Si, 2 => Tri3.No, _ => Tri3.DaIgual },
        SoloFavoritos: _favoritos.Checked,
        Etiqueta: _etiqueta.SelectedIndex > 0 && _etiqueta.SelectedIndex - 1 < _etiquetasFiltro.Count ? _etiquetasFiltro[_etiqueta.SelectedIndex - 1] : string.Empty,
        Orden: _orden.SelectedIndex switch { 1 => OrdenBanco.Pokedex, 2 => OrdenBanco.Nombre, 3 => OrdenBanco.Nivel, _ => OrdenBanco.Reciente },
        Caja: _caja.SelectedIndex >= 0 && _caja.SelectedIndex < _cajasFiltro.Count ? _cajasFiltro[_caja.SelectedIndex] : null);

    /// <summary>La caja concreta elegida en el filtro (ni «todas» ni «sin caja»), o null.</summary>
    private string? CajaElegida => _caja.SelectedIndex > 1 && _caja.SelectedIndex < _cajasFiltro.Count ? _cajasFiltro[_caja.SelectedIndex] : null;

    private void ActualizarBotones()
    {
        var hay = _lista.SelectedItems.Count > 0;
        var papelera = _papelera.Checked;
        var conPartida = _sav is not null && _origenes.Count > 0;
        _favorito.Enabled = hay && !papelera;
        _etiquetar.Enabled = hay && !papelera;
        _meterEnCaja.Enabled = hay && !papelera && CajaElegida is not null;
        _sacarDeCaja.Enabled = hay && !papelera;
        _alaPapelera.Enabled = hay && !papelera;
        _restaurar.Enabled = hay && papelera;
        _duplicados.Enabled = _banco.CantidadActivas > 1;
        _renombrarCaja.Enabled = CajaElegida is not null;
        _borrarCaja.Enabled = CajaElegida is not null;
        _vaciarPapelera.Enabled = _banco.CantidadPapelera > 0;
        _origen.Enabled = conPartida;
        _guardarCopia.Enabled = conPartida && _origen.SelectedIndex >= 0;
        _mover.Enabled = conPartida && _origen.SelectedIndex >= 0;
        _sacar.Enabled = conPartida && hay && !papelera;
    }

    private void Decir(string texto) => _estado.Text = texto;

    /// <summary>Muestra el resultado de una acción del banco: el error si lo hay (y no se refresca), o el texto de lo hecho.</summary>
    private bool Resultado(string? error, string hecho)
    {
        if (error is not null) { Decir(BancoTextos.Error(error)); return false; }
        Refrescar();
        Decir(hecho);
        return true;
    }

    // ---------------------------------------------------------------------------------------------------------------- acciones sobre lo elegido
    private void AlternarFavorito()
    {
        var e = Elegidas;
        if (e.Count == 0) return;
        var poner = !e.All(x => x.Favorito);
        Resultado(_banco.PonerFavorito(e.Select(x => x.Id), poner), BancoTextos.HechoFavoritos(e.Count, poner));
    }

    private void Etiquetar()
    {
        var e = Elegidas;
        if (e.Count == 0) return;
        var enUso = e.SelectMany(x => x.EtiquetasOVacio).Distinct(StringComparer.CurrentCultureIgnoreCase).ToList();
        if (PedirEtiquetas(enUso) is not { } r) return;
        Resultado(_banco.Etiquetar(e.Select(x => x.Id), r.Anadir, r.Quitar), BancoTextos.HechoEtiquetas(e.Count));
    }

    private void AlaPapelera()
    {
        var e = Elegidas;
        if (e.Count == 0) return;
        Resultado(_banco.AlaPapelera(e.Select(x => x.Id)), BancoTextos.HechoPapelera(e.Count));
    }

    private void Restaurar()
    {
        var e = Elegidas;
        if (e.Count == 0) return;
        Resultado(_banco.Restaurar(e.Select(x => x.Id)), BancoTextos.HechoRestaurados(e.Count));
    }

    private void VaciarPapelera()
    {
        var n = _banco.CantidadPapelera;
        if (n == 0 || !Confirmar(BancoTextos.ConfirmarVaciar(n))) return;
        var (borrados, fallos, error) = _banco.VaciarPapelera();
        Resultado(error, BancoTextos.HechoBorrados(borrados, fallos));
    }

    private void BuscarDuplicados()
    {
        var grupos = ModeloDuplicados.Buscar(_banco.Entradas);
        var sobrantes = MostrarDuplicados(grupos);
        if (sobrantes.Count == 0) { Decir(grupos.Count == 0 ? BancoTextos.DuplicadosNinguno : string.Empty); return; }
        Resultado(_banco.AlaPapelera(sobrantes), BancoTextos.HechoPapelera(sobrantes.Count));
    }

    // ---------------------------------------------------------------------------------------------------------------- cajas temáticas (I-06)
    private void NuevaCaja()
    {
        if (PedirTexto(BancoTextos.NombreCajaTitulo, BancoTextos.NombreCajaEtiqueta, string.Empty) is not { } nombre) return;
        Resultado(_banco.CrearCaja(nombre), BancoTextos.NuevaCaja.TrimEnd('…') + ": " + BancoPokemon.LimpiarCaja(nombre));
        var i = _cajasFiltro.FindIndex(c => c is not null && string.Equals(c, BancoPokemon.LimpiarCaja(nombre), StringComparison.CurrentCultureIgnoreCase));
        if (i > 1) _caja.SelectedIndex = i;
    }

    private void RenombrarCaja()
    {
        if (CajaElegida is not { } vieja) { Decir(BancoTextos.ElijaCaja); return; }
        if (PedirTexto(BancoTextos.NombreCajaTitulo, BancoTextos.NombreCajaEtiqueta, vieja) is not { } nuevo) return;
        if (Resultado(_banco.RenombrarCaja(vieja, nuevo), BancoTextos.RenombrarCaja.TrimEnd('…') + ": " + BancoPokemon.LimpiarCaja(nuevo)))
        {
            var i = _cajasFiltro.FindIndex(c => c is not null && string.Equals(c, BancoPokemon.LimpiarCaja(nuevo), StringComparison.CurrentCultureIgnoreCase));
            if (i > 1) _caja.SelectedIndex = i;
        }
    }

    private void BorrarCaja()
    {
        if (CajaElegida is not { } caja) { Decir(BancoTextos.ElijaCaja); return; }
        if (!Confirmar(BancoTextos.ConfirmarBorrarCaja(caja))) return;
        Resultado(_banco.BorrarCaja(caja), BancoTextos.BorrarCaja + ": " + caja);
    }

    private void MeterEnCaja()
    {
        if (CajaElegida is not { } caja) { Decir(BancoTextos.ElijaCaja); return; }
        var e = Elegidas;
        if (e.Count == 0) return;
        Resultado(_banco.MoverACaja(e.Select(x => x.Id), caja), BancoTextos.ColocadoEnCaja(e.Count, caja));
    }

    private void SacarDeCaja()
    {
        var e = Elegidas;
        if (e.Count == 0) return;
        Resultado(_banco.MoverACaja(e.Select(x => x.Id), null), BancoTextos.SinCajaAhora(e.Count));
    }

    // ---------------------------------------------------------------------------------------------------------------- con la partida
    private void GuardarDeLaPartida(bool mover)
    {
        if (_sav is null) { Decir(BancoTextos.SinPartida); return; }
        if (_origen.SelectedIndex < 0 || _origen.SelectedIndex >= _origenes.Count) { Decir(BancoTextos.PartidaSinCajas); return; }
        var (origen, caja) = _origenes[_origen.SelectedIndex];
        var casillas = BancoEscritorio.Leer(_sav, origen, caja);
        if (casillas.Count == 0) { Decir(BancoTextos.NadaQueGuardar); return; }
        if (mover && !Confirmar(BancoTextos.ConfirmarMover(casillas.Count))) return;
        var r = BancoEscritorio.Guardar(_sav, _banco, casillas, mover);
        Refrescar();
        Decir(BancoTextos.InformeGuardado(r));
        if (r.Quitados > 0) PartidaModificada?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Saca a la partida abierta los Pokémon elegidos: enseña el plan (conversión, veredicto del Core y casilla de cada uno) y, si se acepta, lo escribe.</summary>
    public void SacarElegidos()
    {
        if (_sav is null) { Decir(BancoTextos.SinPartida); return; }
        var e = Elegidas;
        if (e.Count == 0) { Decir(BancoTextos.SacarNadaElegido); return; }
        var leidos = new List<(EntradaBanco, PKM)>();
        var fallos = new List<string>();
        foreach (var x in e)
        {
            var l = _banco.Leer(x.Id);
            if (l.Pokemon is null) fallos.Add(l.Error ?? Titulo(x)); else leidos.Add((x, l.Pokemon));
        }
        if (leidos.Count == 0) { Decir(BancoTextos.Error(string.Join(" ", fallos))); return; }
        var plan = BancoEscritorio.Planificar(_sav, leidos, 0, _textos, AppIdioma.Ingles ? "en" : "es");
        if (!AceptarPlanSacar(plan)) return;
        var r = BancoEscritorio.Aplicar(_sav, plan);
        if (r.Colocados.Count == 0) { Decir(BancoTextos.SacarNadaColocado); return; }
        Decir(BancoTextos.SacarHecho(r.Colocados.Count, r.Omitidos.Count));
        PartidaModificada?.Invoke(this, EventArgs.Empty);
    }

    private void AnadirArchivos()
    {
        var rutas = ElegirArchivos();
        if (rutas.Count == 0) return;
        var (r, ilegibles) = BancoEscritorio.AnadirArchivos(_banco, rutas);
        Refrescar();
        var texto = BancoTextos.InformeGuardado(r);
        if (ilegibles.Count > 0) texto += " " + string.Join(" ", ilegibles.Select(BancoTextos.ArchivoNoValido));
        Decir(texto);
    }

    private void AbrirCarpeta()
    {
        if (!BancoEscritorio.AbrirCarpeta(_carpeta.Length > 0 ? _carpeta : null)) Decir(BancoTextos.CarpetaNoAbre(_carpeta));
    }

    // ---------------------------------------------------------------------------------------------------------------- entradas
    /// <summary>Abre el banco del usuario (el de <see cref="BancoEscritorio.CarpetaDelBanco"/>) en una ventana.</summary>
    public static void Mostrar(IWin32Window? owner, SaveFile? sav)
    {
        var f = Crear(sav, null);
        if (owner is null) f.Show(); else f.Show(owner);
    }

    /// <summary>
    /// «Completar el juego» → «Traerlos del banco»: abre el banco con esos Pokémon elegidos y, ya, el plan de sacarlos a la partida (conversión, veredicto del Core y casilla de cada uno) para aceptarlo o no.
    /// Devuelve si se ha modificado la partida.
    /// </summary>
    public static bool TraerDelBanco(IWin32Window? owner, SaveFile sav, IReadOnlyList<string> ids, BancoPokemon? banco = null)
    {
        var f = Crear(sav, banco);
        var modificada = false;
        f.PartidaModificada += (_, _) => modificada = true;
        f.Shown += (_, _) =>
        {
            f.Elegir(ids);
            f.SacarElegidos();
        };
        f.ShowDialog(owner);
        return modificada;
    }

    /// <summary>La entrada «Abrir carpeta del banco» del menú Herramientas (parche 0117): abre la carpeta en el Explorador y, si no puede, lo dice.</summary>
    public static void AbrirCarpetaDelBanco(IWin32Window? owner)
    {
        BancoEscritorio.Preparar();
        var carpeta = BancoEscritorio.CarpetaDelBanco();
        if (!BancoEscritorio.AbrirCarpeta(carpeta))
            MessageBox.Show(owner, BancoTextos.CarpetaNoAbre(carpeta), "Pokekeep", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static FormBanco Crear(SaveFile? sav, BancoPokemon? banco)
    {
        banco ??= BancoEscritorio.Abrir();
        var f = new FormBanco(sav, GameInfo.Strings, banco);
        f.PartidaModificada += (_, _) => HerramientasEscritorio.AlModificarLaPartida?.Invoke();
        return f;
    }
}
