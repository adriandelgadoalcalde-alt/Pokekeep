// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Compartido;

/// <summary>Un Pokémon de la tarjeta: lo que se ve de él (sprite, nombre, nivel, tipos, objeto y si es variocolor).</summary>
public sealed record PokemonTarjeta(int Especie, int Forma, uint ArgumentoForma, int Genero, bool Brillante, bool Huevo, int Contexto, string Nombre, int Nivel,
    int Tipo1, string TextoTipo1, int Tipo2, string? TextoTipo2, string? Objeto);

/// <summary>
/// De dónde salen los datos de la tarjeta del equipo y sus textos. En Android lo implementa la sesión (con los textos de la app); en el escritorio, un adaptador sobre la partida abierta de PKHeX (con los textos de
/// <c>AppIdioma</c>). Así el modelo es el mismo y cada lado pone solo su idioma.
/// </summary>
public interface IOrigenTarjetaEquipo
{
    SaveFile Guardado { get; }
    GameStrings Textos { get; }
    /// <summary>El nombre oficial del juego de la partida («Pokémon Platino»…).</summary>
    string JuegoOficial { get; }
    /// <summary>El título de la tarjeta: «Equipo de {entrenador}» o, sin nombre de entrenador (<c>null</c>), uno genérico.</summary>
    string TituloTarjeta(string? entrenador);
}

/// <summary>
/// Tarjeta del equipo (1.3.3, propuesta de la noche de fluidez; en el escritorio desde la 1.4.0): una imagen del equipo de la partida para compartir (redes, chats, foros), con el sprite de cada Pokémon, su nombre, nivel,
/// tipos y objeto. Es lo que la comunidad hace a mano con capturas de PKHeX y lo que apps como PKForge ofrecen; aquí sale del equipo real de la partida abierta, sin internet. Los datos salen del Core; el dibujo es de cada
/// lado (Skia en Android, GDI+ en el escritorio).
/// </summary>
public sealed record TarjetaEquipo(string Titulo, string Juego, int Version, IReadOnlyList<PokemonTarjeta> Pokemon)
{
    /// <summary>El equipo de la partida (null si el juego no tiene equipo o está vacío).</summary>
    public static TarjetaEquipo? Desde(IOrigenTarjetaEquipo origen)
    {
        var sav = origen.Guardado;
        if (!sav.HasParty) return null;
        var textos = origen.Textos;
        var lista = new List<PokemonTarjeta>();
        foreach (var pk in sav.PartyData)
        {
            if (pk.Species == 0) continue;
            var pi = pk.PersonalInfo;
            string Tipo(int t) => t >= 0 && t < textos.Types.Count ? textos.Types[t] : string.Empty;
            var huevo = pk.IsEgg;
            var nombre = huevo ? textos.EggName : pk.IsNicknamed && !string.IsNullOrWhiteSpace(pk.Nickname) ? pk.Nickname : (pk.Species < textos.Species.Count ? textos.Species[pk.Species] : $"#{pk.Species}");
            var objeto = pk.HeldItem > 0 && pk.HeldItem < textos.Item.Count && !string.IsNullOrWhiteSpace(textos.Item[pk.HeldItem]) ? textos.Item[pk.HeldItem] : null;
            lista.Add(new PokemonTarjeta(pk.Species, pk.Form, pk is IFormArgument f ? f.FormArgument : 0, pk.Gender, pk.IsShiny, huevo, (int)pk.Context, nombre,
                pk.CurrentLevel, pi.Type1, Tipo(pi.Type1), pi.Type2 != pi.Type1 ? pi.Type2 : -1, pi.Type2 != pi.Type1 ? Tipo(pi.Type2) : null, huevo ? null : objeto));
        }
        if (lista.Count == 0) return null;
        var entrenador = string.IsNullOrWhiteSpace(sav.OT) ? null : sav.OT;
        return new TarjetaEquipo(origen.TituloTarjeta(entrenador), origen.JuegoOficial, (int)sav.Version, lista);
    }

    /// <summary>Nombre del archivo PNG que se comparte (sin caracteres que un sistema de archivos no admita).</summary>
    public string NombreArchivo()
    {
        var limpio = new string(Titulo.Select(c => Path.GetInvalidFileNameChars().Contains(c) || char.IsWhiteSpace(c) ? '-' : c).ToArray()).Trim('-');
        return (string.IsNullOrEmpty(limpio) ? "equipo" : limpio) + ".png";
    }
}
