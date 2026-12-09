// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Compartido;

/// <summary>
/// Los mensajes de error que el banco devuelve como texto (no se pudo leer, la caja ya existe, etc.), en castellano y en inglés. Son los mismos de <c>TextosBanco</c> de Android (una prueba de Android lo comprueba);
/// cada lado dice en qué idioma están ahora poniendo <see cref="Ingles"/> (Android: el idioma de la interfaz; el escritorio: <c>AppIdioma</c>).
/// </summary>
public static class MensajesBanco
{
    /// <summary>Verdadero si ahora se habla en inglés. Por defecto, castellano.</summary>
    public static Func<bool> Ingles { get; set; } = () => false;

    private static string T(string es, string en) => Ingles() ? en : es;

    public static string BancoNoLeido => T("No se ha podido leer el banco; no se ha cambiado nada.", "The bank could not be read; nothing was changed.");
    public static string PokemonVacio => T("Esa casilla está vacía.", "That slot is empty.");
    public static string NoEstaEnElBanco => T("Ese Pokémon ya no está en el banco.", "That Pokémon is no longer in the bank.");
    public static string ArchivoNoEncontrado(string nombre) => T($"No se encuentra el archivo «{nombre}» del banco.", $"The bank file “{nombre}” cannot be found.");
    public static string ArchivoIlegible(string nombre) => T($"El archivo «{nombre}» no se puede leer como un Pokémon.", $"The file “{nombre}” cannot be read as a Pokémon.");
    public static string EscribeNombreCaja => T("Escribe primero el nombre de la caja.", "Type the box name first.");
    public static string CajaYaExiste(string c) => T($"Ya hay una caja «{c}».", $"There is already a box “{c}”.");
    public static string CajaNoExiste(string c) => T($"No hay ninguna caja «{c}».", $"There is no box “{c}”.");
    public static string DemasiadasCajas(int n) => T($"El banco admite hasta {n} cajas.", $"The bank holds up to {n} boxes.");
}
