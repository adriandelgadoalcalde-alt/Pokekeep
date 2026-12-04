// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.ViewModels
{
    /// <summary>
    /// Una página con pestañas (o carriles de chips que hacen de pestañas) por las que se pasa deslizando a izquierda o derecha (gestos de la 1.3.0). La Shell pregunta por la que está a la vista
    /// (<see cref="ShellViewModel.PestanasAlAlcance"/>) y el detector de gestos llama a <see cref="IrAPestana"/>; los botones de siempre siguen ahí, el gesto es un atajo y no el único camino.
    /// </summary>
    public interface IPestanasDeslizables
    {
        /// <summary>Posición de la pestaña activa (0 = la primera); -1 si no se puede saber.</summary>
        int IndicePestana { get; }
        int CantidadPestanas { get; }
        /// <summary>Activa la pestaña de ese índice; false si no existe o no se puede ahora.</summary>
        bool IrAPestana(int indice);
    }

    public sealed partial class EditorViewModel : IPestanasDeslizables
    {
        int IPestanasDeslizables.IndicePestana => PestanaActual is null ? -1 : Pestanas.IndexOf(PestanaActual);
        int IPestanasDeslizables.CantidadPestanas => Pestanas.Count;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= Pestanas.Count) return false; SeleccionarPestana(Pestanas[indice]); return true; }
    }

    public sealed partial class EditorPartidaViewModel : IPestanasDeslizables
    {
        int IPestanasDeslizables.IndicePestana => Actual is null ? -1 : Pestanas.IndexOf(Actual);
        int IPestanasDeslizables.CantidadPestanas => Pestanas.Count;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= Pestanas.Count) return false; Actual = Pestanas[indice]; return true; }
    }

    public sealed partial class MochilaViewModel : IPestanasDeslizables
    {
        int IPestanasDeslizables.IndicePestana => Actual is null ? -1 : Bolsillos.IndexOf(Actual);
        int IPestanasDeslizables.CantidadPestanas => ConMochila ? Bolsillos.Count : 0;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= Bolsillos.Count) return false; Actual = Bolsillos[indice]; return true; }
    }

    public sealed partial class EventosViewModel : IPestanasDeslizables
    {
        int IPestanasDeslizables.IndicePestana { get { if (Actual is null) return -1; for (var i = 0; i < Paginas.Count; i++) if (ReferenceEquals(Paginas[i], Actual)) return i; return -1; } }
        int IPestanasDeslizables.CantidadPestanas => Paginas.Count;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= Paginas.Count) return false; Ir(Paginas[indice]); return true; }
    }
}

namespace Pokekeep.Mobile.Ui.Herramientas.BaseDatosPkm
{
    using Pokekeep.Mobile.Ui.ViewModels;

    public sealed partial class BaseDatosPkmViewModel : IPestanasDeslizables
    {
        private static readonly string[] OrdenPestanas = ["general", "avanzado", "opciones", "ajustes"];
        int IPestanasDeslizables.IndicePestana => Array.IndexOf(OrdenPestanas, Pestana);
        int IPestanasDeslizables.CantidadPestanas => OrdenPestanas.Length;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= OrdenPestanas.Length) return false; VerPestana(OrdenPestanas[indice]); return true; }
    }
}

namespace Pokekeep.Mobile.Ui.Herramientas.Encuentros
{
    using Pokekeep.Mobile.Ui.ViewModels;

    public sealed partial class EncuentrosViewModel : IPestanasDeslizables
    {
        private static readonly string[] OrdenPestanas = ["general", "avanzado", "criterios", "ajustes"];
        int IPestanasDeslizables.IndicePestana => Array.IndexOf(OrdenPestanas, Pestana);
        int IPestanasDeslizables.CantidadPestanas => OrdenPestanas.Length;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= OrdenPestanas.Length) return false; VerPestana(OrdenPestanas[indice]); return true; }
    }
}

namespace Pokekeep.Mobile.Ui.Herramientas.RegalosDb
{
    using Pokekeep.Mobile.Ui.ViewModels;

    public sealed partial class RegalosDbViewModel : IPestanasDeslizables
    {
        private static readonly string[] OrdenPestanas = ["general", "avanzado", "ajustes"];
        int IPestanasDeslizables.IndicePestana => Array.IndexOf(OrdenPestanas, Pestana);
        int IPestanasDeslizables.CantidadPestanas => OrdenPestanas.Length;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= OrdenPestanas.Length) return false; VerPestana(OrdenPestanas[indice]); return true; }
    }
}

namespace Pokekeep.Mobile.Ui.Herramientas.ListaCarpetas
{
    using Pokekeep.Mobile.Ui.ViewModels;

    public sealed partial class ListaCarpetasViewModel : IPestanasDeslizables
    {
        private static readonly string[] OrdenPestanas = [Reciente, Copias, CarpetasPestana];
        int IPestanasDeslizables.IndicePestana => Array.IndexOf(OrdenPestanas, Pestana);
        int IPestanasDeslizables.CantidadPestanas => OrdenPestanas.Length;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (indice < 0 || indice >= OrdenPestanas.Length || Ocupado) return false; _ = VerPestana(OrdenPestanas[indice]); return true; }
    }
}

namespace Pokekeep.Mobile.Ui.Herramientas.Banco
{
    using Pokekeep.Mobile.Ui.ViewModels;

    public sealed partial class BancoViewModel : IPestanasDeslizables
    {
        private static readonly ModoBanco[] OrdenModos = [ModoBanco.Pokemon, ModoBanco.Papelera, ModoBanco.Duplicados, ModoBanco.Progreso];
        int IPestanasDeslizables.IndicePestana => VePestanas ? Array.IndexOf(OrdenModos, Modo) : -1;
        int IPestanasDeslizables.CantidadPestanas => VePestanas ? OrdenModos.Length : 0;
        bool IPestanasDeslizables.IrAPestana(int indice) { if (!VePestanas || indice < 0 || indice >= OrdenModos.Length) return false; Modo = OrdenModos[indice]; return true; }
    }
}
