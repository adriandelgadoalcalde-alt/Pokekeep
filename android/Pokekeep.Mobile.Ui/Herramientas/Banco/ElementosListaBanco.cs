// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>
/// A-09 (auditoría de dic-2026): en las pestañas Pokémon y Papelera la página del banco es UNA lista virtualizada con su propio desplazamiento. La cabecera (volver, título,
/// carpeta, pestañas, buscador y filtros) es su primer elemento y el pie (sin coincidencias, nota del formato) el último, para que todo se desplace junto como antes.
/// </summary>
public sealed class CabeceraBanco
{
    public static readonly CabeceraBanco Instancia = new();
    private CabeceraBanco() { }
}

/// <summary>El último elemento de la lista del banco (ver <see cref="CabeceraBanco"/>).</summary>
public sealed class PieBanco
{
    public static readonly PieBanco Instancia = new();
    private PieBanco() { }
}
