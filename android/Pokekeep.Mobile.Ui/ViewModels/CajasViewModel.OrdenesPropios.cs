// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Cajas;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>
/// I-14: «Tus órdenes» dentro de «Ordenar». Se crean eligiendo hasta tres criterios seguidos (cada uno con su «orden inverso»), se guardan con el nombre de sus criterios y se aplican con un toque,
/// como cualquier otra ordenación: con confirmación, sobre la caja o todas, y con un solo «Deshacer».
/// </summary>
public partial class CajasViewModel
{
    private OrdenesCaja? _ordenesPropios;
    public OrdenesCaja OrdenesPropios => _ordenesPropios ??= new OrdenesCaja(_anfitrion?.CarpetaPreferenciasInterfaz);

    private SeccionHoja SeccionOrdenesPropios(InterruptorHoja todas)
    {
        var filas = OrdenesPropios.Lista
            .Select(o => new EntradaHoja(o.Nombre, IdiomaInterfaz.P("OrdenesCaja.Descripcion", o.Criterios.Count), "ListChecks", () => ConfirmarOrden(o, todas.Activo)))
            .ToList();
        filas.Add(new EntradaHoja(IdiomaInterfaz.T("OrdenesCaja.Crear"), IdiomaInterfaz.F("OrdenesCaja.CrearDescripcion", OrdenesCaja.MaxCriterios), "Plus", () => CrearOrden([])));
        if (OrdenesPropios.Lista.Count > 0)
            filas.Add(new EntradaHoja(IdiomaInterfaz.T("OrdenesCaja.Borrar"), IdiomaInterfaz.T("OrdenesCaja.BorrarDescripcion"), "Trash2", AbrirBorrarOrden, Destructiva: true));
        return new SeccionHoja(IdiomaInterfaz.T("OrdenesCaja.Titulo"), filas);
    }

    /// <summary>Un paso de «Crear un orden propio»: elige el criterio siguiente, o guarda los que ya hay.</summary>
    public void CrearOrden(IReadOnlyList<CriterioOrden> elegidos)
    {
        var invertir = new InterruptorHoja(IdiomaInterfaz.T("Cajas.OrdenInverso"), IdiomaInterfaz.T("Cajas.MayorMenorReves"));
        // Un criterio ya elegido no se repite, ni tampoco su pareja «inversa» del menú (especie e inversa, nivel bajo y alto): ordenaría por lo mismo.
        var ya = elegidos.SelectMany(c => new[] { c.Tipo, Pareja(c.Tipo) }).ToHashSet();
        var filas = new List<EntradaHoja>();
        if (elegidos.Count > 0)
            filas.Add(new EntradaHoja(IdiomaInterfaz.T("OrdenesCaja.Guardar"), MenuCaja.NombreOrden(elegidos), "Save", () => GuardarOrden(elegidos)));
        // El aleatorio no sirve en un orden que se repite: desordenaría lo que deciden los demás criterios.
        foreach (var e in MenuCaja.CriteriosPosibles().Where(e => !ya.Contains(e.Tipo) && e.Tipo != BoxManipType.SortRandom))
        {
            var entrada = e;
            filas.Add(new EntradaHoja(e.Titulo, e.Descripcion, "ArrowUpDown", () =>
            {
                IReadOnlyList<CriterioOrden> siguientes = [.. elegidos, new CriterioOrden(entrada.Tipo, invertir.Activo)];
                if (siguientes.Count >= OrdenesCaja.MaxCriterios) GuardarOrden(siguientes);
                else CrearOrden(siguientes);
            }));
        }
        var titulo = IdiomaInterfaz.F("OrdenesCaja.Paso", elegidos.Count + 1, OrdenesCaja.MaxCriterios);
        var subtitulo = elegidos.Count == 0 ? IdiomaInterfaz.T("OrdenesCaja.PrimeroManda") : IdiomaInterfaz.F("OrdenesCaja.DeMomento", MenuCaja.NombreOrden(elegidos));
        Action volver = elegidos.Count == 0 ? () => AbrirCategoriaManip(CategoriaCaja.Ordenar) : () => CrearOrden([.. elegidos.Take(elegidos.Count - 1)]);
        Mostrar(new MenuHojaViewModel(titulo, [new SeccionHoja(null, filas)], subtitulo, [invertir], volver: volver));
    }

    private static BoxManipType Pareja(BoxManipType t) => t switch
    {
        BoxManipType.SortSpecies => BoxManipType.SortSpeciesReverse,
        BoxManipType.SortSpeciesReverse => BoxManipType.SortSpecies,
        BoxManipType.SortLevel => BoxManipType.SortLevelReverse,
        BoxManipType.SortLevelReverse => BoxManipType.SortLevel,
        _ => t,
    };

    private void GuardarOrden(IReadOnlyList<CriterioOrden> criterios)
    {
        var orden = new OrdenGuardado(MenuCaja.NombreOrden(criterios), criterios);
        var error = OrdenesPropios.Guardar(orden);
        AbrirCategoriaManip(CategoriaCaja.Ordenar);
        Resultado(error is null ? InformeOperacion.Ok(IdiomaInterfaz.F("OrdenesCaja.Guardado", OrdenesPropios.Lista[^1].Nombre), 0) : InformeOperacion.Falla(TipoResultado.SinCambios, error), conDeshacer: false);
    }

    private void ConfirmarOrden(OrdenGuardado orden, bool todas)
    {
        var detalle = $"{orden.Nombre} · {(todas ? IdiomaInterfaz.T("Cajas.TodasCajas2") : NombreCaja)}.";
        var prompt = todas ? MessageStrings.MsgSaveBoxSortAll : MessageStrings.MsgSaveBoxSortCurrent;
        Mostrar(new ConfirmarHojaViewModel(orden.Nombre, [string.IsNullOrWhiteSpace(prompt) ? IdiomaInterfaz.T("Cajas.Continuar") : prompt, detalle, IdiomaInterfaz.T("Cajas.PuedesDeshacerloDeshacer")], IdiomaInterfaz.T("Editor.Aplicar"), () => _ = EjecutarOrdenAsync(orden, todas)));
    }

    private async Task EjecutarOrdenAsync(OrdenGuardado orden, bool todas)
    {
        var espera = new TrabajandoHojaViewModel(orden.Nombre, IdiomaInterfaz.T("Cajas.AplicandoEstoPuedeTardar"));
        Mostrar(espera);
        ResultadoManip r;
        try { r = await MenuCaja.EjecutarOrdenAsync(orden, Caja, todas); }
        catch (Exception ex) { r = new ResultadoManip(InformeOperacion.Falla(TipoResultado.Fallo, IdiomaInterfaz.T("Editor.PodidoAplicar") + ex.GetType().Name + IdiomaInterfaz.T("Cajas.CambiadoNada")), Caja, Caja); }
        Ocultar();
        Resultado(r.Informe);
    }

    private void AbrirBorrarOrden()
    {
        var filas = OrdenesPropios.Lista.Select(o => new EntradaHoja(o.Nombre, IdiomaInterfaz.P("OrdenesCaja.Descripcion", o.Criterios.Count), "Trash2", () =>
            Mostrar(new ConfirmarHojaViewModel(IdiomaInterfaz.T("OrdenesCaja.BorrarTitulo"), [IdiomaInterfaz.F("OrdenesCaja.BorrarConfirmar", o.Nombre)], IdiomaInterfaz.T("OrdenesCaja.BorrarBoton"), () =>
            {
                var error = OrdenesPropios.Borrar(o.Nombre);
                AbrirCategoriaManip(CategoriaCaja.Ordenar);
                Resultado(error is null ? InformeOperacion.Ok(IdiomaInterfaz.F("OrdenesCaja.Borrado", o.Nombre), 0) : InformeOperacion.Falla(TipoResultado.Fallo, error), conDeshacer: false);
            }, destructiva: true)), Destructiva: true)).ToList();
        Mostrar(new MenuHojaViewModel(IdiomaInterfaz.T("OrdenesCaja.Borrar"), [new SeccionHoja(null, filas)], IdiomaInterfaz.T("OrdenesCaja.BorrarSubtitulo"), volver: () => AbrirCategoriaManip(CategoriaCaja.Ordenar)));
    }
}
