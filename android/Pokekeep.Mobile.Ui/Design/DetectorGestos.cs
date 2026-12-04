// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (C) 2026 Pokekeep contributors
using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using Pokekeep.Mobile.Ui.ViewModels;

namespace Pokekeep.Mobile.Ui.Design;

/// <summary>
/// Propiedades adjuntas de los gestos de la app (1.3.0). <see cref="ReclamaProperty"/> marca un control cuyos deslizamientos son suyos (el carrusel de cajas, un deslizador): el detector general no los toca.
/// <see cref="PulsacionLargaProperty"/> da a cualquier fila de una lista el mismo gesto de pulsación larga: ejecuta ese comando (con <see cref="ParametroPulsacionLargaProperty"/> o, si no hay, el contexto de datos de la fila),
/// que abre su menú de acciones. <see cref="RolProperty"/> marca la cabecera de un Pokémon (sprite y nombre), donde deslizar de lado pasa al Pokémon vecino en lugar de a la pestaña vecina.
/// </summary>
public static class GestosVista
{
    public static readonly AttachedProperty<bool> ReclamaProperty = AvaloniaProperty.RegisterAttached<Control, bool>("Reclama", typeof(GestosVista));
    public static bool GetReclama(Control c) => c.GetValue(ReclamaProperty);
    public static void SetReclama(Control c, bool v) => c.SetValue(ReclamaProperty, v);

    public static readonly AttachedProperty<ICommand?> PulsacionLargaProperty = AvaloniaProperty.RegisterAttached<Control, ICommand?>("PulsacionLarga", typeof(GestosVista));
    public static ICommand? GetPulsacionLarga(Control c) => c.GetValue(PulsacionLargaProperty);
    public static void SetPulsacionLarga(Control c, ICommand? v) => c.SetValue(PulsacionLargaProperty, v);

    public static readonly AttachedProperty<object?> ParametroPulsacionLargaProperty = AvaloniaProperty.RegisterAttached<Control, object?>("ParametroPulsacionLarga", typeof(GestosVista));
    public static object? GetParametroPulsacionLarga(Control c) => c.GetValue(ParametroPulsacionLargaProperty);
    public static void SetParametroPulsacionLarga(Control c, object? v) => c.SetValue(ParametroPulsacionLargaProperty, v);

    public static readonly AttachedProperty<bool> EsCabeceraDePokemonProperty = AvaloniaProperty.RegisterAttached<Control, bool>("EsCabeceraDePokemon", typeof(GestosVista));
    public static bool GetEsCabeceraDePokemon(Control c) => c.GetValue(EsCabeceraDePokemonProperty);
    public static void SetEsCabeceraDePokemon(Control c, bool v) => c.SetValue(EsCabeceraDePokemonProperty, v);
}

/// <summary>
/// Traduce el dedo a los gestos de navegación de toda la app: Atrás desde el borde izquierdo, cerrar una hoja hacia abajo, pestaña o Pokémon vecino hacia los lados y página vecina de la barra. Cuelga de la raíz de la Shell con
/// manejadores de túnel, así que ve TODOS los toques antes que ningún control, pero solo actúa cuando el movimiento es claramente un deslizamiento y no es de nadie más (un deslizador, un campo de texto, una tira desplazable,
/// el carrusel de cajas). Lo que decide es <see cref="GestoNavegacion"/> y lo que hace, <see cref="ShellViewModel.EjecutarGesto"/>; aquí no hay reglas de página.
/// </summary>
public sealed class DetectorGestos
{
    private readonly Control _raiz;
    private readonly Func<ShellViewModel?> _shell;
    private readonly Control _panelHoja;
    private readonly Stopwatch _cronometro = Stopwatch.StartNew();
    private readonly List<(double Ms, double Valor)> _muestrasX = [], _muestrasY = [];

    private IPointer? _puntero;
    private Point _inicio;
    private bool _desdeBorde, _reclamado, _hojaNoAlTope, _decidido, _pulsacionConsumida;
    private ZonaGesto _zona;
    private EjeGesto _eje;
    private TranslateTransform? _trasHoja;

    /// <summary>Reloj en milisegundos; las pruebas lo sustituyen para controlar la velocidad del dedo.</summary>
    public Func<double> Reloj { get; set; }

    /// <summary>Último gesto ejecutado con éxito (para pruebas y diagnóstico).</summary>
    public TipoGesto UltimoGesto { get; private set; }

    public DetectorGestos(Control raiz, Control panelHoja, Func<ShellViewModel?> shell)
    {
        _raiz = raiz; _panelHoja = panelHoja; _shell = shell;
        Reloj = () => _cronometro.Elapsed.TotalMilliseconds;
        raiz.AddHandler(InputElement.PointerPressedEvent, AlPulsar, RoutingStrategies.Tunnel, handledEventsToo: true);
        raiz.AddHandler(InputElement.PointerMovedEvent, AlMover, RoutingStrategies.Tunnel, handledEventsToo: true);
        raiz.AddHandler(InputElement.PointerReleasedEvent, AlSoltar, RoutingStrategies.Tunnel, handledEventsToo: true);
        raiz.AddHandler(InputElement.PointerCaptureLostEvent, AlPerderCaptura, RoutingStrategies.Tunnel, handledEventsToo: true);
        raiz.AddHandler(InputElement.HoldingEvent, AlMantener, RoutingStrategies.Bubble);
    }

    private static bool EsDedo(PointerEventArgs e) => e.Pointer.Type is PointerType.Touch or PointerType.Pen;

    private void Reiniciar()
    {
        _puntero = null; _decidido = false; _eje = EjeGesto.Indeciso;
        _muestrasX.Clear(); _muestrasY.Clear();
        DevolverHoja();
    }

    private void AlPulsar(object? sender, PointerPressedEventArgs e)
    {
        _pulsacionConsumida = false;
        if (!EsDedo(e)) { Reiniciar(); return; }
        if (_puntero is not null && !ReferenceEquals(_puntero, e.Pointer)) { Reiniciar(); return; }   // un segundo dedo: es un pellizco o un gesto de otro, no un deslizamiento nuestro
        Reiniciar();
        _puntero = e.Pointer;
        _inicio = e.GetPosition(_raiz);
        _desdeBorde = GestoNavegacion.EsBordeIzquierdo(_inicio.X);
        var origen = e.Source as Visual;
        _zona = ZonaDe(origen);
        _reclamado = Reclamado(origen);
        _hojaNoAlTope = _zona == ZonaGesto.Hoja && HayDesplazamientoVerticalPendiente(origen);
        var t = Reloj();
        _muestrasX.Add((t, _inicio.X)); _muestrasY.Add((t, _inicio.Y));
    }

    private void AlMover(object? sender, PointerEventArgs e)
    {
        if (_puntero is null || !ReferenceEquals(_puntero, e.Pointer)) return;
        var p = e.GetPosition(_raiz);
        var t = Reloj();
        _muestrasX.Add((t, p.X)); _muestrasY.Add((t, p.Y));
        if (_muestrasX.Count > 64) { _muestrasX.RemoveAt(0); _muestrasY.RemoveAt(0); }
        var dx = p.X - _inicio.X; var dy = p.Y - _inicio.Y;
        if (!_decidido)
        {
            _eje = GestoNavegacion.DetectarEje(dx, dy);
            if (_eje == EjeGesto.Indeciso) return;
            if (_eje == EjeGesto.Descartado) { Reiniciar(); return; }
            var libre = _eje == EjeGesto.Horizontal ? (_desdeBorde && dx > 0) || !_reclamado : !_hojaNoAlTope;
            if (!libre || _shell() is not { } shell || !GestoNavegacion.PuedeSerNuestro(shell.ContextoDeGestos(_zona, _desdeBorde), _eje, dx, dy)) { Reiniciar(); return; }
            _decidido = true;
        }
        e.Handled = true;
        if (_eje == EjeGesto.Vertical) MoverHoja(dy);
    }

    private void AlSoltar(object? sender, PointerReleasedEventArgs e)
    {
        if (_pulsacionConsumida) { e.Handled = true; _pulsacionConsumida = false; return; }   // la pulsación larga ya hizo su cosa: soltar no es un toque
        if (_puntero is null || !ReferenceEquals(_puntero, e.Pointer)) return;
        var decidido = _decidido; var zona = _zona; var borde = _desdeBorde;
        var p = e.GetPosition(_raiz);
        var t = Reloj();
        _muestrasX.Add((t, p.X)); _muestrasY.Add((t, p.Y));
        var dx = p.X - _inicio.X; var dy = p.Y - _inicio.Y;
        var vx = GestoNavegacion.Velocidad(_muestrasX); var vy = GestoNavegacion.Velocidad(_muestrasY);
        Reiniciar();
        if (!decidido || _shell() is not { } shell) return;
        e.Handled = true;   // un deslizamiento nuestro no es un toque: el botón bajo el dedo no se pulsa
        var gesto = GestoNavegacion.Resolver(shell.ContextoDeGestos(zona, borde), dx, dy, vx, vy);
        if (gesto == TipoGesto.Ninguno) return;
        if (shell.EjecutarGesto(gesto)) { UltimoGesto = gesto; Haptica.PulsoCorto(); }
    }

    private void AlPerderCaptura(object? sender, PointerCaptureLostEventArgs e)
    {
        // Un control se queda con el puntero (p. ej. empieza a desplazar una lista): deja de ser un gesto nuestro, salvo que ya lo hubiéramos decidido.
        if (_puntero is not null && ReferenceEquals(_puntero, e.Pointer) && !_decidido) Reiniciar();
    }

    // ---------------------------------------------------------------- pulsación larga

    private void AlMantener(object? sender, HoldingRoutedEventArgs e)
    {
        if (e.HoldingState != HoldingState.Started || e.Handled || _shell() is null) return;
        for (var v = e.Source as Visual; v is not null && !ReferenceEquals(v, _raiz); v = v.GetVisualParent())
        {
            if (v is not Control c || GetComando(c) is not { } comando) continue;
            var parametro = GestosVista.GetParametroPulsacionLarga(c) ?? c.DataContext;
            if (!comando.CanExecute(parametro)) return;
            Reiniciar();                   // el dedo es de la pulsación: no puede acabar en deslizamiento
            _pulsacionConsumida = true;
            Haptica.PulsoCorto();
            comando.Execute(parametro);
            e.Handled = true;
            return;
        }
    }

    private static ICommand? GetComando(Control c) => GestosVista.GetPulsacionLarga(c);

    // ---------------------------------------------------------------- qué hay bajo el dedo

    private ZonaGesto ZonaDe(Visual? origen)
    {
        for (var v = origen; v is not null && !ReferenceEquals(v, _raiz); v = v.GetVisualParent())
        {
            if (ReferenceEquals(v, _panelHoja)) return ZonaGesto.Hoja;
            if (v is Control c && GestosVista.GetEsCabeceraDePokemon(c)) return ZonaGesto.Entidad;
        }
        return ZonaGesto.Contenido;
    }

    /// <summary>¿Algo bajo el dedo se queda con los deslizamientos horizontales? Un deslizador, un campo de texto, un desplegable, una tira que se desplaza o un control marcado con <see cref="GestosVista.ReclamaProperty"/>.</summary>
    private bool Reclamado(Visual? origen)
    {
        for (var v = origen; v is not null && !ReferenceEquals(v, _raiz); v = v.GetVisualParent())
        {
            if (v is Control c && GestosVista.GetReclama(c)) return true;
            if (v is Slider or TextBox or ComboBox or Thumb or ScrollBar) return true;
            if (v is ScrollViewer { HorizontalScrollBarVisibility: not ScrollBarVisibility.Disabled } sv && sv.Extent.Width > sv.Viewport.Width + 1) return true;
        }
        return false;
    }

    /// <summary>Dentro de una hoja, un desplazador vertical que no está arriba del todo se queda con el dedo hacia abajo (es para volver arriba), no para cerrar la hoja.</summary>
    private bool HayDesplazamientoVerticalPendiente(Visual? origen)
    {
        for (var v = origen; v is not null && !ReferenceEquals(v, _panelHoja); v = v.GetVisualParent())
            if (v is ScrollViewer sv && sv.Offset.Y > 0.5) return true;
        return false;
    }

    // ---------------------------------------------------------------- la hoja sigue al dedo

    private void MoverHoja(double dy)
    {
        if (_zona != ZonaGesto.Hoja) return;
        _trasHoja ??= new TranslateTransform();
        _panelHoja.RenderTransform = _trasHoja;
        _trasHoja.Y = Math.Max(0, GestoNavegacion.DesplazamientoDeHoja(dy));
    }

    private void DevolverHoja()
    {
        if (_trasHoja is null) return;
        _trasHoja.Y = 0;
        if (ReferenceEquals(_panelHoja.RenderTransform, _trasHoja)) _panelHoja.RenderTransform = null;
        _trasHoja = null;
    }
}
