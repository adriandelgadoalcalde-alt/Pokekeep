// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Cajas;

/// <summary>
/// I-14 (auditoría de diciembre; PKHeX #4585): órdenes de caja propios que se guardan y se repiten con un toque, de varios criterios a la vez («por especie y, dentro de cada especie, por nivel de mayor a menor»).
/// Se guardan en <c>ordenes-caja.json</c> de la carpeta de preferencias; sin carpeta (pruebas, o un anfitrión sin ella) viven solo mientras la app está abierta.
/// Desde la 1.4.0 la lista y su archivo son <see cref="OrdenesCajaAlmacen"/> (compartido con el escritorio); aquí quedan los textos de Android. Los tipos <see cref="CriterioOrden"/> y <see cref="OrdenGuardado"/> también son de allí.
/// </summary>
public sealed class OrdenesCaja(string? carpeta)
{
    public const int MaxCriterios = OrdenesCajaAlmacen.MaxCriterios;
    public const int MaxOrdenes = OrdenesCajaAlmacen.MaxOrdenes;
    private readonly OrdenesCajaAlmacen _almacen = new(carpeta);

    public IReadOnlyList<OrdenGuardado> Lista => _almacen.Lista;

    /// <summary>Guarda un orden nuevo. Devuelve null o el motivo por el que no se guarda.</summary>
    public string? Guardar(OrdenGuardado orden) => Motivo(_almacen.Guardar(orden));

    public string? Borrar(string nombre) => Motivo(_almacen.Borrar(nombre));

    private static string? Motivo(ResultadoOrden r) => r.Error switch
    {
        ErrorOrden.Ninguno => null,
        ErrorOrden.Criterios => IdiomaInterfaz.F("OrdenesCaja.Criterios", MaxCriterios),
        ErrorOrden.YaExiste => IdiomaInterfaz.T("OrdenesCaja.YaExiste"),
        ErrorOrden.Demasiados => IdiomaInterfaz.F("OrdenesCaja.Demasiados", MaxOrdenes),
        _ => IdiomaInterfaz.F("OrdenesCaja.NoSeGuarda", r.Detalle ?? string.Empty),
    };
}
