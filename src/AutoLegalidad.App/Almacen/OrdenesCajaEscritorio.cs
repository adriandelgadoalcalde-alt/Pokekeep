// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de «Órdenes propios» (I-14) en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class OrdenesCajaTextos
{
    public static string Menu => AppIdioma.T("Tus órdenes", "Your sort orders");
    public static string MenuAyuda => AppIdioma.T("Órdenes de varios criterios que guardaste: se aplican a la caja, o a todas con Mayús", "Sort orders with several criteria you saved: they apply to the box, or to all of them with Shift");
    public static string CrearOBorrar => AppIdioma.T("Crear o borrar órdenes…", "Create or delete sort orders…");
    public static string Titulo => AppIdioma.T("Tus órdenes de caja", "Your box sort orders");
    public static string Guardados => AppIdioma.T("Órdenes guardados", "Saved sort orders");
    public static string Crear => AppIdioma.T("Crear un orden propio", "Create your own sort order");
    public static string PrimeroManda => AppIdioma.T("El primero manda; los siguientes ordenan dentro de sus empates", "The first one wins; the next ones sort within its ties");
    public static string Criterio(int n, int de) => AppIdioma.F("Criterio {0} de {1}", "Criterion {0} of {1}", n, de);
    public static string Ninguno => AppIdioma.T("(ninguno)", "(none)");
    public static string AlRevesCasilla => AppIdioma.T("Al revés", "Reversed");
    public static string Guardar => AppIdioma.T("Guardar este orden", "Save this sort order");
    public static string Borrar => AppIdioma.T("Borrar el seleccionado", "Delete the selected one");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string SinOrdenes => AppIdioma.T("Aún no tienes ninguno.", "You have none yet.");
    public static string AlReves(string t) => AppIdioma.F("{0} (al revés)", "{0} (reversed)", t);
    public static string Descripcion(int n) => n == 1 ? AppIdioma.T("Tu orden con 1 criterio", "Your order with 1 criterion") : AppIdioma.F("Tu orden con {0} criterios", "Your order with {0} criteria", n);
    public static string Guardado(string nombre) => AppIdioma.F("Guardado «{0}». Lo tienes en «Tus órdenes».", "Saved “{0}”. You'll find it in “Your sort orders”.", nombre);
    public static string Borrado(string nombre) => AppIdioma.F("Borrado «{0}»", "Deleted “{0}”", nombre);
    public static string ConfirmarBorrar(string nombre) => AppIdioma.F("¿Borrar «{0}»? Las cajas se quedan como están.", "Delete “{0}”? The boxes stay as they are.", nombre);
    public static string NoEnEstaPartida => AppIdioma.T("Este orden usa un criterio que esta partida no admite", "This sort order uses a criterion this save doesn't support");
    public static string Motivo(ResultadoOrden r) => r.Error switch
    {
        ErrorOrden.Ninguno => string.Empty,
        ErrorOrden.Criterios => AppIdioma.F("Un orden tiene de 1 a {0} criterios", "A sort order has 1 to {0} criteria", OrdenesCajaAlmacen.MaxCriterios),
        ErrorOrden.YaExiste => AppIdioma.T("Ya tienes un orden con esos criterios", "You already have a sort order with those criteria"),
        ErrorOrden.Demasiados => AppIdioma.F("Caben {0} órdenes; borra alguno antes", "There's room for {0} sort orders; delete one first", OrdenesCajaAlmacen.MaxOrdenes),
        _ => AppIdioma.F("No se pudo guardar: {0}", "Couldn't save it: {0}", r.Detalle ?? string.Empty),
    };
}

/// <summary>
/// I-14 en el escritorio (1.4.0): órdenes de caja propios de varios criterios. La lista y su archivo son los de Android (<see cref="OrdenesCajaAlmacen"/>) y el recorrido, también
/// (<see cref="OrdenCajaPropio.Aplicar"/>). Aquí se envuelve cada orden guardado en una manipulación del Core (<see cref="IBoxManip"/>) para que el menú de caja de PKHeX lo ejecute con lo que ya
/// hace para cualquier ordenación: confirmar, comprobar casillas protegidas, aplicar a la caja o a todas y refrescar la vista.
/// </summary>
public static class OrdenesCajaEscritorio
{
    private static OrdenesCajaAlmacen? _almacen;

    /// <summary>La lista de órdenes del usuario, en <c>ordenes-caja.json</c> junto al programa (como el resto de ajustes de PKHeX).</summary>
    public static OrdenesCajaAlmacen Almacen => _almacen ??= new OrdenesCajaAlmacen(Portable.PortableMode.Root);

    /// <summary>Para las pruebas: otra carpeta (o ninguna: solo en memoria).</summary>
    public static void UsarCarpeta(string? carpeta) => _almacen = new OrdenesCajaAlmacen(carpeta);

    /// <summary>«Especie › Nivel (al revés)»: el nombre de un orden propio a partir de los títulos del menú de caja.</summary>
    public static string Nombre(IEnumerable<CriterioOrden> criterios, Func<BoxManipType, string> titulo)
        => string.Join(" › ", criterios.Select(c => c.Invertir ? OrdenesCajaTextos.AlReves(titulo(c.Tipo)) : titulo(c.Tipo)));

    /// <summary>La manipulación que el menú de caja ejecuta para este orden. Es <see langword="null"/> si esta partida no admite alguno de sus criterios.</summary>
    public static IBoxManip? Manipulacion(SaveFile sav, OrdenGuardado orden)
        => OrdenCajaPropio.Admite(sav, orden) ? new ManipOrden(orden, OrdenCajaPropio.CriteriosPosibles(sav).First(p => p.Type == orden.Criterios[0].Tipo)) : null;

    private sealed record ManipOrden : BoxManipBase
    {
        private readonly OrdenGuardado _orden;
        private readonly IBoxManip _primera;

        public ManipOrden(OrdenGuardado orden, IBoxManip primera) : base(primera.Type, primera.Usable)
        {
            _orden = orden;
            _primera = primera;
        }

        // Los mensajes de la primera ordenación (confirmación, éxito y fallo), como en Android.
        public override string GetPrompt(bool all) => _primera.GetPrompt(all);
        public override string GetFail(bool all) => _primera.GetFail(all);
        public override string GetSuccess(bool all) => _primera.GetSuccess(all);

        public override int Execute(SaveFile sav, BoxManipParam param)
            => OrdenCajaPropio.Aplicar(sav, _orden, param.Start, param.Stop);
    }
}
