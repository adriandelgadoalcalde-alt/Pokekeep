// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using CommunityToolkit.Mvvm.Input;
using Pokekeep.Mobile.Ui.Buscador;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>«¿Dónde se edita…?» y el progreso hacia el 100 % (1.3.0): las entradas reales de la interfaz están en la página Partida y en el menú Más.</summary>
public sealed partial class ShellViewModel
{
    /// <summary>Lleva la Shell a una página de la barra de abajo (cierra lo que hubiera encima).</summary>
    public void IrADestino(Destino destino)
    {
        CerrarHoja(); if (Editando) CerrarEditor();
        NavegarDestino(destino);
    }

    /// <summary>Abre un editor de la partida (por su id) y, si se pide, su pestaña; false si no aplica a este guardado.</summary>
    public bool AbrirEditorDePartida(string id, string? pestana)
    {
        IrADestino(Destino.Partida);
        PartidaVm.Editor = null;
        if (!PartidaVm.AbrirEditor(id)) return false;
        if (pestana is not null) PartidaVm.Editor?.IrAPestana(pestana);
        return true;
    }

    /// <summary>La hoja con el buscador «¿Dónde se edita…?»: escribes una cosa del juego y te lleva a su editor o a su fila de «Hacia el 100 %».</summary>
    [RelayCommand]
    public void AbrirDondeSeEdita()
    {
        if (Sesion is null) { Informar(IdiomaInterfaz.T("Donde.SinPartida"), "aviso", "CircleAlert"); return; }
        var indice = DondeSeEdita.Indice(this);
        var opciones = indice.Select((e, i) => new OpcionSelector(i, e.Titulo, e.Detalle, Claves: e.Claves)).ToList();
        AbrirHoja(new SelectorHojaViewModel(IdiomaInterfaz.T("Donde.Titulo"), opciones, -1, o => indice[o.Id].Ir(), marcadorBusqueda: IdiomaInterfaz.T("Donde.Marcador"),
            actualizarOpciones: () => [.. DondeSeEdita.Indice(this).Select((e, i) => new OpcionSelector(i, e.Titulo, e.Detalle, Claves: e.Claves))], tituloActual: () => IdiomaInterfaz.T("Donde.Titulo")));
    }
}
