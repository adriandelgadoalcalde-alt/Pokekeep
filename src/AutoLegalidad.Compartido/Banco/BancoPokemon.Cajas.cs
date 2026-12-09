// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Compartido;

/// <summary>
/// I-06 (auditoría de diciembre): cajas con nombre dentro del banco. Cada Pokémon está como mucho en una (las etiquetas, en cambio, son varias). Las cajas se guardan en el índice con su orden, también vacías;
/// borrar una caja nunca borra Pokémon: quedan «sin caja». Los nombres no distinguen mayúsculas.
/// </summary>
public sealed partial class BancoPokemon
{
    public const int MaxCajas = 100;
    public const int MaxLargoCaja = 32;

    private IReadOnlyList<string> _cajas = [];

    /// <summary>Las cajas en su orden, con cuántos Pokémon (fuera de la papelera) tiene cada una.</summary>
    public IReadOnlyList<(string Caja, int Cantidad)> Cajas()
        => [.. _cajas.Select(c => (c, Activas.Count(e => Igual(e.Caja, c))))];

    public int CantidadSinCaja => Activas.Count(e => string.IsNullOrEmpty(e.Caja));

    /// <summary>Un nombre de caja limpio: sin espacios de más, con tope de largo; vacío si no vale.</summary>
    public static string LimpiarCaja(string texto)
    {
        var t = string.Join(' ', (texto ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return t.Length > MaxLargoCaja ? t[..MaxLargoCaja].TrimEnd() : t;
    }

    private static bool Igual(string? a, string? b) => string.Equals(a, b, StringComparison.CurrentCultureIgnoreCase);

    /// <summary>Las cajas del índice más las que nombre alguna entrada y falten (un índice editado a mano), sin repetir.</summary>
    private static List<string> UnirCajas(IReadOnlyList<string>? delIndice, IEnumerable<EntradaBanco> entradas)
    {
        var r = new List<string>();
        foreach (var c in (delIndice ?? []).Concat(entradas.Select(e => e.Caja ?? string.Empty)))
        {
            var limpia = LimpiarCaja(c);
            if (limpia.Length > 0 && !r.Any(x => Igual(x, limpia))) r.Add(limpia);
        }
        return r;
    }

    /// <summary>Crea una caja vacía al final. Devuelve el motivo si no se puede (nombre vacío, repetido, demasiadas) o si falla al guardar.</summary>
    public string? CrearCaja(string nombre)
    {
        if (!Asegurar()) return MensajesBanco.BancoNoLeido;
        var n = LimpiarCaja(nombre);
        if (n.Length == 0) return MensajesBanco.EscribeNombreCaja;
        if (_cajas.FirstOrDefault(c => Igual(c, n)) is { } ya) return MensajesBanco.CajaYaExiste(ya);
        if (_cajas.Count >= MaxCajas) return MensajesBanco.DemasiadasCajas(MaxCajas);
        return Confirmar([.. _entradas], cajas: [.. _cajas, n]);
    }

    /// <summary>Cambia el nombre de una caja y el de todos sus Pokémon a la vez.</summary>
    public string? RenombrarCaja(string caja, string nuevo)
    {
        if (!Asegurar()) return MensajesBanco.BancoNoLeido;
        var n = LimpiarCaja(nuevo);
        if (n.Length == 0) return MensajesBanco.EscribeNombreCaja;
        var i = _cajas.ToList().FindIndex(c => Igual(c, caja));
        if (i < 0) return MensajesBanco.CajaNoExiste(caja);
        if (_cajas.Where((c, j) => j != i).FirstOrDefault(c => Igual(c, n)) is { } ya) return MensajesBanco.CajaYaExiste(ya);
        var cajas = _cajas.ToList(); cajas[i] = n;
        return Confirmar([.. _entradas.Select(e => Igual(e.Caja, caja) ? e with { Caja = n } : e)], cajas: cajas);
    }

    /// <summary>Quita la caja. Sus Pokémon (también los de la papelera) quedan sin caja: no se borra ninguno.</summary>
    public string? BorrarCaja(string caja)
    {
        if (!Asegurar()) return MensajesBanco.BancoNoLeido;
        if (!_cajas.Any(c => Igual(c, caja))) return MensajesBanco.CajaNoExiste(caja);
        return Confirmar([.. _entradas.Select(e => Igual(e.Caja, caja) ? e with { Caja = null } : e)], cajas: [.. _cajas.Where(c => !Igual(c, caja))]);
    }

    /// <summary>Mete esos Pokémon en la caja (null: los saca de la suya). La caja tiene que existir.</summary>
    public string? MoverACaja(IEnumerable<string> ids, string? caja)
    {
        if (!Asegurar()) return MensajesBanco.BancoNoLeido;
        string? destino = null;
        if (!string.IsNullOrEmpty(caja))
        {
            destino = _cajas.FirstOrDefault(c => Igual(c, caja));
            if (destino is null) return MensajesBanco.CajaNoExiste(caja);
        }
        return Cambiar(e => e with { Caja = destino }, ids);
    }
}
