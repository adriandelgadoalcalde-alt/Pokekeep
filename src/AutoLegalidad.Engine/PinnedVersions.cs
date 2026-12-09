// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
namespace AutoLegalidad.Engine;

/// <summary>
/// Pareja de versiones FIJADA de esta entrega (fuentes.lock.json, ADR 0001/0002). Una prueba comprueba que coincide con el fichero de bloqueo:
/// si cambia la pareja hay que actualizar fuentes.lock.json, el catalogo y estas constantes a la vez.
/// </summary>
public static class PinnedVersions
{
    public const string CoreTag = "26.12.02";
    public const string CoreCommit = "2a98ea6c4effad00c8db8100ebc4505e0fa2ae34";
    public const string AlmTag = "26.12.02";
    public const string AlmCommit = "d60c2d9a51e5045361113018d01ad9c23a8500dc";
    public const string EngineVersion = "3.2.0";
    public const string AdapterVersion = "2.0.0";
    public static string CoreCommit12 => CoreCommit[..12];
    public static string ReleaseId => $"core-{CoreTag}-{CoreCommit12}";
}
