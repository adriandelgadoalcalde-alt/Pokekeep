// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Pokekeep.Sprites;

namespace Pokekeep.Mobile;

/// <summary>
/// Paquetes de sprites del APK leídos por rango (auditoría A-01, dic-2026): los <c>.pkpack</c> van sin comprimir (<c>AndroidStoreUncompressedFileExtensions</c>), así que el
/// descriptor del asset da su sitio real dentro del APK y se lee solo el trozo pedido, como ya hacían los gritos (<c>GritosAndroid.LeerRango</c>).
/// </summary>
internal sealed class PaquetesAsset(global::Android.Content.Context contexto, string carpeta) : IPaquetesPorRango
{
    public long Longitud(string archivo)
    {
        try
        {
            using var fd = contexto.Assets!.OpenFd(carpeta + "/" + archivo);
            return fd.Length;
        }
        catch (Java.Lang.Exception ex) { throw new IOException(ex.Message, ex); }
    }

    public byte[] Leer(string archivo, long desplazamiento, int longitud)
    {
        try
        {
            using var fd = contexto.Assets!.OpenFd(carpeta + "/" + archivo);
            if (desplazamiento < 0 || desplazamiento + longitud > fd.Length) throw new EndOfStreamException("El rango pedido se sale del paquete " + archivo + ".");
            // El descriptor nativo pasa a un FileStream propio (con búsqueda real); se cierra al salir.
            var nativo = fd.ParcelFileDescriptor!.DetachFd();
            using var s = new FileStream(new Microsoft.Win32.SafeHandles.SafeFileHandle((IntPtr)nativo, ownsHandle: true), FileAccess.Read, 1, false);
            s.Seek(fd.StartOffset + desplazamiento, SeekOrigin.Begin);
            var bytes = new byte[longitud];
            s.ReadExactly(bytes);
            return bytes;
        }
        catch (Java.Lang.Exception ex) { throw new IOException(ex.Message, ex); }
    }
}
