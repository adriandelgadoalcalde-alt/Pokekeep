// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using AutoLegalidad.Ui.Controls;
using PKHeX.Core;

namespace AutoLegalidad.Ui.Herramientas;

/// <summary>Pide una línea de texto (el nombre de una caja del banco).</summary>
public sealed class FormTextoBanco : FormularioPokekeep
{
    private readonly TextBox _texto = new() { Name = "TB_PokekeepBancoTexto", Dock = DockStyle.Top, Width = 360 };
    private readonly Button _aceptar = new() { Name = "B_PokekeepBancoTextoAceptar", Text = BancoTextos.Aceptar, AutoSize = true, DialogResult = DialogResult.OK };
    private readonly Button _cancelar = new() { Name = "B_PokekeepBancoTextoCancelar", Text = BancoTextos.Cancelar, AutoSize = true, DialogResult = DialogResult.Cancel };

    public FormTextoBanco(string titulo, string etiqueta, string inicial = "")
    {
        Name = "PokekeepBancoTexto";
        Text = titulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        AcceptButton = _aceptar;
        CancelButton = _cancelar;
        _texto.Text = inicial;
        _texto.MaxLength = BancoPokemon.MaxLargoCaja;
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Padding = new Padding(12) };
        raiz.Controls.Add(new Label { Text = etiqueta, AutoSize = true, MaximumSize = new Size(360, 0), Margin = new Padding(3, 3, 3, 8) });
        raiz.Controls.Add(_texto);
        var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0) };
        botones.Controls.Add(_cancelar);
        botones.Controls.Add(_aceptar);
        raiz.Controls.Add(botones);
        Controls.Add(raiz);
    }

    public string Valor => _texto.Text;
    public TextBox Texto => _texto;
}

/// <summary>Añadir etiquetas (separadas por comas) y quitar las que lleva lo elegido.</summary>
public sealed class FormEtiquetasBanco : FormularioPokekeep
{
    private readonly TextBox _anadir = new() { Name = "TB_PokekeepBancoEtiquetasAnadir", Dock = DockStyle.Top };
    private readonly CheckedListBox _quitar = new() { Name = "CLB_PokekeepBancoEtiquetasQuitar", CheckOnClick = true, IntegralHeight = false, Dock = DockStyle.Fill, Height = 120 };
    private readonly Button _aceptar = new() { Name = "B_PokekeepBancoEtiquetasAceptar", Text = BancoTextos.Aceptar, AutoSize = true, DialogResult = DialogResult.OK };
    private readonly Button _cancelar = new() { Name = "B_PokekeepBancoEtiquetasCancelar", Text = BancoTextos.Cancelar, AutoSize = true, DialogResult = DialogResult.Cancel };

    /// <param name="enUso">Las etiquetas que lleva alguno de los Pokémon elegidos.</param>
    public FormEtiquetasBanco(IReadOnlyList<string> enUso)
    {
        Name = "PokekeepBancoEtiquetas";
        Text = BancoTextos.EtiquetasTitulo;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        AcceptButton = _aceptar;
        CancelButton = _cancelar;
        foreach (var e in enUso) _quitar.Items.Add(e);
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Padding = new Padding(12) };
        raiz.Controls.Add(new Label { Text = BancoTextos.EtiquetasAnadir, AutoSize = true, MaximumSize = new Size(420, 0), Margin = new Padding(3, 3, 3, 8) });
        _anadir.Width = 420;
        raiz.Controls.Add(_anadir);
        raiz.Controls.Add(new Label { Text = enUso.Count == 0 ? BancoTextos.EtiquetasSinNinguna : BancoTextos.EtiquetasQuitar, AutoSize = true, MaximumSize = new Size(420, 0), Margin = new Padding(3, 8, 3, 8) });
        if (enUso.Count > 0)
        {
            _quitar.Size = new Size(420, 120);
            raiz.Controls.Add(_quitar);
        }
        var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0) };
        botones.Controls.Add(_cancelar);
        botones.Controls.Add(_aceptar);
        raiz.Controls.Add(botones);
        Controls.Add(raiz);
    }

    public TextBox Anadir => _anadir;
    public CheckedListBox QuitarLista => _quitar;
    public IReadOnlyList<string> EtiquetasAnadir => [.. _anadir.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
    public IReadOnlyList<string> EtiquetasQuitar => [.. _quitar.CheckedItems.Cast<string>()];
}

/// <summary>
/// Lo que pasará al sacar los Pokémon elegidos del banco a la partida abierta: cada uno ya convertido al formato de la partida, con el veredicto del Core, la casilla vacía que le toca (o por qué no se coloca) y los
/// avisos de compatibilidad. Nada se escribe hasta pulsar «Colocar en la partida».
/// </summary>
public sealed class FormSacarBanco : FormularioPokekeep
{
    private readonly Label _resumen = new() { Name = "L_PokekeepBancoSacarResumen", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 3, 8) };
    private readonly Label _ilegales = new() { Name = "L_PokekeepBancoSacarIlegales", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) };
    private readonly ListView _lista = new() { Name = "LV_PokekeepBancoSacar", View = View.Details, FullRowSelect = true, HideSelection = false, Dock = DockStyle.Fill, ShowItemToolTips = true };
    private readonly Button _colocar = new() { Name = "B_PokekeepBancoSacarColocar", Text = BancoTextos.SacarColocar, AutoSize = true, DialogResult = DialogResult.OK };
    private readonly Button _cancelar = new() { Name = "B_PokekeepBancoSacarCancelar", Text = BancoTextos.Cancelar, AutoSize = true, DialogResult = DialogResult.Cancel };

    public FormSacarBanco(PlanSacarBanco plan)
    {
        Plan = plan;
        Name = "PokekeepBancoSacar";
        Text = BancoTextos.SacarTitulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(760, 420);
        ClientSize = new Size(860, 480);
        AcceptButton = _colocar;
        CancelButton = _cancelar;

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _resumen.Text = plan.Bloqueo ?? BancoTextos.SacarResumen(plan.Colocables, plan.NoColocados, plan.CasillasLibres);
        _ilegales.Text = plan.Ilegales > 0 ? BancoTextos.SacarIlegales(plan.Ilegales) : string.Empty;
        _ilegales.Visible = plan.Ilegales > 0;
        raiz.Controls.Add(_resumen, 0, 0);
        _lista.Columns.Add(BancoTextos.SacarColPokemon, 200);
        _lista.Columns.Add(BancoTextos.SacarColDestino, 220);
        _lista.Columns.Add(BancoTextos.SacarColLegal, 120);
        _lista.Columns.Add(BancoTextos.SacarColAvisos, 280);
        AyudasFormulario.RepartirColumnas(_lista, 24, 26, 14, 36);
        foreach (var i in plan.Items)
        {
            var destino = i.Colocable ? i.DescripcionCasilla : BancoTextos.NoSeColoca + (i.Motivo is { Length: > 0 } m ? ": " + m : string.Empty);
            var legal = !i.Colocable ? "-" : i.Veredicto switch { EstadoLegalBanco.Legal => BancoTextos.Legal, EstadoLegalBanco.Ilegal => BancoTextos.Ilegal, _ => BancoTextos.SinAnalizar };
            var avisos = string.Join(" · ", i.Avisos);
            var fila = new ListViewItem([i.Nombre, destino, legal, avisos]) { Tag = i, ToolTipText = i.InformeLegal.Length > 0 ? i.InformeLegal : avisos };
            _lista.Items.Add(fila);
        }
        raiz.Controls.Add(_lista, 0, 1);
        raiz.Controls.Add(_ilegales, 0, 2);
        var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        botones.Controls.Add(_cancelar);
        botones.Controls.Add(_colocar);
        raiz.Controls.Add(botones, 0, 3);
        Controls.Add(raiz);
        _colocar.Enabled = plan.Aplicable;
        AyudasFormulario.AjustarAncho(raiz, _resumen, _ilegales);
    }

    public PlanSacarBanco Plan { get; }
    public ListView Lista => _lista;
    public Button Colocar => _colocar;
    public string TextoResumen => _resumen.Text;
}

/// <summary>Los Pokémon repetidos del banco: los idénticos (la misma copia guardada dos veces) y las versiones del mismo Pokémon. Mandar los sobrantes a la papelera solo toca los idénticos.</summary>
public sealed class FormDuplicadosBanco : FormularioPokekeep
{
    private readonly Label _ayuda = new() { Name = "L_PokekeepBancoDuplicadosAyuda", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 3, 8) };
    private readonly ListView _lista = new() { Name = "LV_PokekeepBancoDuplicados", View = View.Details, FullRowSelect = true, HideSelection = false, Dock = DockStyle.Fill, ShowGroups = true };
    private readonly Button _mandar = new() { Name = "B_PokekeepBancoDuplicadosMandar", AutoSize = true, DialogResult = DialogResult.OK };
    private readonly Button _cerrar = new() { Name = "B_PokekeepBancoDuplicadosCerrar", Text = BancoTextos.Cerrar, AutoSize = true, DialogResult = DialogResult.Cancel };

    public FormDuplicadosBanco(IReadOnlyList<GrupoDuplicados> grupos, Func<EntradaBanco, string> titulo)
    {
        Grupos = grupos;
        Sobrantes = [.. grupos.Where(g => g.Identicos).SelectMany(ModeloDuplicados.Sobrantes).Select(e => e.Id).Distinct()];
        Name = "PokekeepBancoDuplicados";
        Text = BancoTextos.DuplicadosTitulo;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        MinimumSize = new Size(720, 420);
        ClientSize = new Size(820, 480);
        CancelButton = _cerrar;

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _ayuda.Text = grupos.Count == 0 ? BancoTextos.DuplicadosNinguno : BancoTextos.DuplicadosExplicacion;
        raiz.Controls.Add(_ayuda, 0, 0);
        _lista.Columns.Add(BancoTextos.ColPokemon, 220);
        _lista.Columns.Add(BancoTextos.ColNivel, 60);
        _lista.Columns.Add(BancoTextos.ColJuego, 200);
        _lista.Columns.Add(BancoTextos.ColGuardado, 140);
        _lista.Columns.Add(BancoTextos.ColFavorito, 60);
        AyudasFormulario.RepartirColumnas(_lista, 32, 9, 28, 21, 10);
        var n = 0;
        foreach (var g in grupos)
        {
            n++;
            var grupo = new ListViewGroup(g.Identicos ? BancoTextos.GrupoIdenticos(g.Entradas.Count) : BancoTextos.GrupoVersiones(g.Entradas.Count)) { Name = "G" + n };
            _lista.Groups.Add(grupo);
            foreach (var e in g.Entradas)
                _lista.Items.Add(new ListViewItem([titulo(e), e.Nivel.ToString(), e.NombreJuego, e.Guardado.ToString("g"), e.Favorito ? BancoTextos.Favorito : string.Empty]) { Group = grupo, Tag = e });
        }
        raiz.Controls.Add(_lista, 0, 1);
        var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        botones.Controls.Add(_cerrar);
        botones.Controls.Add(_mandar);
        raiz.Controls.Add(botones, 0, 2);
        Controls.Add(raiz);
        _mandar.Text = BancoTextos.MandarSobrantes(Sobrantes.Count);
        _mandar.Enabled = Sobrantes.Count > 0;
        AyudasFormulario.AjustarAncho(raiz, _ayuda);
    }

    public IReadOnlyList<GrupoDuplicados> Grupos { get; }
    /// <summary>Los identificadores de las copias que sobran de los grupos de idénticos.</summary>
    public IReadOnlyList<string> Sobrantes { get; }
    public ListView Lista => _lista;
    public Button Mandar => _mandar;
}
