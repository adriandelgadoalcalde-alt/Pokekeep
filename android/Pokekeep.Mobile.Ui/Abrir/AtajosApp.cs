// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Abrir;

/// <summary>Un atajo del icono: su id (el extra del Intent), sus textos corto y largo en el idioma de la interfaz y el nombre de su icono en los recursos de Android.</summary>
public sealed record AtajoApp(string Id, string Corto, string Largo, string Icono);

/// <summary>
/// Atajos del icono de la app (1.3.3, propuesta de la noche de fluidez): al mantener pulsado el icono de Pokekeep en el lanzador salen «Última partida», «Abrir partida»,
/// «Librería» y «Gestor de partidas», como en las apps del sistema. Aquí está qué hay y qué hace cada uno (<see cref="ViewModels.ShellViewModel.EjecutarAtajoAsync"/>);
/// la plataforma solo los publica con estos textos y entrega el id pulsado a <see cref="EntradasExternas.PedirAtajo"/>.
/// </summary>
public static class AtajosApp
{
    public const string Ultima = "ultima", Abrir = "abrir", Libreria = "libreria", Gestor = "gestor";

    /// <summary>En el orden en que salen (Android enseña como mucho cuatro).</summary>
    public static IReadOnlyList<AtajoApp> Lista() =>
    [
        new(Ultima, IdiomaInterfaz.T("Atajos.Ultima"), IdiomaInterfaz.T("Atajos.Ultima.Largo"), "atajo_ultima"),
        new(Abrir, IdiomaInterfaz.T("Atajos.Abrir"), IdiomaInterfaz.T("Atajos.Abrir.Largo"), "atajo_abrir"),
        new(Libreria, IdiomaInterfaz.T("Atajos.Libreria"), IdiomaInterfaz.T("Atajos.Libreria.Largo"), "atajo_libreria"),
        new(Gestor, IdiomaInterfaz.T("Atajos.Gestor"), IdiomaInterfaz.T("Atajos.Gestor.Largo"), "atajo_gestor"),
    ];
}
