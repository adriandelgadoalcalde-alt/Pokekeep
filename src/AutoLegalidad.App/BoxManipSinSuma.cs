// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using PKHeX.Core;

namespace AutoLegalidad.Ui;

/// <summary>
/// Las acciones «Modificar» del menú de caja de PKHeX (eclosionar, nivel máximo, amistad máxima, reiniciar movimientos, quitar objetos y apodos...) sin dejar ningún Pokémon estropeado (ADR 0109 §6, parche 0113).
/// En PKHeX 26.12.02 <c>SaveFile.ModifyBoxes</c> escribe con <c>EntityImportSettings.None</c>, que desde esa versión es la escritura literal: no rehace la suma de comprobación y cada Pokémon que la acción
/// cambia queda como huevo malo (en Gen. 3 la propia lectura del Core lo da por vacío). Hasta la 26.10.18 <c>None</c> acondicionaba la casilla y rehacía la suma. Aquí se hace el mismo recorrido que
/// <c>ModifyBoxes</c> (casillas protegidas fuera, solo las ocupadas, la misma acción) escribiendo con <see cref="SlotWrites.SinImportar"/>, que es aquel comportamiento. No se toca el Core: la entrada
/// <see cref="Adaptar"/> cambia, en el menú de caja del escritorio, cada «Modificar» por una manipulación equivalente que escribe bien; el resto de manipulaciones (borrar, ordenar) pasan tal cual.
/// El equivalente en Android es <c>MenuCaja.Ejecutar</c> (<c>ModificarCajasSumaTests</c>).
/// </summary>
public static class BoxManipSinSuma
{
    /// <summary>La manipulación que el menú de caja debe ejecutar en lugar de <paramref name="manip"/>: la misma, salvo las «Modificar», que escriben con suma.</summary>
    public static IBoxManip Adaptar(IBoxManip manip) => manip switch
    {
        BoxManipModify m => new Equivalente(m, m.Action),
        BoxManipModifyComplex c => new Equivalente(c, null, c.Action),
        _ => manip,
    };

    /// <summary>Lo mismo que <c>SaveFile.ModifyBoxes</c>, pero escribiendo con <see cref="SlotWrites.SinImportar"/>. Devuelve cuántas casillas ha tocado.</summary>
    public static int ModificarCajas(SaveFile sav, Action<PKM> accion, int inicio, int fin)
    {
        if ((uint)fin >= sav.BoxCount) fin = sav.BoxCount - 1;
        var bruto = new byte[sav.SIZE_BOXSLOT];
        var modificadas = 0;
        for (var b = inicio; b <= fin; b++)
        {
            for (var s = 0; s < sav.BoxSlotCount; s++)
            {
                if (sav.IsBoxSlotOverwriteProtected(b, s)) continue;
                sav.GetBoxSlotRaw(b, s, bruto);
                if (!sav.IsPKMPresent(bruto)) continue;
                var pk = sav.GetBoxSlotAtIndex(b, s);
                accion(pk);
                modificadas++;
                sav.SetBoxSlotAtIndex(pk, b, s, SlotWrites.SinImportar);
            }
        }
        return modificadas;
    }

    /// <summary>La manipulación de recambio: conserva el tipo, la comprobación de si se puede usar y los textos de la original.</summary>
    private sealed record Equivalente : BoxManipBase
    {
        private readonly IBoxManip _original;
        private readonly Action<PKM>? _simple;
        private readonly Action<PKM, SaveFile>? _compleja;

        public Equivalente(IBoxManip original, Action<PKM>? simple, Action<PKM, SaveFile>? compleja = null) : base(original.Type, original.Usable)
        {
            _original = original;
            _simple = simple;
            _compleja = compleja;
        }

        public override string GetPrompt(bool all) => _original.GetPrompt(all);
        public override string GetFail(bool all) => _original.GetFail(all);
        public override string GetSuccess(bool all) => _original.GetSuccess(all);

        public override int Execute(SaveFile sav, BoxManipParam param)
        {
            var (inicio, fin, _) = param;
            return ModificarCajas(sav, _simple ?? (pk => _compleja!(pk, sav)), inicio, fin);
        }
    }
}
