// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>
/// I-06 (auditoría de diciembre): las cajas con nombre del banco en la pantalla. «Caja: todas» junto al orden elige qué caja se ve (o «sin caja»); con una caja a la vista, su tarjeta deja cambiarle el nombre o
/// borrarla (sus Pokémon se quedan, sin caja). Lo elegido se mete en una caja desde «Más acciones», con el mismo campo y chips que las etiquetas; si la caja no existe, se crea.
/// </summary>
public sealed partial class BancoViewModel
{
    public string TextoCaja => TextosBanco.FiltroCaja(_filtro.Caja);
    public bool HayCajaElegida => !string.IsNullOrEmpty(_filtro.Caja);
    public string ResumenCaja => HayCajaElegida ? TextosBanco.CajaResumen(_filtro.Caja!, Banco.Activas.Count(e => string.Equals(e.Caja, _filtro.Caja, StringComparison.CurrentCultureIgnoreCase))) : string.Empty;
    public IReadOnlyList<string> CajasExistentes => [.. Banco.Cajas().Select(c => c.Caja)];
    public bool HayCajasExistentes => CajasExistentes.Count > 0;
    /// <summary>El chip «Caja» solo sale cuando hay alguna caja (o se está viendo una): en un banco sin cajas solo empujaría la lista. La primera se crea desde «Más acciones».</summary>
    public bool VeChipCaja => HayCajasExistentes || _filtro.Caja is not null;

    [ObservableProperty] private string _cajaTexto = string.Empty;
    [ObservableProperty] private string _nuevoNombreCaja = string.Empty;

    private void NotificarCajas()
    {
        foreach (var n in new[] { nameof(TextoCaja), nameof(HayCajaElegida), nameof(ResumenCaja), nameof(CajasExistentes), nameof(HayCajasExistentes), nameof(VeChipCaja) }) OnPropertyChanged(n);
    }

    /// <summary>Elige qué caja se ve: todas, sin caja o una con nombre (con cuántos tiene cada una).</summary>
    [RelayCommand]
    public void ElegirCaja()
    {
        var cajas = Banco.Cajas();
        var o = new List<OpcionSelector> { new(0, TextosBanco.CualquierCaja), new(1, TextosBanco.SinCajaOpcion, TextosBanco.Cantidad(Banco.CantidadSinCaja)) };
        for (var i = 0; i < cajas.Count; i++) o.Add(new OpcionSelector(i + 2, cajas[i].Caja, TextosBanco.Cantidad(cajas[i].Cantidad)));
        var actual = _filtro.Caja is null ? 0 : _filtro.Caja.Length == 0 ? 1 : cajas.ToList().FindIndex(c => string.Equals(c.Caja, _filtro.Caja, StringComparison.CurrentCultureIgnoreCase)) + 2;
        Contexto.AbrirHoja(new SelectorHojaViewModel(TextosBanco.ElegirCaja, o, actual, op => VerCaja(op.Id switch { 0 => null, 1 => FiltroBanco.SinCaja, _ => cajas[op.Id - 2].Caja }), TextosBanco.Buscar));
    }

    /// <summary>Enseña esa caja (null: todas; <see cref="FiltroBanco.SinCaja"/>: las que no tienen).</summary>
    public void VerCaja(string? caja)
    {
        _filtro = _filtro with { Caja = caja };
        NuevoNombreCaja = caja ?? string.Empty;
        Refiltrar();
    }

    [RelayCommand]
    public void UsarCaja(string? caja) { if (!string.IsNullOrWhiteSpace(caja)) CajaTexto = caja; }

    [RelayCommand]
    public void MeterEnCaja()
    {
        var e = Elegidas; var c = BancoPokemon.LimpiarCaja(CajaTexto);
        if (e.Count == 0) { Avisar(TextosBanco.ElegirAntes, false); return; }
        if (c.Length == 0) { Avisar(TextosBanco.EscribeNombreCaja, false); return; }
        var ids = e.Select(x => x.Id).ToList();
        var nueva = !Banco.Cajas().Any(x => string.Equals(x.Caja, c, StringComparison.CurrentCultureIgnoreCase));
        Escribir(() => (nueva ? Banco.CrearCaja(c) : null) ?? Banco.MoverACaja(ids, c), fallo =>
        {
            if (fallo is not null) { Avisar(fallo, false); Refrescar(); return; }
            CajaTexto = string.Empty;
            Refrescar();
            Avisar(TextosBanco.MetidosEnCaja(Banco.Cajas().First(x => string.Equals(x.Caja, c, StringComparison.CurrentCultureIgnoreCase)).Caja, e.Count, nueva), true);
        });
    }

    [RelayCommand]
    public void SacarDeSuCaja()
    {
        var e = Elegidas;
        if (e.Count == 0) { Avisar(TextosBanco.ElegirAntes, false); return; }
        var ids = e.Select(x => x.Id).ToList();
        Escribir(() => Banco.MoverACaja(ids, null), fallo =>
        {
            if (fallo is not null) { Avisar(TextosBanco.FalloAlGuardar(fallo), false); return; }
            Refrescar();
            Avisar(TextosBanco.SacadosDeSuCaja(e.Count), true);
        });
    }

    [RelayCommand]
    public void RenombrarCaja()
    {
        if (!HayCajaElegida) return;
        var vieja = _filtro.Caja!; var nueva = BancoPokemon.LimpiarCaja(NuevoNombreCaja);
        Escribir(() => Banco.RenombrarCaja(vieja, nueva), fallo =>
        {
            if (fallo is not null) { Avisar(fallo, false); return; }
            VerCaja(nueva);
            Refrescar();
            Avisar(TextosBanco.CajaRenombrada(nueva), true);
        });
    }

    [RelayCommand]
    public void BorrarCaja()
    {
        if (!HayCajaElegida) return;
        var caja = _filtro.Caja!;
        var n = Banco.Activas.Count(e => string.Equals(e.Caja, caja, StringComparison.CurrentCultureIgnoreCase));
        Contexto.AbrirHoja(new ConfirmarHojaViewModel(TextosBanco.BorrarCajaTitulo, [TextosBanco.BorrarCajaTexto(caja, n)], TextosBanco.BorrarCajaConfirmar, () => BorrarCajaConfirmado(caja), destructiva: true));
    }

    public void BorrarCajaConfirmado(string caja)
    {
        Escribir(() => Banco.BorrarCaja(caja), fallo =>
        {
            if (fallo is not null) { Avisar(fallo, false); return; }
            VerCaja(null);
            Refrescar();
            Avisar(TextosBanco.CajaBorrada(caja), true);
        });
    }
}
