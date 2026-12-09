// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Net.Sockets;
using Pokekeep.Mobile.Engine.Ipc;

namespace Pokekeep.Mobile.Engine.Plataforma;

/// <summary>
/// Socket de dominio Unix de NOMBRE ABSTRACTO (el mismo espacio que <c>LocalServerSocket</c>; en .NET, ruta con un NUL inicial): no deja ficheros y desaparece con el proceso.
/// El nombre lo fija la interfaz por sesion (<c>pokekeep-motor-&lt;pid-ui&gt;-&lt;n&gt;</c>). El espacio abstracto no tiene permisos propios (depende de SELinux) y el nombre es
/// predecible, así que los dos extremos comprueban con <c>SO_PEERCRED</c> que el otro proceso es de la propia app (mismo UID) y cortan si no (auditoría T-06).
/// </summary>
public sealed class AceptadorSocketAbstracto : IAceptador
{
    private readonly Socket _escucha;

    public AceptadorSocketAbstracto(string nombre)
    {
        _escucha = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        _escucha.Bind(new UnixDomainSocketEndPoint("\0" + nombre));
        _escucha.Listen(1);
    }

    public Stream? Aceptar(CancellationToken parar)
    {
        try
        {
            while (true)
            {
                var cliente = _escucha.AcceptAsync(parar).AsTask().GetAwaiter().GetResult();
                if (CredencialesPar.EsDeEstaApp(cliente)) return new NetworkStream(cliente, ownsSocket: true);
                cliente.Dispose();   // otro UID: se cierra y se sigue esperando a la interfaz de verdad
            }
        }
        catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException or SocketException) { return null; }
    }

    public void Dispose()
    {
        try { _escucha.Close(); } catch { }
    }
}

public static class ConectorSocketAbstracto
{
    /// <summary>Conecta con el motor (reintenta hasta <paramref name="espera"/>: el servicio tarda en abrir su socket tras arrancar).</summary>
    public static async Task<Stream> ConectarAsync(string nombre, TimeSpan espera, CancellationToken cancelar)
    {
        var limite = DateTime.UtcNow + espera;
        Exception? ultimo = null;
        while (DateTime.UtcNow < limite)
        {
            cancelar.ThrowIfCancellationRequested();
            var s = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            try
            {
                await s.ConnectAsync(new UnixDomainSocketEndPoint("\0" + nombre), cancelar).ConfigureAwait(false);
                if (!CredencialesPar.EsDeEstaApp(s))
                {
                    s.Dispose();   // alguien de otro UID ocupa el nombre: no es nuestro motor
                    throw new InvalidOperationException($"El socket «{nombre}» no es del motor de Pokekeep (otro proceso lo ocupa).");
                }
                return new NetworkStream(s, ownsSocket: true);
            }
            catch (SocketException ex) { ultimo = ex; s.Dispose(); await Task.Delay(100, cancelar).ConfigureAwait(false); }
        }
        throw new TimeoutException($"El motor no abrió su socket «{nombre}» en {espera.TotalSeconds:0.#} s.", ultimo);
    }
}

/// <summary>UID del proceso al otro lado de un socket Unix (<c>getsockopt(SOL_SOCKET, SO_PEERCRED)</c>: <c>struct ucred { pid; uid; gid; }</c>).</summary>
internal static class CredencialesPar
{
    private const int SolSocket = 1, SoPeerCred = 17;

    public static bool EsDeEstaApp(Socket s)
    {
        var buf = new byte[12];
        try
        {
            if (s.GetRawSocketOption(SolSocket, SoPeerCred, buf) < 12) return false;
        }
        catch (SocketException) { return false; }
        var uid = BitConverter.ToUInt32(buf, 4);
        return uid == (uint)global::Android.OS.Process.MyUid();
    }
}
