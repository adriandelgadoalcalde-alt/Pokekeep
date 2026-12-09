// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.ViewModels;

/// <summary>Una pantalla de «Más» con un nivel propio (una lista y su detalle): Atrás del sistema vuelve primero a la lista. Devuelve true si ha consumido Atrás; false y la Shell cierra la pantalla.</summary>
public interface IConAtrasPropio
{
    bool Atras();
}
