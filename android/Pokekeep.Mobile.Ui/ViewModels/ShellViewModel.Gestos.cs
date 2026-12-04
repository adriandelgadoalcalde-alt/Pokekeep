// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Cajas;
using Pokekeep.Mobile.Ui.Design;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>
/// Gestos de navegación de toda la app (1.3.0): la Shell sabe en qué página y con qué abierto está el usuario, y por eso es quien dice qué gestos valen ahora (<see cref="ContextoDeGestos"/>) y quien los
/// ejecuta (<see cref="EjecutarGesto"/>). El detector de la vista (<c>DetectorGestos</c>) solo traduce el dedo; la decisión matemática está en <see cref="GestoNavegacion"/>. Cada gesto hace exactamente lo que el botón
/// equivalente de siempre: Atrás es <see cref="Atras"/>, cerrar la hoja es el velo, las pestañas son sus botones.
/// </summary>
public sealed partial class ShellViewModel
{
    /// <summary>El modo de las cajas (arrastre, colocar, selección, búsqueda) manda sobre cualquier gesto de página: los dedos son suyos.</summary>
    private bool CajasEnModo => Cajas is { } c && (c.Arrastrando || c.Colocando || c.Seleccionando || c.Buscando);

    /// <summary>Hay algo que cerrar con «Atrás»: una hoja, una pantalla, el editor, los registros, una página que no es la de inicio o un modo de las cajas. En la página de inicio sin nada abierto el gesto no hace nada (no saca de la app).</summary>
    public bool PuedeVolverConGesto => Hoja is not null || Pantalla is not null || Editando || ViendoRegistros || Destino != Destino.Pokemon || CajasEnModo;

    /// <summary>Estamos en una de las cinco páginas de la barra de abajo, sin editor, pantalla, hoja ni subpágina de Partida encima.</summary>
    public bool EnPaginaPrincipal => Hoja is null && Pantalla is null && !Editando && !ViendoRegistros && !CajasEnModo && (Destino != Destino.Partida || PartidaVm.EnMenu);

    /// <summary>Las pestañas de lo que está a la vista (editor de Pokémon, editor de la partida, herramienta, Mochila, Eventos), o null si no hay.</summary>
    public IPestanasDeslizables? PestanasAlAlcance
    {
        get
        {
            if (Hoja is not null) return null;
            if (Editando) return Editor;
            if (ViendoRegistros) return null;
            if (Pantalla is IPestanasDeslizables herramienta) return herramienta;
            if (Pantalla is not null) return null;
            return Destino switch
            {
                Destino.Mochila => MochilaVm,
                Destino.Partida => PartidaVm.Editor is { } e ? e : PartidaVm.Eventos,
                _ => null,
            };
        }
    }

    /// <summary>Lo que permite cada gesto ahora mismo, para <see cref="GestoNavegacion.Resolver"/>.</summary>
    public ContextoGesto ContextoDeGestos(ZonaGesto zona, bool empiezaEnBorde)
    {
        var pestanas = PestanasAlAlcance;
        return new ContextoGesto(
            Zona: zona,
            EmpiezaEnBorde: empiezaEnBorde,
            PuedeAtras: PuedeVolverConGesto,
            PuedeCerrarHoja: Hoja is { CierraConFondo: true },
            HayPestanas: pestanas is { CantidadPestanas: > 1 },
            HayEntidades: Editando && Editor is not null,
            HayDestinos: EnPaginaPrincipal);
    }

    /// <summary>Hace lo que dice el gesto. Devuelve true si cambió algo (entonces suena el toque háptico); false si no había a dónde ir.</summary>
    public bool EjecutarGesto(TipoGesto gesto)
    {
        switch (gesto)
        {
            case TipoGesto.Atras:
                return PuedeVolverConGesto && Atras();
            case TipoGesto.CerrarHoja:
                if (Hoja is not { CierraConFondo: true }) return false;
                Hoja = null;
                return true;
            case TipoGesto.PestanaAnterior or TipoGesto.PestanaSiguiente:
            {
                var direccion = GestoNavegacion.Direccion(gesto);
                if (PestanasAlAlcance is { } p && GestoNavegacion.Vecino(p.IndicePestana, p.CantidadPestanas, direccion) is var destino and >= 0 && p.IrAPestana(destino)) return true;
                // En la última (o primera) pestaña de una página principal, el mismo gesto sigue hacia la página vecina de la barra.
                return EnPaginaPrincipal && IrAlDestinoVecino(direccion);
            }
            case TipoGesto.EntidadAnterior or TipoGesto.EntidadSiguiente:
                return AbrirPokemonVecino(GestoNavegacion.Direccion(gesto));
            case TipoGesto.DestinoAnterior or TipoGesto.DestinoSiguiente:
                return EnPaginaPrincipal && IrAlDestinoVecino(GestoNavegacion.Direccion(gesto));
            default:
                return false;
        }
    }

    /// <summary>La página de la barra de abajo anterior (-1) o siguiente (+1); false si ya es la primera o la última (no da la vuelta).</summary>
    public bool IrAlDestinoVecino(int direccion)
    {
        var indice = GestoNavegacion.Vecino((int)Destino, Enum.GetValues<Destino>().Length, direccion);
        if (indice < 0) return false;
        NavegarDestino((Destino)indice);
        return true;
    }

    /// <summary>
    /// Pokémon vecino del que se está editando, en el mismo sitio (la misma caja o el equipo), saltando las casillas vacías. Si el borrador tiene cambios sin aplicar no se cambia: se avisa (nada se pierde en silencio).
    /// </summary>
    public bool AbrirPokemonVecino(int direccion)
    {
        if (Sesion is null || Cajas is null || Editor is not { } editor) return false;
        if (editor.HayCambios) { Informar(IdiomaInterfaz.T("Gestos.VecinoCambiosSinAplicar"), "aviso", "CircleAlert"); return false; }
        if (VecinoDeCasilla(editor.Casilla, direccion) is not { } casilla) return false;
        AbrirEditor(casilla, Sesion.Casillas.Leer(casilla));
        return true;
    }

    /// <summary>La casilla ocupada más cercana en esa dirección dentro de la misma caja o del equipo, o null si no hay (o la casilla no es de caja ni de equipo).</summary>
    public CasillaRef? VecinoDeCasilla(CasillaRef actual, int direccion)
    {
        if (Sesion is null) return null;
        var sav = Sesion.Guardado;
        var paso = Math.Sign(direccion);
        if (paso == 0) return null;
        int total; Func<int, CasillaRef> crear;
        switch (actual.Info)
        {
            case SlotInfoBox caja: total = sav.BoxSlotCount; crear = i => CasillaRef.Caja_(sav, caja.Box, i); break;
            case SlotInfoParty: total = sav.PartyCount; crear = CasillaRef.Equipo; break;
            default: return null;
        }
        for (var i = actual.Indice + paso; i >= 0 && i < total; i += paso)
        {
            var candidata = crear(i);
            if (Sesion.Casillas.Leer(candidata).Species != 0) return candidata;
        }
        return null;
    }
}
