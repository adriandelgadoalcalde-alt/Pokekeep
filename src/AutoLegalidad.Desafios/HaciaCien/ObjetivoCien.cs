// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Desafios.HaciaCien;

/// <summary>Los dos niveles de «Hacia el 100 %» (decisión del 3-dic-2026): las estrellas de la ficha de entrenador (Gen 3-5) y el resto de lo que completa el juego.</summary>
public enum NivelCien { Estrella, Resto }

/// <summary>Dónde se edita a mano lo que mide un objetivo (Android abre ese editor; el escritorio lo nombra).</summary>
public enum EditorCien { Ninguno, Pokedex, Entrenador, Eventos, Desafios, Varios, Mochila }

/// <summary>Lo que mide un objetivo en la partida: cuánto lleva y cuánto pide el juego.</summary>
public readonly record struct MedidaCien(long Actual, long Meta)
{
    public bool Cumplido => Actual >= Meta;
    public string Texto => $"{Actual} / {Meta}";
}

/// <summary>
/// Un objetivo de «Hacia el 100 %»: algo que el juego guarda y que acerca la partida al 100 % (una estrella de la ficha, la Pokédex, las medallas, una instalación de combate…).
/// <see cref="Medir"/> lee la partida tal como la lee el juego; <see cref="Cumplir"/> (si existe) la deja cumplida escribiendo también lo que el juego recalcula, para que no se pierda al guardar.
/// </summary>
public sealed class ObjetivoCien(string clave, NivelCien nivel, TextoDoble nombre, TextoDoble regla, EditorCien editor, TextoDoble dondeEditar, Func<SaveFile, MedidaCien> medir, Action<SaveFile>? cumplir)
{
    public string Clave { get; } = clave;
    public NivelCien Nivel { get; } = nivel;
    public TextoDoble Nombre { get; } = nombre;
    /// <summary>Qué comprueba el juego, en llano («Pokédex de Hoenn: los 200 primeros capturados, sin Jirachi ni Deoxys»).</summary>
    public TextoDoble Regla { get; } = regla;
    public EditorCien Editor { get; } = editor;
    /// <summary>Ruta del editor completo dentro de Pokekeep («Específicos del juego › Varios › Desafíos»).</summary>
    public TextoDoble DondeEditar { get; } = dondeEditar;
    public bool SePuedeCumplir => cumplir is not null;

    public MedidaCien Medir(SaveFile sav) => medir(sav);

    /// <summary>Deja el objetivo cumplido. Devuelve false si no tiene «Cumplir» (solo se edita en su editor).</summary>
    public bool Cumplir(SaveFile sav)
    {
        if (cumplir is null)
            return false;
        cumplir(sav);
        return true;
    }

    public override string ToString() => $"{Clave}: {Nombre.Es}";
}
