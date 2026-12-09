// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using CommunityToolkit.Mvvm.ComponentModel;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.Partida.Formularios.Gen4;

namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>
/// Lo que el visor de una zona del Safari (<c>SafariArea4View</c>) necesita de su campo: el terreno que dibuja (el mapa del borrador), los 30 objetos y cuál está elegido, y qué hace pulsar una casilla. Todo se lee del BORRADOR del editor
/// (nunca de la partida): el visor enseña lo que se va a escribir. Pulsar llama a la misma función que usan las pruebas (<see cref="Safari4Edicion.Tocar"/>) y después deja que el editor relea los demás campos.
/// </summary>
public sealed class VisorSafariVm : ObservableObject
{
    private readonly EditorPartidaViewModel _ed;
    private readonly CampoPVm _campo;

    public VisorSafariVm(EditorPartidaViewModel ed, CampoPVm campo) { _ed = ed; _campo = campo; }

    public SafariZoneType4 Mapa { get; private set; }
    public SafariZoneObject4[] Objetos { get; } = new SafariZoneObject4[Safari4Edicion.Objetos];
    public SafariZonePlacement4[] Colocacion { get; } = new SafariZonePlacement4[Safari4Edicion.Objetos];
    /// <summary>Fila elegida, de 0 a 29.</summary>
    public int Elegida { get; private set; }

    /// <summary>El visor tiene que volver a pintarse.</summary>
    public event Action? Cambiado;

    /// <summary>Lee el borrador (mapa, objetos y fila elegida) y avisa al visor.</summary>
    public void Refrescar()
    {
        var c = _ed.Modelo.Ctx;
        var v = _campo.Def.Visor!;
        Mapa = (SafariZoneType4)Math.Clamp((int)c.Entero(v.Mapa), 0, Safari4Edicion.Mapas - 1);
        var bytes = Safari4Edicion.Bytes(c, _campo.Def.Id);
        Array.Copy(Safari4Edicion.Lista(bytes), Objetos, Objetos.Length);
        SafariZoneMap4.Evaluate(Mapa, Objetos, Colocacion);
        Elegida = (int)Math.Clamp(c.Entero(v.Seleccion), 1, Safari4Edicion.Objetos) - 1;
        Cambiado?.Invoke();
    }

    /// <summary>Pulsar la casilla (x, z). Devuelve el motivo si no se pudo (la zona ya tiene 30 objetos).</summary>
    public string? Tocar(int x, int z)
    {
        var motivo = Safari4Edicion.Tocar(_ed.Modelo, _campo.Def, x, z);
        _campo.Error = motivo;
        _ed.AlCambiar(_campo);
        return motivo;
    }

    /// <summary>La fila (de 0 a 29) que se ve en la casilla, o -1.</summary>
    public int Buscar(int x, int z)
    {
        for (var k = Objetos.Length - 1; k >= 0; k--)
        {
            var o = Objetos[k];
            if (o.IsEmpty) continue;
            var (w, d) = SafariZoneMap4.GetSize(o.Type);
            if (x >= o.X && x < o.X + w && z >= o.Z && z < o.Z + d) return k;
        }
        return -1;
    }

    /// <summary>«X: 12  Z: 9  Y: 8  (#3)»: lo que el formulario escribe junto al visor al pasar el ratón; aquí lo dice la casilla elegida con el teclado o con el dedo.</summary>
    public string Casilla(int x, int z)
    {
        var y = SafariZoneMap4.GetHeight(Mapa, x, z);
        var fila = Buscar(x, z);
        var texto = IdiomaInterfaz.F("Safari4.Casilla", x, z, y < 0 ? "--" : y.ToString());
        return fila < 0 ? texto : texto + $"  (#{fila + 1})";
    }
}
