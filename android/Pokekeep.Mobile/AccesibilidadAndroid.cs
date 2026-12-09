// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using Android.App;
using Android.OS;
using Android.Views;
using Android.Views.Accessibility;
using Pokekeep.Mobile.Ui.Design;
using AccionA11y = Android.Views.Accessibility.Action;

namespace Pokekeep.Mobile;

/// <summary>
/// Auditoría A-04: corrige lo que TalkBack lee de cada control sin tocar Avalonia. Envuelve el delegado de accesibilidad de la vista de Avalonia
/// (su <c>ExploreByTouchHelper</c>) y, en cada nodo que entrega, pone el nombre en <c>ContentDescription</c> y la ayuda en <c>HintText</c> para que el nombre se
/// oiga una vez (reparto en <see cref="LecturaAccesible"/>). Todo lo demás (acciones, foco, eventos, gestos) sigue yendo al delegado original.
/// </summary>
internal static class AccesibilidadAndroid
{
    public static void Envolver(Activity actividad)
    {
        if (actividad.Window?.DecorView is not { } raiz) return;
        var vista = Buscar(raiz);
        if (vista?.GetAccessibilityDelegate() is { } interno && interno is not DelegadoLectura)   // API 29+, el mínimo de Pokekeep
            vista.SetAccessibilityDelegate(new DelegadoLectura(interno, Peers(vista)));
        // Regiones vivas (avisos, errores): Avalonia no las pasa al lector; se anuncian desde aquí (RegionesVivas). Sin lector activo no hace nada.
#pragma warning disable CA1422, CS0618   // AnnounceForAccessibility: obsoleto desde API 36, sigue funcionando y es lo único que llega a TalkBack sin nodo propio
        if (vista is not null) RegionesVivas.Anunciar = texto => vista.AnnounceForAccessibility(texto);
#pragma warning restore CA1422, CS0618
    }

    private static Avalonia.Android.AvaloniaView? Buscar(View vista)
    {
        if (vista is Avalonia.Android.AvaloniaView av) return av;
        if (vista is ViewGroup grupo)
            for (var i = 0; i < grupo.ChildCount; i++)
                if (grupo.GetChildAt(i) is { } hijo && Buscar(hijo) is { } encontrada) return encontrada;
        return null;
    }

    /// <summary>Los peers por id de vista virtual que guarda el ayudante de Avalonia 12.1.3 (<c>AvaloniaView._accessHelper._peers</c>, privado). En un
    /// campo editable Avalonia pone el valor en el texto y el nombre no llega al nodo: se saca de aquí. Si una versión de Avalonia lo cambia, el
    /// campo se queda como lo deja Avalonia y se avisa en el registro.</summary>
    private static System.Collections.IDictionary? Peers(Avalonia.Android.AvaloniaView vista)
    {
        const System.Reflection.BindingFlags Privado = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var ayudante = typeof(Avalonia.Android.AvaloniaView).GetField("_accessHelper", Privado)?.GetValue(vista);
        var peers = ayudante?.GetType().GetField("_peers", Privado)?.GetValue(ayudante) as System.Collections.IDictionary;
        if (peers is null) Android.Util.Log.Warn("POKEKEEP-A11Y", "Sin acceso a los peers de Avalonia: los campos editables no dirán su nombre");
        return peers;
    }

    internal static AccessibilityNodeInfo? Ajustar(AccessibilityNodeInfo? nodo, string? nombreCampo = null, string? tipoControl = null)
    {
        if (nodo is null) return null;
        var r = LecturaAccesible.Repartir(nodo.Text?.ToString(), nodo.ContentDescription?.ToString(), nodo.HintText?.ToString(), nodo.Editable, nombreCampo);
        if (r.Cambiado)
        {
            nodo.ContentDescription = r.Descripcion;
            nodo.HintText = r.Pista;
        }
        if (LecturaAccesible.ClaseAndroid(tipoControl ?? nodo.ClassName?.ToString(), nodo.Editable) is { } clase) nodo.ClassName = clase;
        return nodo;
    }

    private sealed class DelegadoLectura(View.AccessibilityDelegate interno, System.Collections.IDictionary? peers) : View.AccessibilityDelegate
    {
        private ProveedorLectura? _proveedor;

        public override AccessibilityNodeProvider? GetAccessibilityNodeProvider(View? host)
        {
            var p = interno.GetAccessibilityNodeProvider(host);
            if (p is null) return null;
            if (_proveedor is null || !ReferenceEquals(_proveedor.Interno, p)) _proveedor = new ProveedorLectura(p, peers);
            return _proveedor;
        }

        public override bool DispatchPopulateAccessibilityEvent(View? host, AccessibilityEvent? e) => interno.DispatchPopulateAccessibilityEvent(host, e);
        public override void OnInitializeAccessibilityEvent(View? host, AccessibilityEvent? e) => interno.OnInitializeAccessibilityEvent(host, e);
        public override void OnInitializeAccessibilityNodeInfo(View? host, AccessibilityNodeInfo? info) => interno.OnInitializeAccessibilityNodeInfo(host, info);
        public override void OnPopulateAccessibilityEvent(View? host, AccessibilityEvent? e) => interno.OnPopulateAccessibilityEvent(host, e);
        public override bool OnRequestSendAccessibilityEvent(ViewGroup? host, View? hijo, AccessibilityEvent? e) => interno.OnRequestSendAccessibilityEvent(host, hijo, e);
        public override bool PerformAccessibilityAction(View? host, AccionA11y accion, Bundle? args) => interno.PerformAccessibilityAction(host, accion, args);
        public override void SendAccessibilityEvent(View? host, EventTypes tipo) => interno.SendAccessibilityEvent(host, tipo);
        public override void SendAccessibilityEventUnchecked(View? host, AccessibilityEvent? e) => interno.SendAccessibilityEventUnchecked(host, e);
        public override void AddExtraDataToAccessibilityNodeInfo(View host, AccessibilityNodeInfo info, string extraDataKey, Bundle? args) => interno.AddExtraDataToAccessibilityNodeInfo(host, info, extraDataKey, args);
    }

    private sealed class ProveedorLectura(AccessibilityNodeProvider interno, System.Collections.IDictionary? peers) : AccessibilityNodeProvider
    {
        public AccessibilityNodeProvider Interno => interno;
        public override AccessibilityNodeInfo? CreateAccessibilityNodeInfo(int id)
        {
            var nodo = interno.CreateAccessibilityNodeInfo(id);
            var peer = Peer(id);
            string? nombre = null, tipo = null;
            try { nombre = nodo?.Editable == true ? peer?.GetName() : null; tipo = peer?.GetAutomationControlType().ToString(); }
            catch (Exception e) { Android.Util.Log.Warn("POKEKEEP-A11Y", "Peer " + id + ": " + e.Message); }
            return Ajustar(nodo, nombre, tipo);
        }

        // El tipo de control del peer («Button» también para las subclases propias) y, en un campo, su nombre.
        private Avalonia.Automation.Peers.AutomationPeer? Peer(int id) =>
            peers is not null && peers.Contains(id) ? peers[id] as Avalonia.Automation.Peers.AutomationPeer : null;
        public override AccessibilityNodeInfo? FindFocus(NodeFocus foco) => Ajustar(interno.FindFocus(foco));
        public override bool PerformAction(int id, AccionA11y accion, Bundle? args) => interno.PerformAction(id, accion, args);
        public override IList<AccessibilityNodeInfo>? FindAccessibilityNodeInfosByText(string? texto, int id)
        {
            var lista = interno.FindAccessibilityNodeInfosByText(texto, id);
            if (lista is not null) foreach (var n in lista) Ajustar(n);
            return lista;
        }
        public override void AddExtraDataToAccessibilityNodeInfo(int id, AccessibilityNodeInfo info, string extraDataKey, Bundle? args) => interno.AddExtraDataToAccessibilityNodeInfo(id, info, extraDataKey, args);
    }
}
