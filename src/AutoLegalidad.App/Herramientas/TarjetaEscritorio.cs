// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>Textos de la «Tarjeta del equipo» en el escritorio: los de Android, en castellano y en inglés.</summary>
public static class TarjetaTextos
{
    public static string Menu => AppIdioma.T("Tarjeta del equipo…", "Party card…");
    public static string MenuAyuda => AppIdioma.T("Una imagen de tu equipo con sus sprites, niveles, tipos y objetos para enviar o publicar", "An image of your party with its sprites, levels, types and items to send or post");
    public static string VentanaTitulo => AppIdioma.T("Tarjeta del equipo", "Party card");
    public static string Titulo => AppIdioma.T("Mi equipo", "My team");
    public static string TituloDe(string entrenador) => AppIdioma.F("Equipo de {0}", "{0}'s team", entrenador);
    public static string Nivel(int n) => AppIdioma.F("Nv. {0}", "Lv. {0}", n);
    public static string Pie => AppIdioma.T("Hecho con Pokekeep", "Made with Pokekeep");
    public static string GuardarPng => AppIdioma.T("Guardar como PNG…", "Save as PNG…");
    public static string CopiarImagen => AppIdioma.T("Copiar la imagen", "Copy the image");
    public static string Cerrar => AppIdioma.T("Cerrar", "Close");
    public static string SinPartida => AppIdioma.T("Abre primero una partida.", "Open a save first.");
    public static string SinEquipo => AppIdioma.T("Esta partida no tiene equipo de combate o está vacío.", "This save has no battle party, or it is empty.");
    public static string FiltroPng => AppIdioma.T("Imagen PNG (*.png)|*.png", "PNG image (*.png)|*.png");
    public static string Guardada(string nombre) => AppIdioma.F("Tarjeta guardada: «{0}».", "Card saved: “{0}”.", nombre);
    public static string Copiada => AppIdioma.T("Imagen copiada al portapapeles.", "Image copied to the clipboard.");
    public static string NoSeGuarda(string motivo) => AppIdioma.F("No se ha podido guardar la tarjeta: {0}", "The card could not be saved: {0}", motivo);
}

/// <summary>De dónde salen los datos de la tarjeta en el escritorio: la partida abierta de PKHeX y los textos del juego en el idioma de PKHeX.</summary>
public sealed class OrigenTarjetaEscritorio(SaveFile guardado, GameStrings textos) : IOrigenTarjetaEquipo
{
    public SaveFile Guardado { get; } = guardado;
    public GameStrings Textos { get; } = textos;

    /// <summary>El nombre del juego en la lista de versiones del Core («Pokémon Platino»), o el de la versión si no está.</summary>
    public string JuegoOficial
    {
        get
        {
            foreach (var c in GameInfo.Sources.VersionDataSource) if (c.Value == (int)Guardado.Version) return c.Text;
            return Guardado.Version.ToString();
        }
    }

    public string TituloTarjeta(string? entrenador) => entrenador is null ? TarjetaTextos.Titulo : TarjetaTextos.TituloDe(entrenador);
}
