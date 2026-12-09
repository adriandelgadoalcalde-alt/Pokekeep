// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pokekeep.Mobile.Ui.Ajustes;
using Pokekeep.Mobile.Ui.Guardados;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>Un emulador en la lista del asistente: qué archivo buscar, dónde está de verdad y por dónde se abre el selector.</summary>
public sealed partial class FilaEmulador(EmuladorAndroid emulador, bool instalado, string? recordada, Func<FilaEmulador, Task> abrir) : ObservableObject
{
    public EmuladorAndroid Emulador { get; } = emulador;
    public string Nombre => Emulador.Nombre;
    public string Consolas => Emulador.Consolas;
    public string Archivo => Emulador.Archivo;
    public string Donde => Emulador.Donde;
    public bool Instalado { get; } = instalado;
    /// <summary>Donde se abrió la última partida desde este emulador (gana a la carpeta conocida: es la que eligió el usuario).</summary>
    public string? Recordada { get; } = recordada;
    /// <summary>La pista para el selector: la recordada, o la carpeta conocida del emulador, o ninguna.</summary>
    public string? Inicial => Recordada ?? Emulador.CarpetaInicial;
    public bool HayRecordada => Recordada is not null;
    public string TextoBoton => Inicial is null ? IdiomaInterfaz.T("Emuladores.AbrirSelector") : IdiomaInterfaz.T("Emuladores.AbrirSuCarpeta");
    public string Accesible => IdiomaInterfaz.F("Emuladores.AbrirAccesible", Nombre);
    [RelayCommand] private Task Abrir() => abrir(this);
}

/// <summary>
/// I-01 (auditoría de dic-2026), el asistente de emuladores: elegir Eden, Azahar, melonDS, RetroArch, Dolphin… y que el selector del sistema se abra en su carpeta
/// de partidas, diciendo la verdad cuando Android no deja entrar (<c>Android/data</c>) y qué hacer entonces. La partida elegida se abre como cualquier otra y
/// su ubicación se recuerda para la próxima vez. Los instalados salen primero; el último usado, el primero de todos.
/// </summary>
public sealed partial class EmuladoresViewModel : PantallaMasViewModel
{
    private readonly Func<EmuladorAndroid, string?, Task<bool>> _abrir;

    /// <param name="abrir">Abre el selector con la pista dada y, si el usuario elige un archivo, recuerda su ubicación y lo abre; true si se abrió algo (lo hace la Shell).</param>
    public EmuladoresViewModel(Action volver, PreferenciasEmuladores preferencias, IReadOnlySet<string> instalados, Func<EmuladorAndroid, string?, Task<bool>> abrir) : base(volver)
    {
        _abrir = abrir;
        var ultimo = preferencias.Ultimo;
        Filas = [.. EmuladoresAndroid.Todos
            .Select((e, i) => (e, i, Instalado: e.Paquetes.Any(instalados.Contains)))
            .OrderByDescending(x => x.e.Id == ultimo).ThenByDescending(x => x.Instalado).ThenBy(x => x.i)
            .Select(x => new FilaEmulador(x.e, x.Instalado, preferencias.UbicacionDe(x.e.Id), AbrirFila))];
    }

    public override string Titulo => IdiomaInterfaz.T("Emuladores.Titulo");
    public string Introduccion => IdiomaInterfaz.T("Emuladores.Introduccion");
    public IReadOnlyList<FilaEmulador> Filas { get; }
    public bool HayInstalados => Filas.Any(f => f.Instalado);

    private async Task AbrirFila(FilaEmulador fila) => await _abrir(fila.Emulador, fila.Inicial);
}
