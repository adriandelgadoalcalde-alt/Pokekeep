// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;
using Pokekeep.Mobile.Ui.Ajustes.Pkhex;
using Pokekeep.Mobile.Ui.Modelo;
using Pokekeep.Mobile.Ui.ViewModels;
using Pokekeep.Mobile.Ui.Localizacion;

namespace Pokekeep.Mobile.Ui.Cajas;

public sealed record DatosInformeLegalidad(bool Valido, bool Mostrar, string Resumen, string Detalle, string Copia, bool DetalleInicial, bool PermiteCopiar);

/// <summary>DisplayLegalityReport de Main: mismo localizador y texto de copia, sin TaskDialog ni portapapeles global.</summary>
public static class ModeloInformeLegalidad
{
    /// <summary>Versión de Pokekeep para la cabecera del texto copiado (la pone el arranque de la app; Mobile.Ui no lleva la versión del producto en su ensamblado).</summary>
    public static string? VersionApp { get; set; }

    /// <summary>Versión de PKHeX.Core que analiza (la del ensamblado, sin el sufijo de compilación).</summary>
    internal static string VersionPkhex()
    {
        var asm = typeof(PKM).Assembly;
        var info = System.Reflection.CustomAttributeExtensions.GetCustomAttribute<System.Reflection.AssemblyInformationalVersionAttribute>(asm)?.InformationalVersion;
        return !string.IsNullOrWhiteSpace(info) ? info.Split('+')[0] : asm.GetName().Version?.ToString() ?? "?";
    }

    /// <summary>
    /// I-22 (auditoría de dic-2026): el texto que se copia para pedir ayuda empieza por las versiones de Pokekeep y de PKHeX.Core y por la primera comprobación que falla, en el
    /// idioma del informe: quien lo lee en un foro ve de un vistazo con qué se analizó y qué falla, sin capturas.
    /// </summary>
    internal static string Cabecera(LegalityAnalysis la, LegalityLocalizationContext localizador)
    {
        var lineas = new List<string> { IdiomaInterfaz.F("ModeloInformeLegalidad.CabeceraCopia", VersionApp ?? "?", VersionPkhex()) };
        if (!la.Valid)
            foreach (var r in la.Results)   // CheckResult es un struct: se busca a mano (FirstOrDefault devolvería uno vacío)
            {
                if (r.Valid) continue;
                if (localizador.Humanize(r) is { Length: > 0 } texto) lineas.Add(IdiomaInterfaz.F("ModeloInformeLegalidad.LineaQueFalla", texto));
                break;
            }
        return string.Join(Environment.NewLine, lineas);
    }

    public static DatosInformeLegalidad Crear(PKM pk, StorageSlotType tipo, AjustesPkhex ajustes, bool invertirDetalle = false)
    {
        TextosNucleo.Preparar();
        lock (Pokekeep.Sprites.LegalityGate.Cerrojo)
        {
            var la = AnalizadorLegalidad.AnalizarPara(pk, tipo);
            if (la is null) return new(false, true, IdiomaInterfaz.T("Intercambio.PodidoAnalizarPokemon"), IdiomaInterfaz.T("Intercambio.PodidoAnalizarPokemon"), IdiomaInterfaz.T("Intercambio.PodidoAnalizarPokemon"), false, !ajustes.Display.ExportLegalityNeverClipboard);
            var idioma = GameLanguage.IsLanguageValid(ajustes.Startup.Language) ? ajustes.Startup.Language : "es";
            var localizador = LegalityLocalizationContext.Create(la, idioma);
            var localizadorUi = LegalityLocalizationContext.Create(la, Pokekeep.Mobile.Ui.Ajustes.Pkhex.ProgramaPkhex.Idioma);
            var simple = TextosEncuentro.Traducir(localizadorUi.Report(false));
            var detalle = TextosEncuentro.Traducir(localizadorUi.Report(true));
            var encuentro = la.EncounterOriginal.GetTextLines(ajustes.Display.ExportLegalityVerboseProperties);
            var copia = Cabecera(la, localizador) + Environment.NewLine + Environment.NewLine + localizador.Report(true) + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, encuentro);
            return new(la.Valid, !(ajustes.Display.IgnoreLegalPopup && la.Valid), simple, detalle, copia,
                invertirDetalle ^ ajustes.Display.ExportLegalityAlwaysVerbose, !ajustes.Display.ExportLegalityNeverClipboard);
        }
    }

    public static InformeHojaViewModel? Hoja(string titulo, DatosInformeLegalidad datos, IPortapapeles? portapapeles)
        => !datos.Mostrar ? null : new InformeHojaViewModel(titulo, datos.Resumen,
            copiar: datos.PermiteCopiar && portapapeles is not null ? async t =>
            {
                if (!await portapapeles.CopiarAsync(t)) throw new InvalidOperationException(IdiomaInterfaz.T("ModeloInformeLegalidad.ElPortapapelesNoAdmitio"));
            } : null,
            estado: datos.Valido ? IdiomaInterfaz.T("Informe.Columna.Legal") : IdiomaInterfaz.T("ModeloInformeLegalidad.RevisarLegalidad"), claseEstado: datos.Valido ? "ok" : "error",
            detalle: datos.Detalle, textoParaCopiar: datos.Copia, detalleInicial: datos.DetalleInicial);
}
