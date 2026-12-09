// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Runtime.CompilerServices;
using AutoLegalidad.Compartido;
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Localizacion;
using Pokekeep.Mobile.Ui.Modelo;

namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>
/// 1.4.0: la lógica del banco vive ahora en <c>AutoLegalidad.Compartido</c> (la usan también el escritorio y Android). Lo que depende de Android se le enchufa al cargar este ensamblado: el idioma de los mensajes, el nombre
/// oficial de cada edición y el análisis de legalidad con su caché y su cerrojo del Core. Así el banco de Android se comporta exactamente como antes.
/// </summary>
internal static class RegistroCompartidoBanco
{
    [ModuleInitializer]
    internal static void Registrar()
    {
        MensajesBanco.Ingles = () => IdiomaInterfaz.Actual.Codigo == "en";
        FichaBanco.NombreDeJuego = v => NombresJuego.Oficial(v);
        FichaBanco.AnalizadorDeLegalidad = pk => AnalizadorLegalidad.Evaluar(pk, StorageSlotType.Box) switch
        {
            EstadoLegal.Legal => EstadoLegalBanco.Legal,
            EstadoLegal.Ilegal or EstadoLegal.NecesitaHome => EstadoLegalBanco.Ilegal,
            _ => EstadoLegalBanco.SinAnalizar,
        };
    }
}
