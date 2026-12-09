// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using AutoLegalidad.Compartido;
using Pokekeep.Mobile.Ui.Almacen;

namespace Pokekeep.Mobile.Ui.Herramientas.Banco;

/// <summary>
/// El banco en una carpeta que el usuario eligió con el selector del sistema (SAF): sobrevive a desinstalar la app. Crea documentos nuevos con <see cref="IAlmacenCarpetas.CrearEnCarpetaAsync"/> (el proveedor puede cambiar el
/// nombre si ya existe: por eso un archivo nuevo siempre lleva su identificador en el nombre) y sustituye el contenido de los existentes en una pasada. El SAF no tiene reemplazo atómico: por eso los Pokémon son
/// archivos que no se reescriben nunca y el índice tiene copia y se reconstruye (ver <see cref="BancoPokemon"/>).
/// </summary>
public sealed class DepositoBancoSaf(IAlmacenCarpetas carpetas, IAlmacenDocumentos documentos, CarpetaRef carpeta) : IDepositoBanco
{
    private Dictionary<string, DocumentoRef> _conocidos = new(StringComparer.Ordinal);

    public string Descripcion => carpeta.Nombre;
    public bool EsPrivado => false;
    public CarpetaRef Carpeta => carpeta;

    private static T Esperar<T>(Task<T> t) => t.GetAwaiter().GetResult();

    public IReadOnlyList<ArchivoBanco> Listar(out string? error)
    {
        try
        {
            // Solo el primer nivel: el banco no usa subcarpetas.
            var docs = Esperar(carpetas.ListarAsync(carpeta, false, CancellationToken.None));
            var nuevos = new Dictionary<string, DocumentoRef>(StringComparer.Ordinal);
            foreach (var d in docs) nuevos.TryAdd(d.Nombre, d);
            _conocidos = nuevos;
            error = null;
            return [.. nuevos.Values.Select(d => new ArchivoBanco(d.Nombre, d.Bytes))];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { error = ex.Message; return []; }
    }

    public byte[]? Leer(string nombre, out string? error)
    {
        try
        {
            if (!_conocidos.TryGetValue(nombre, out var doc)) { Listar(out _); if (!_conocidos.TryGetValue(nombre, out doc)) { error = "No existe " + nombre; return null; } }
            error = null;
            return Esperar(documentos.LeerAsync(doc, CancellationToken.None));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { error = ex.Message; return null; }
    }

    public ResultadoEscritura Escribir(string nombre, byte[] datos)
    {
        try
        {
            if (!_conocidos.TryGetValue(nombre, out var doc))
            {
                Listar(out _);
                _conocidos.TryGetValue(nombre, out doc);
            }
            doc ??= Esperar(carpetas.CrearEnCarpetaAsync(carpeta, nombre, CancellationToken.None));
            Esperar(Envolver(documentos.EscribirAsync(doc, datos, CancellationToken.None)));
            _conocidos[doc.Nombre] = doc;
            return new(null, doc.Nombre);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return new(ex.Message, nombre); }
    }

    public string? Borrar(string nombre)
    {
        try
        {
            if (!_conocidos.TryGetValue(nombre, out var doc)) { Listar(out _); if (!_conocidos.TryGetValue(nombre, out doc)) return null; }
            Esperar(Envolver(carpetas.BorrarAsync(doc, CancellationToken.None)));
            _conocidos.Remove(nombre);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return ex.Message; }
    }

    private static async Task<bool> Envolver(Task t) { await t.ConfigureAwait(false); return true; }
}
